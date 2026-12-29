using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using AowEmailWrapper.ASG;
using AowEmailWrapper.ConfigFramework;
using AowEmailWrapper.Games;
using AowEmailWrapper.Helpers;
using AowEmailWrapper.Classes;
using AowEmailWrapper.Pollers.MessageStore;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;

namespace AowEmailWrapper.Pollers
{
    /// <summary>
    /// Watches an IMAP mailbox. Where the server supports IMAP IDLE (all the big providers do) a
    /// connection stays open and the server announces new mail the moment it arrives; the timed
    /// interval from the settings is then only a safety net. Servers without IDLE are polled on the
    /// interval as before.
    /// </summary>
    public class ImapPoller : BasePoller
    {
        /// <summary>
        /// Unread mail older than this is never downloaded. It keeps a first poll on a busy mailbox
        /// (or one whose local records are stale) from replaying old turns, and it bounds the work per poll.
        /// </summary>
        public const int LookBackDays = 365;

        /// <summary>How many message structures to request from the server in one round trip.</summary>
        private const int SummaryChunkSize = 250;

        /// <summary>Servers drop an IDLE after about 30 minutes (Gmail sooner), so it is renewed well before that.</summary>
        private const int IdleRenewMinutes = 9;

        private const int ReconnectDelaySeconds = 30;
        private const int ReconnectDelayMaxSeconds = 300;

        /// <summary>Transient failures are only reported to the user after this many in a row.</summary>
        private const int FailuresBeforeReporting = 3;

        private Thread _worker;
        private CancellationTokenSource _stop;
        private CancellationTokenSource _wakeIdle;
        private readonly object _wakeLock = new object();
        private readonly ManualResetEventSlim _scanRequest = new ManualResetEventSlim(false);
        private int _consecutiveFailures;
        private bool _reopeningInbox;

        public ImapPoller(
            string host,
            int port,
            SSLType sslType,
            string username,
            string password,
            int pollInterval,
            EmailSaveFolder saveFolder,
            AowGameManager gameManager)
            : base(
            host,
            port,
            sslType,
            username,
            password,
            pollInterval,
            saveFolder,
            gameManager)
        { }

        /// <summary>True while the background connection loop is running.</summary>
        public bool IsWatching
        {
            get { return _worker != null && _stop != null && !_stop.IsCancellationRequested; }
        }

        #region Start / stop / requests

        public override void Start()
        {
            if (IsWatching)
            {
                return;
            }

            AllowChecks();
            _stop = new CancellationTokenSource();
            _consecutiveFailures = 0;
            _scanRequest.Reset();
            StartTimer();

            _worker = new Thread(new ThreadStart(Run));
            _worker.IsBackground = true;
            _worker.Name = "IMAP watcher";
            _worker.Start();
        }

        public override void Stop()
        {
            StopChecks();
            StopTimer();

            CancellationTokenSource stop = _stop;
            _stop = null;
            _worker = null;

            if (stop != null)
            {
                //Do not join the worker: Stop can be called from the worker's own event handlers
                stop.Cancel();
            }
            WakeIdle();
        }

        public override void PollNow()
        {
            if (IsWatching)
            {
                RequestScan();
            }
            else
            {
                base.PollNow();
            }
        }

        protected override void OnTimerElapsed()
        {
            if (IsWatching)
            {
                RequestScan();
            }
            else
            {
                base.OnTimerElapsed();
            }
        }

        private void RequestScan()
        {
            lock (_wakeLock)
            {
                _scanRequest.Set();
                if (_wakeIdle != null)
                {
                    try { _wakeIdle.Cancel(); }
                    catch (ObjectDisposedException) { }
                }
            }
        }

        /// <summary>
        /// True when an inbox CountChanged event means new mail arrived. MailKit raises CountChanged on EXPUNGE
        /// (deleting or archiving mail, including removing wrapper messages) and unconditionally on SELECT when
        /// <see cref="ReadSentFolder"/> re-opens the inbox. Only an increase outside an inbox reopen asks for a scan.
        /// </summary>
        internal static bool ShouldScanOnCountChanged(int currentCount, ref int knownCount, bool reopeningInbox)
        {
            bool arrived = !reopeningInbox && currentCount > knownCount;
            knownCount = currentCount;
            return arrived;
        }

        /// <summary>
        /// True when new mail may have arrived in the inbox while it was closed to read the Sent folder. Uses
        /// UidValidity and UidNext when available (catching a delete paired with a delivery), else message count.
        /// </summary>
        internal static bool InboxChangedWhileClosed(
            uint validityBefore, int countBefore, UniqueId? uidNextBefore,
            uint validityAfter, int countAfter, UniqueId? uidNextAfter)
        {
            if (validityBefore != validityAfter)
            {
                return true;
            }
            if (uidNextBefore.HasValue && uidNextAfter.HasValue)
            {
                return uidNextAfter.Value > uidNextBefore.Value;
            }
            return countAfter > countBefore;
        }

        private void WakeIdle()
        {
            lock (_wakeLock)
            {
                if (_wakeIdle != null)
                {
                    try { _wakeIdle.Cancel(); }
                    catch (ObjectDisposedException) { }
                }
            }
        }

        #endregion

        #region Connection loop

        private void Run()
        {
            CancellationTokenSource stop = _stop;
            if (stop == null)
            {
                return;
            }
            CancellationToken token = stop.Token;
            int delay = ReconnectDelaySeconds;

            while (!token.IsCancellationRequested)
            {
                try
                {
                    using (ImapClient imap = new ImapClient())
                    {
                        //Signing in, the history import and the recovery count as checking the mailbox until the first
                        //scan has begun, so the Wrapper does not close in the middle: all of them can file turns. A
                        //stopped poller begins none of it.
                        if (!TryBeginConnectionWork())
                        {
                            return;
                        }
                        bool connecting = true;
                        Action connected = () =>
                        {
                            if (connecting)
                            {
                                connecting = false;
                                EndConnectionWork(false);
                            }
                        };

                        IMailFolder inbox;
                        bool canIdle;
                        try
                        {
                            imap.Timeout = NETWORK_TIMEOUT_MS;
                            imap.Connect(_host, _port, MailHelper.ToSecureSocketOptions(_sslType), token);
                            MailHelper.Authenticate(imap, _username, _password, OAuthProvider);

                            inbox = imap.Inbox;
                            inbox.Open(FolderAccess.ReadWrite, token);

                            canIdle = imap.Capabilities.HasFlag(ImapCapabilities.Idle);

                            if (ImportHistoryOnNextScan)
                            {
                                ImportHistory(imap, token);
                            }

                            Trace.TraceInformation("IMAP connected to {0}, IDLE {1}", _host, canIdle ? "supported" : "not supported, polling on the timer");

                            RecoverMissedTurns(imap, token);

                            _scanRequest.Reset();
                            //Ends the connection's count once the scan's own has begun, so there is no moment between
                            Scan(imap, token, connected);
                        }
                        finally
                        {
                            if (connecting)
                            {
                                connecting = false;
                                EndConnectionWork(true);
                            }
                        }
                        _consecutiveFailures = 0;
                        delay = ReconnectDelaySeconds;

                        if (!canIdle)
                        {
                            imap.Disconnect(true, token);
                            //Wait for the timer or Poll now, then reconnect and scan
                            _scanRequest.Wait(token);
                            continue;
                        }

                        int knownCount = inbox.Count;
                        EventHandler<EventArgs> newMail = (s, e) =>
                        {
                            if (ShouldScanOnCountChanged(inbox.Count, ref knownCount, _reopeningInbox))
                            {
                                Trace.TraceInformation("Server announced new mail in the inbox");
                                RequestScan();
                            }
                        };
                        inbox.CountChanged += newMail;
                        try
                        {
                            while (!token.IsCancellationRequested)
                            {
                                if (_scanRequest.IsSet)
                                {
                                    _scanRequest.Reset();
                                    Scan(imap, token);
                                    knownCount = inbox.Count;
                                    continue;
                                }

                                using (CancellationTokenSource renew = new CancellationTokenSource(TimeSpan.FromMinutes(IdleRenewMinutes)))
                                using (CancellationTokenSource done = CancellationTokenSource.CreateLinkedTokenSource(token, renew.Token))
                                {
                                    lock (_wakeLock)
                                    {
                                        if (_scanRequest.IsSet)
                                        {
                                            continue;
                                        }
                                        _wakeIdle = done;
                                    }
                                    try
                                    {
                                        imap.Idle(done.Token, token);
                                    }
                                    finally
                                    {
                                        lock (_wakeLock) { _wakeIdle = null; }
                                    }
                                }
                            }
                        }
                        finally
                        {
                            inbox.CountChanged -= newMail;
                        }

                        imap.Disconnect(true);
                    }
                }
                catch (OperationCanceledException)
                {
                    //Stopping
                }
                catch (AuthenticationException ex)
                {
                    //A rejected sign-in will not fix itself; report it at once and stop, the main form pauses polling
                    Trace.TraceError("IMAP sign-in rejected: {0}", ex.Message);
                    ReportFailure(ex);
                    return;
                }
                catch (Exception ex)
                {
                    _consecutiveFailures++;
                    Trace.TraceWarning("IMAP connection problem ({0} in a row): {1}", _consecutiveFailures, ex.Message);

                    if (_consecutiveFailures >= FailuresBeforeReporting)
                    {
                        ReportFailure(ex);
                    }

                    if (token.WaitHandle.WaitOne(TimeSpan.FromSeconds(delay)))
                    {
                        return;
                    }
                    delay = Math.Min(delay * 2, ReconnectDelayMaxSeconds);
                }
            }
        }

        private void ReportFailure(Exception ex)
        {
            //A stopped poller has nobody left to tell
            if (TryPollBegin())
            {
                PollEnd(false, ex);
            }
        }

        #endregion

        #region Scanning

        /// <summary>One-off check on its own connection, used when the watcher is not running.</summary>
        protected override void Poll()
        {
            bool emailDownloaded = false;
            Exception error = null;

            if (!TryPollBegin())
            {
                return;
            }

            try
            {
                using (ImapClient imap = new ImapClient())
                {
                    imap.Timeout = NETWORK_TIMEOUT_MS;
                    imap.Connect(_host, _port, MailHelper.ToSecureSocketOptions(_sslType));
                    MailHelper.Authenticate(imap, _username, _password, OAuthProvider);

                    IMailFolder inbox = imap.Inbox;
                    inbox.Open(FolderAccess.ReadWrite);

                    if (ImportHistoryOnNextScan)
                    {
                        ImportHistory(imap, CancellationToken.None);
                    }

                    RecoverMissedTurns(imap, CancellationToken.None);

                    emailDownloaded = ScanMailbox(inbox);

                    try
                    {
                        SyncWithMailbox(imap, CancellationToken.None);
                    }
                    catch (Exception ex)
                    {
                        //The check itself went well; the comparison is tried again with the next one
                        Trace.TraceWarning("The connection to {0} was lost comparing the mailbox with the activity log: {1}", _host, ex.Message);
                    }

                    imap.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                error = ex;
                Trace.TraceError(ex.ToString());
                Trace.Flush();
            }
            finally
            {
                PollEnd(emailDownloaded, error);
            }
        }

        /// <summary>
        /// A scan on the watcher's open connection. Errors propagate so the loop reconnects. A stopped poller begins
        /// none and leaves the loop. <paramref name="begun"/> runs once the scan counts as checking the mailbox.
        /// </summary>
        private void Scan(ImapClient imap, CancellationToken token, Action begun = null)
        {
            IMailFolder inbox = imap.Inbox;
            bool emailDownloaded = false;
            bool completed = false;

            if (!TryPollBegin())
            {
                throw new OperationCanceledException("The mail checker was stopped");
            }
            if (begun != null)
            {
                begun();
            }
            try
            {
                emailDownloaded = ScanMailbox(inbox);
                completed = true;
            }
            finally
            {
                if (completed)
                {
                    PollEnd(emailDownloaded, null);
                }
                else
                {
                    //Not reported here: the connection loop decides whether the failure is worth telling the user about
                    PollAbort();
                }
            }

            //After the check has ended and announced its turns: the first look through a large mailbox takes a while.
            //Counted as background connection work so the Wrapper does not close in the middle of filing a turn,
            //without holding the tray icon in the checking state once the incoming check is done.
            if (!TryBeginConnectionWork())
            {
                throw new OperationCanceledException("The mail checker was stopped");
            }
            try
            {
                SyncWithMailbox(imap, token);
            }
            finally
            {
                EndConnectionWork(false);
            }
        }

        /// <summary>
        /// One-time look through the mailbox, before any new mail is processed: past opponents become
        /// known, and turns the player still owes that this install has never seen (a new computer)
        /// are downloaded and filed like any other turn.
        /// </summary>
        private void ImportHistory(ImapClient imap, CancellationToken token)
        {
            MailboxHistory history;
            try
            {
                history = ContactHistory.Scan(imap, OwnAddresses, LookBackDays, token);
                ImportHistoryOnNextScan = false;
                RaiseHistoryImported(history);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                //Tried again on the next connection
                Trace.TraceWarning("Could not look through {0} for past opponents: {1}", _host, ex.Message);
                return;
            }

            if (history.ToRecover == null || history.ToRecover.Count == 0)
            {
                return;
            }

            IMailFolder inbox = imap.Inbox;
            foreach (MailboxTurn turn in history.ToRecover)
            {
                try
                {
                    MimeMessage email = inbox.GetMessage(new UniqueId(turn.Uid), token);
                    bool recorded;
                    if (ProcessEmailAttachments(email, out recorded) > 0 && recorded)
                    {
                        history.Recovered++;
                        Trace.TraceInformation("Recovered unplayed turn {0} from {1}", turn.FileName, turn.From);
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Trace.TraceWarning("Could not recover {0}: {1}", turn.FileName, ex.Message);
                }
            }

            RaiseTurnsRecovered(history.Recovered);
        }

        #region Other computers

        /// <summary>
        /// How far back the read mail is searched for turns once a folder has been looked through whole. A turn is
        /// read, by this Wrapper or another computer's, when it comes, so only mail of the last days can newly count.
        /// </summary>
        internal const int SyncRecentDays = 7;

        /// <summary>What has been seen of a folder: the messages already looked at, and the turns among them.</summary>
        internal sealed class FolderView
        {
            public uint Validity;
            public UniqueId? UidNext;
            public DateTime LastLook;
            public readonly HashSet<uint> Known = new HashSet<uint>();
            public readonly List<MailboxTurn> Turns = new List<MailboxTurn>();
        }

        private FolderView _inboxView;
        private FolderView _sentView;
        private readonly HashSet<uint> _syncTried = new HashSet<uint>();

        /// <summary>
        /// After a mail check: brings the lists of read and sent turns up to date, has the main form compare them
        /// with the activity log (see <see cref="TurnSync"/>) and files the turns it asks for, the ones another
        /// computer's Wrapper downloaded first. A failure is logged and the next check tries again; it is only
        /// passed on when it left the connection unusable, so that the caller reconnects.
        /// </summary>
        internal void SyncWithMailbox(ImapClient imap, CancellationToken token)
        {
            try
            {
                MailboxSync mailbox = new MailboxSync { Taken = DateTime.Now };
                IMailFolder inbox = imap.Inbox;

                mailbox.Received = ReadTurns(inbox, ref _inboxView, false, token).ToList();
                mailbox.SentFolderRead = ReadSentFolder(imap, inbox, token);
                if (_sentView != null)
                {
                    mailbox.Sent = _sentView.Turns.ToList();
                }

                RaiseMailboxSynced(mailbox);
                FileOwedTurns(inbox, mailbox.ToFile, token);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not compare the mailbox at {0} with the activity log: {1}", _host, ex.Message);
                if (!imap.IsConnected || !imap.Inbox.IsOpen)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// The save games in a folder's messages, from their structures; nothing is downloaded. The first look goes
        /// through the folder (its read messages for the inbox, as unread mail is the mail check's), later ones only
        /// through messages of the last <see cref="SyncRecentDays"/> days not looked at before. A folder the server
        /// has renumbered is looked through anew.
        /// </summary>
        internal List<MailboxTurn> ReadTurns(IMailFolder folder, ref FolderView view, bool outgoing, CancellationToken token)
        {
            SearchQuery query = outgoing ? SearchQuery.All : SearchQuery.Seen;
            bool first = view == null || view.Validity != folder.UidValidity;
            if (first)
            {
                view = new FolderView { Validity = folder.UidValidity };
            }
            else
            {
                //Back to the last look when that is longer ago: a computer asleep for two weeks, a connection long lost
                DateTime since = DateTime.Now.Date.AddDays(-SyncRecentDays);
                DateTime lastLook = view.LastLook.Date.AddDays(-1);
                query = query.And(SearchQuery.DeliveredAfter(lastLook < since ? lastLook : since));
            }

            FolderView current = view;
            DateTime began = DateTime.Now;
            List<UniqueId> fresh = folder.Search(query, token).Where(uid => !current.Known.Contains(uid.Id)).ToList();
            if (fresh.Count > 0)
            {
                //Of a first look only the newest are fetched; the rest count as looked at
                current.Turns.AddRange(ContactHistory.FindTurns(folder, fresh, outgoing, token));
                current.Known.UnionWith(fresh.Select(uid => uid.Id));
            }
            current.LastLook = began;
            return current.Turns;
        }

        /// <summary>
        /// Brings the Sent folder's turns up to date; false when there is no such folder or it could not be read.
        /// The folder is only opened when the server says it has changed, and the inbox is opened again after.
        /// </summary>
        private bool ReadSentFolder(ImapClient imap, IMailFolder inbox, CancellationToken token)
        {
            IMailFolder sentFolder;
            try
            {
                sentFolder = imap.GetFolder(SpecialFolder.Sent);
            }
            catch (Exception)
            {
                //Said once by the history import; an account without the folder says it at every check otherwise
                return false;
            }
            if (sentFolder == null || sentFolder == inbox)
            {
                return false;
            }

            if (_sentView != null)
            {
                try
                {
                    sentFolder.Status(StatusItems.UidNext | StatusItems.UidValidity, token);
                    if (sentFolder.UidValidity == _sentView.Validity && sentFolder.UidNext.HasValue && sentFolder.UidNext == _sentView.UidNext)
                    {
                        return true;
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception)
                {
                    //A server that will not say is asked the long way
                }
            }

            uint inboxValidity = inbox.UidValidity;
            int inboxCount = inbox.Count;
            UniqueId? inboxUidNext = inbox.UidNext;

            try
            {
                sentFolder.Open(FolderAccess.ReadOnly, token);
                ReadTurns(sentFolder, ref _sentView, true, token);
                _sentView.UidNext = sentFolder.UidNext;
                sentFolder.Close(false, token);
                return true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not look through the Sent folder at {0}: {1}", _host, ex.Message);
                return false;
            }
            finally
            {
                if (!inbox.IsOpen && imap.IsConnected)
                {
                    _reopeningInbox = true;
                    try
                    {
                        inbox.Open(FolderAccess.ReadWrite, token);
                    }
                    finally
                    {
                        _reopeningInbox = false;
                    }
                    if (InboxChangedWhileClosed(inboxValidity, inboxCount, inboxUidNext, inbox.UidValidity, inbox.Count, inbox.UidNext))
                    {
                        Trace.TraceInformation("New mail arrived in the inbox while looking through Sent");
                        RequestScan();
                    }
                }
            }
        }

        /// <summary>
        /// Downloads and files turns the player owes that this install does not hold. A message is tried once per
        /// run of the Wrapper, whatever came of it. Returns how many were filed.
        /// </summary>
        internal int FileOwedTurns(IMailFolder inbox, IList<MailboxTurn> turns, CancellationToken token)
        {
            int filed = 0;
            foreach (MailboxTurn turn in turns ?? new List<MailboxTurn>())
            {
                //Turn history loads a turn on a thread of its own
                lock (_syncTried)
                {
                    if (!_syncTried.Add(turn.Uid))
                    {
                        continue;
                    }
                }
                try
                {
                    MimeMessage email = inbox.GetMessage(new UniqueId(turn.Uid), token);
                    bool recorded;
                    int stored;
                    ProcessEmailAttachments(email, out recorded, out stored, false);
                    if (stored > 0 && recorded)
                    {
                        filed++;
                        Trace.TraceInformation("Turn {0} from {1}, already read (on another computer?), filed: the player has not answered it", turn.FileName, turn.From);
                    }
                    else
                    {
                        //Not tried again in this run, so said here: a resend of a turn answered since, or a save that could not be stored
                        Trace.TraceWarning("Turn {0} from {1} looked owed but was not filed (stored {2}, recorded {3})", turn.FileName, turn.From, stored, recorded);
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Trace.TraceWarning("Could not file {0} from the mailbox: {1}", turn.FileName, ex.Message);
                }
            }

            if (filed > 0)
            {
                RaiseTurnsRecovered(filed);
            }
            return filed;
        }

        #endregion

        #region Turn history

        /// <summary>How far back a game's emails are listed.</summary>
        public const int HistoryDays = 120;

        /// <summary>How many of a game's emails are listed, newest first, from each folder.</summary>
        internal const int HistoryRows = 60;

        /// <summary>
        /// The emails of one game in the mailbox, received and sent, newest first: what the Activity Log's Turn
        /// history shows. On a connection of its own, reading only. Null with <paramref name="error"/> when the
        /// mailbox could not be read. <paramref name="players"/> are the game's other players, when known: the inbox
        /// is then only searched for mail from them, which is what makes a busy mailbox quick to look through.
        /// </summary>
        public List<MailboxTurn> TurnHistory(string fileName, IEnumerable<string> players, out string error)
        {
            error = null;
            if (!TryBeginConnectionWork())
            {
                error = "The Wrapper is closing";
                return null;
            }
            try
            {
                using (ImapClient imap = new ImapClient())
                {
                    imap.Timeout = NETWORK_TIMEOUT_MS;
                    imap.Connect(_host, _port, MailHelper.ToSecureSocketOptions(_sslType));
                    MailHelper.Authenticate(imap, _username, _password, OAuthProvider);

                    IMailFolder inbox = imap.Inbox;
                    inbox.Open(FolderAccess.ReadOnly);
                    IMailFolder sentFolder = null;
                    try
                    {
                        sentFolder = imap.GetFolder(SpecialFolder.Sent);
                    }
                    catch (Exception)
                    {
                        //An account without the folder shows what came only
                    }
                    List<MailboxTurn> history = TurnHistory(inbox, sentFolder, fileName, players, CancellationToken.None);
                    imap.Disconnect(true);
                    return history;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not read the history of {0}: {1}", fileName, ex);
                error = ex.Message;
                return null;
            }
            finally
            {
                EndConnectionWork(false);
            }
        }

        /// <summary>The game's emails of the last <see cref="HistoryDays"/> days in an open inbox and a Sent folder (which is opened here, and may be null).</summary>
        internal List<MailboxTurn> TurnHistory(IMailFolder inbox, IMailFolder sentFolder, string fileName, IEnumerable<string> players, CancellationToken token)
        {
            string key = ContactHistory.GameKey(fileName);
            SearchQuery recent = SearchQuery.DeliveredAfter(DateTime.Now.Date.AddDays(-HistoryDays));
            HashSet<string> own = new HashSet<string>(OwnAddresses ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);

            List<string> from = (players ?? Enumerable.Empty<string>())
                .Where(address => !string.IsNullOrWhiteSpace(address) && !own.Contains(address.Trim()))
                .Select(address => address.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            SearchQuery received = from.Count == 0
                ? recent
                : recent.And(from.Select(address => (SearchQuery)SearchQuery.FromContains(address)).Aggregate((left, right) => left.Or(right)));

            //A copy of the player's own turn in the inbox (BCC myself) is in the Sent folder as well
            List<MailboxTurn> history = ContactHistory.GameHistory(inbox, received, false, key, HistoryRows, token)
                .Where(turn => !own.Contains(turn.From ?? string.Empty))
                .ToList();

            if (sentFolder != null && sentFolder != inbox)
            {
                try
                {
                    sentFolder.Open(FolderAccess.ReadOnly, token);
                    history.AddRange(ContactHistory.GameHistory(sentFolder, recent, true, key, HistoryRows, token));
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Trace.TraceWarning("Could not look through the Sent folder for {0}: {1}", fileName, ex.Message);
                }
            }

            return history.OrderByDescending(turn => turn.Date).ToList();
        }

        /// <summary>
        /// Downloads one received email of a game again and files its save as the waiting turn, whatever the game's
        /// line says: how a player goes back to an earlier turn. Nothing in the mailbox is changed.
        /// </summary>
        public RestartResult LoadTurn(uint uid, string fileName, out string error)
        {
            error = null;
            if (!TryBeginConnectionWork())
            {
                error = "The Wrapper is closing";
                return RestartResult.Failed;
            }
            try
            {
                using (ImapClient imap = new ImapClient())
                {
                    imap.Timeout = NETWORK_TIMEOUT_MS;
                    imap.Connect(_host, _port, MailHelper.ToSecureSocketOptions(_sslType));
                    MailHelper.Authenticate(imap, _username, _password, OAuthProvider);

                    IMailFolder inbox = imap.Inbox;
                    inbox.Open(FolderAccess.ReadOnly);
                    RestartResult result = LoadTurn(inbox, uid, fileName, CancellationToken.None);
                    imap.Disconnect(true);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not load {0} from message {1}: {2}", fileName, uid, ex);
                error = ex.Message;
                return RestartResult.Failed;
            }
            finally
            {
                EndConnectionWork(false);
            }
        }

        internal RestartResult LoadTurn(IMailFolder inbox, uint uid, string fileName, CancellationToken token)
        {
            MimeMessage email = inbox.GetMessage(new UniqueId(uid), token);
            string key = ContactHistory.GameKey(fileName);
            //The number was read a moment ago from this mailbox; a message of another game means it has been renumbered since
            if (email == null || !MailHelper.GetAttachments(email).Any(part => !string.IsNullOrEmpty(part.FileName) && ASGFileInfo.IsAsg(part.FileName) && ContactHistory.GameKey(part.FileName) == key))
            {
                Trace.TraceInformation("Load {0}: message {1} does not carry it", fileName, uid);
                return RestartResult.NotFound;
            }

            bool recorded;
            int stored;
            ProcessEmailAttachments(email, out recorded, out stored, true);
            if (stored > 0 && recorded)
            {
                //Not offered to the player again as a turn another computer downloaded
                lock (_syncTried)
                {
                    _syncTried.Add(uid);
                }
                Trace.TraceInformation("Loaded {0} from the email of {1:u} from {2}", fileName, email.Date, MailHelper.GetFromAddress(email));
                return RestartResult.Restarted;
            }
            return RestartResult.Failed;
        }

        #endregion

        /// <summary>
        /// Files turns that reached this install but never its activity log. A Wrapper closed in the middle of a check
        /// (an automatic update did this right after start-up) could store a turn and mark its email as read without
        /// recording it, so its game stayed Sent and the player was never told the turn had come.
        /// </summary>
        private void RecoverMissedTurns(ImapClient imap, CancellationToken token)
        {
            try
            {
                List<SentGame> games = RaiseSentGamesWanted();
                if (games.Count > 0)
                {
                    RecoverStrandedTurns(imap.Inbox, games, token);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                //Tried again on the next connection
                Trace.TraceWarning("Could not look through {0} for turns that were never recorded: {1}", _host, ex.Message);
            }
        }

        /// <summary>
        /// The mark such a turn leaves: its game's line is Sent, yet the game's turn file in this install was written
        /// after the send, and it is the very save a read email from one of the game's players carries. Only then is
        /// the turn filed again. A turn answered elsewhere, or read first on another computer or a phone, is not in
        /// this install's folders, and the turn the player answered was written before the send. "After the send"
        /// holds against both the line's time and the copy of the sent turn kept for Resend, written as it went out:
        /// the copy is dated by the same file system as the turn file, so a time zone changed since does not count,
        /// and the line's time catches a copy left from an earlier send. A game without such a copy has only the line's
        /// time, so its file must be written later than any change of time zone could account for (see
        /// <see cref="NoCopyMargin"/>). Games without the mark cost nothing; a file is looked up in the mailbox once.
        /// Returns how many were filed.
        /// </summary>
        internal int RecoverStrandedTurns(IMailFolder inbox, IList<SentGame> games, CancellationToken token)
        {
            List<KeyValuePair<SentGame, FileInfo>> stranded = new List<KeyValuePair<SentGame, FileInfo>>();
            foreach (SentGame game in games.Where(game => game != null && game.Players != null && game.Players.Count > 0))
            {
                FileInfo sentCopy = ResendHelper.GetCopy(game.FileName);

                foreach (FileInfo file in _gameManager.StoredTurnFiles(game.FileName))
                {
                    bool afterSend = sentCopy != null
                        ? file.LastWriteTimeUtc > sentCopy.LastWriteTimeUtc + StrandedMargin && file.LastWriteTime > game.Sent + StrandedMargin
                        : file.LastWriteTime > game.Sent + NoCopyMargin;
                    if (afterSend && !_strandedChecked.Contains(StrandedKey(file)))
                    {
                        stranded.Add(new KeyValuePair<SentGame, FileInfo>(game, file));
                    }
                }
            }
            if (stranded.Count == 0)
            {
                return 0;
            }

            List<MailboxTurn> candidates = ContactHistory.FindTurnsFrom(inbox, stranded.SelectMany(pair => pair.Key.Players), stranded.Min(pair => pair.Key.Sent), token);

            int recovered = 0;
            foreach (KeyValuePair<SentGame, FileInfo> pair in stranded)
            {
                SentGame game = pair.Key;
                HashSet<string> players = new HashSet<string>(game.Players, StringComparer.OrdinalIgnoreCase);
                byte[] stored = File.ReadAllBytes(pair.Value.FullName);
                bool found = false;

                foreach (MailboxTurn turn in candidates
                    .Where(turn => turn.GameKey == game.GameKey && players.Contains(turn.From ?? string.Empty))
                    .OrderByDescending(turn => turn.Arrived ?? turn.Date))
                {
                    MimeMessage email = inbox.GetMessage(new UniqueId(turn.Uid), token);
                    if (!CarriesSave(email, stored))
                    {
                        continue;
                    }

                    found = true;
                    bool recorded;
                    if (ProcessEmailAttachments(email, out recorded) > 0 && recorded)
                    {
                        recovered++;
                        Trace.TraceInformation("Recovered turn {0} from {1}: stored {2:u} but never recorded", turn.FileName, turn.From, pair.Value.LastWriteTime);
                    }
                    break;
                }

                if (!found)
                {
                    Trace.TraceInformation("{0} was written after its turn was sent, but no read email carries it; left alone", pair.Value.FullName);
                }
                _strandedChecked.Add(StrandedKey(pair.Value));
            }

            if (recovered > 0)
            {
                RaiseTurnsRecovered(recovered);
            }
            return recovered;
        }

        /// <summary>
        /// How much later than the send a turn file must be written to count as a turn that came after it. The file of a
        /// turn is written just before its line, and the game rewrites its EmailIn file just before a send, so before
        /// the copy for Resend too.
        /// </summary>
        private static readonly TimeSpan StrandedMargin = TimeSpan.FromMinutes(1);

        /// <summary>
        /// How much later than the line's time a turn file must be written when the game has no copy for Resend. Up to
        /// 2.1.11 a turn that arrived deleted that copy before the activity log was saved, so a turn stored while the
        /// Wrapper was still downloading an update, its window open, lost the copy as well as its line. The line's time
        /// is this computer's clock when the turn went, and a time zone changed since moves it by up to the difference
        /// between the two zones, which is never more than 26 hours.
        /// </summary>
        private static readonly TimeSpan NoCopyMargin = TimeSpan.FromHours(26);

        private readonly HashSet<string> _strandedChecked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static string StrandedKey(FileInfo file)
        {
            return file.FullName + "|" + file.LastWriteTimeUtc.Ticks;
        }

        /// <summary>True when one of the email's save games is, byte for byte, the given file.</summary>
        private static bool CarriesSave(MimeMessage email, byte[] stored)
        {
            foreach (MimePart attachment in MailHelper.GetAttachments(email))
            {
                if (!string.IsNullOrEmpty(attachment.FileName) && ASGFileInfo.IsAsg(attachment.FileName))
                {
                    byte[] data = MailHelper.GetAttachmentBytes(attachment);
                    if (data != null && data.AsSpan().SequenceEqual(stored))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>What <see cref="RestartTurn"/> came to.</summary>
        public enum RestartResult
        {
            Restarted,
            NotFound,
            Failed
        }

        /// <summary>How far back before the turn was recorded its email is looked for.</summary>
        internal const int RestartLookBackDays = 60;

        /// <summary>
        /// Restart turn on the Activity Log: downloads again the email that brought a waiting turn and files its save
        /// over the game's copy, so the player can start the turn afresh. Runs on the caller's thread and counts as
        /// checking the mailbox, so the Wrapper does not close in the middle.
        /// </summary>
        public RestartResult RestartTurn(string fileName, IEnumerable<string> senders, DateTime recorded, out string error)
        {
            error = null;
            if (!TryBeginConnectionWork())
            {
                error = "The Wrapper is closing";
                return RestartResult.Failed;
            }
            try
            {
                using (ImapClient imap = new ImapClient())
                {
                    imap.Timeout = NETWORK_TIMEOUT_MS;
                    imap.Connect(_host, _port, MailHelper.ToSecureSocketOptions(_sslType));
                    MailHelper.Authenticate(imap, _username, _password, OAuthProvider);

                    IMailFolder inbox = imap.Inbox;
                    //Nothing is flagged or removed: the email stays as it is
                    inbox.Open(FolderAccess.ReadOnly);
                    RestartResult result = RestartTurn(inbox, fileName, senders, recorded, CancellationToken.None);
                    imap.Disconnect(true);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not restart {0}: {1}", fileName, ex);
                error = ex.Message;
                return RestartResult.Failed;
            }
            finally
            {
                EndConnectionWork(false);
            }
        }

        internal RestartResult RestartTurn(IMailFolder inbox, string fileName, IEnumerable<string> senders, DateTime recorded, CancellationToken token)
        {
            MimeMessage email = FindTurnEmail(inbox, fileName, senders, recorded, token);
            if (email == null)
            {
                Trace.TraceInformation("Restart {0}: no email in the inbox carries it", fileName);
                return RestartResult.NotFound;
            }

            bool stored;
            if (ProcessEmailAttachments(email, out stored) > 0 && stored)
            {
                Trace.TraceInformation("Restarted {0} from the email of {1:u} from {2}", fileName, email.Date, MailHelper.GetFromAddress(email));
                return RestartResult.Restarted;
            }
            return RestartResult.Failed;
        }

        /// <summary>
        /// The email that brought the turn: the newest one in the inbox, from one of <paramref name="senders"/> (anyone
        /// when none are known), whose save game has the turn's file name. Read or not; only structures are fetched
        /// until the one is chosen.
        /// </summary>
        internal static MimeMessage FindTurnEmail(IMailFolder inbox, string fileName, IEnumerable<string> senders, DateTime recorded, CancellationToken token)
        {
            string wanted = ASGFileInfo.SanitizeFileName(fileName ?? string.Empty);
            if (string.IsNullOrEmpty(wanted))
            {
                return null;
            }

            List<string> from = (senders ?? Enumerable.Empty<string>()).Where(address => !string.IsNullOrWhiteSpace(address))
                .Select(address => address.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            //By the server's calendar, so a day's margin; the email came before the turn was recorded
            SearchQuery query = SearchQuery.DeliveredAfter(recorded.Date.AddDays(-RestartLookBackDays));
            if (from.Count > 0)
            {
                query = query.And(from.Select(address => (SearchQuery)SearchQuery.FromContains(address)).Aggregate((left, right) => left.Or(right)));
            }

            MailboxTurn newest = ContactHistory.FindTurns(inbox, query, token)
                .Where(turn => string.Equals(ASGFileInfo.SanitizeFileName(turn.FileName), wanted, StringComparison.OrdinalIgnoreCase))
                .Where(turn => from.Count == 0 || from.Any(address => string.Equals(address, turn.From, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(turn => turn.Arrived ?? turn.Date)
                .ThenByDescending(turn => turn.Uid)
                .FirstOrDefault();
            return newest == null ? null : inbox.GetMessage(new UniqueId(newest.Uid), token);
        }

        internal bool ScanMailbox(IMailFolder inbox)
        {
            bool emailDownloaded = false;

            IList<UniqueId> unseen = inbox.Search(SearchQuery.NotSeen);
            List<long> serverUids = unseen.Select(uid => (long)uid.Id).ToList();

            //Only unread mail from the look back window is a candidate for download
            DateTime since = DateTime.Now.AddDays(-LookBackDays);
            HashSet<long> recent = new HashSet<long>(
                inbox.Search(SearchQuery.NotSeen.And(SearchQuery.DeliveredAfter(since))).Select(uid => (long)uid.Id));

            MessageStoreCollection localMessageStore = MessageStoreManager.LoadLocalMessageStore(_username, _host)
                ?? new MessageStoreCollection(new List<long>());

            MessageStoreManager.RemoveMessagesNoLongerOnServer(ref localMessageStore, serverUids);

            List<long> uidsToCheck = MessageStoreManager.GetMessagesToCheck(localMessageStore, serverUids);
            List<long> recentToCheck = uidsToCheck.Where(uid => recent.Contains(uid)).ToList();

            //Older unread mail is recorded as dealt with and never fetched
            foreach (long uid in uidsToCheck.Where(uid => !recent.Contains(uid)))
            {
                localMessageStore.Messages.Add(new MessageStoreMessage(uid));
            }

            //Ask the server which of the recent messages carry a save game, without downloading them
            HashSet<long> withSaveGame;
            HashSet<long> wrapperMessages;
            Classify(inbox, recentToCheck, out withSaveGame, out wrapperMessages);
            List<UniqueId> toDelete = new List<UniqueId>();

            //Wrapper messages are for the Wrapper, not the player, and are handled even when already read: the
            //player's phone or webmail may open one before the Wrapper checks, and it would then stay in the inbox
            //for good. Found by subject, confirmed by the wrapper's header like the unread ones.
            List<long> readWrapperMessages = FindReadWrapperMessages(inbox, since);
            foreach (long uid in readWrapperMessages)
            {
                wrapperMessages.Add(uid);
            }

            Trace.TraceInformation("Mailbox scan: {0} unread, {1} not seen before within {2} days, {3} with a save game attached, {4} wrapper message(s) already read",
                serverUids.Count, recentToCheck.Count, LookBackDays, withSaveGame.Count, readWrapperMessages.Count);

            //In mailbox order, so the read wrapper messages take their place among the unread ones
            foreach (long uid in recentToCheck.Concat(readWrapperMessages).Distinct().OrderBy(uid => uid))
            {
                if (wrapperMessages.Contains(uid))
                {
                    //A question from, or an answer to, another wrapper: dealt with and then removed from the mailbox
                    UniqueId wrapperId = new UniqueId((uint)uid);
                    try
                    {
                        HandleWrapperMessage(inbox.GetMessage(wrapperId));
                    }
                    catch (Exception ex)
                    {
                        Trace.TraceWarning("Could not read wrapper message {0}: {1}", uid, ex.Message);
                    }
                    toDelete.Add(wrapperId);
                    continue;
                }

                if (!withSaveGame.Contains(uid))
                {
                    localMessageStore.Messages.Add(new MessageStoreMessage(uid));
                    continue;
                }

                UniqueId uniqueId = new UniqueId((uint)uid);

                MimeMessage email = inbox.GetMessage(uniqueId);

                bool recorded;
                if (ProcessEmailAttachments(email, out recorded) > 0)
                {
                    if (!recorded)
                    {
                        //The activity log did not take the turn: the Wrapper is closing, or storing it failed. Marked as
                        //read, the turn could sit in the game's folder with nothing saying it waits; unread, the next
                        //check files it again
                        Trace.TraceWarning("The turn in message {0} was not recorded; left unread for the next check", uid);
                        inbox.RemoveFlags(uniqueId, MessageFlags.Seen, true);
                        continue;
                    }

                    //We want the user to be able to go Mark as Unread > Poll > Redownload
                    //So just mark as read but don't add to local message store
                    emailDownloaded = true;
                    inbox.AddFlags(uniqueId, MessageFlags.Seen, true);
                }
                else
                {
                    localMessageStore.Messages.Add(new MessageStoreMessage(uid));
                    inbox.RemoveFlags(uniqueId, MessageFlags.Seen, true);
                }
            }

            RemoveWrapperMessages(inbox, toDelete);

            MessageStoreManager.SaveLocalMessageStore(_username, _host, localMessageStore);
            localMessageStore.Dispose();

            return emailDownloaded;
        }

        /// <summary>Wrapper messages within the look-back window that are already marked as read.</summary>
        internal static List<long> FindReadWrapperMessages(IMailFolder inbox, DateTime since)
        {
            try
            {
                List<long> candidates = inbox.Search(SearchQuery.Seen.And(SearchQuery.SubjectContains(TurnQuery.SubjectPrefix)).And(SearchQuery.DeliveredAfter(since)))
                    .Select(uid => (long)uid.Id).ToList();
                return candidates.Count == 0 ? candidates : FindWrapperMessages(inbox, candidates).OrderBy(uid => uid).ToList();
            }
            catch (Exception ex)
            {
                //A server that cannot search by subject leaves them where they are, as before
                Trace.TraceWarning("Could not look for wrapper messages already read: {0}", ex.Message);
                return new List<long>();
            }
        }

        /// <summary>Messages carrying the wrapper's own header, found by fetching that header alone.</summary>
        public static HashSet<long> FindWrapperMessages(IMailFolder folder, List<long> uids)
        {
            HashSet<long> withSaveGame;
            HashSet<long> wrapperMessages;
            Classify(folder, uids, out withSaveGame, out wrapperMessages);
            return wrapperMessages;
        }

        /// <summary>
        /// One request per chunk tells apart the messages with a save game attached and the wrapper's
        /// own queries and replies, from the structure and the one header the server sends back.
        /// Nothing is downloaded.
        /// </summary>
        public static void Classify(IMailFolder folder, List<long> uids, out HashSet<long> withSaveGame, out HashSet<long> wrapperMessages)
        {
            withSaveGame = new HashSet<long>();
            wrapperMessages = new HashSet<long>();

            for (int offset = 0; offset < uids.Count; offset += SummaryChunkSize)
            {
                List<UniqueId> chunk = uids.Skip(offset).Take(SummaryChunkSize).Select(uid => new UniqueId((uint)uid)).ToList();

                FetchRequest request = new FetchRequest(MessageSummaryItems.UniqueId | MessageSummaryItems.BodyStructure)
                {
                    Headers = new HeaderSet(new[] { TurnQuery.KindHeader })
                };

                foreach (IMessageSummary summary in folder.Fetch(chunk, request))
                {
                    if (summary.Headers != null && TurnQuery.IsWrapperMessage(summary.Headers))
                    {
                        wrapperMessages.Add(summary.UniqueId.Id);
                        continue;
                    }

                    if (summary.Body == null)
                    {
                        continue;
                    }

                    foreach (BodyPartBasic part in summary.BodyParts)
                    {
                        if (!string.IsNullOrEmpty(part.FileName) && ASGFileInfo.IsAsg(part.FileName))
                        {
                            withSaveGame.Add(summary.UniqueId.Id);
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>Flags and expunges wrapper chatter so it never lingers in the player's mailbox.</summary>
        public static void RemoveWrapperMessages(IMailFolder folder, IList<UniqueId> uids)
        {
            if (uids.Count == 0)
            {
                return;
            }

            try
            {
                folder.AddFlags(uids, MessageFlags.Deleted, true);
                try
                {
                    folder.Expunge(uids);
                }
                catch (NotSupportedException)
                {
                    //No UIDPLUS: expunge everything flagged, which is only what this scan flagged
                    folder.Expunge();
                }
                Trace.TraceInformation("Removed {0} wrapper message(s) from the mailbox", uids.Count);
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not remove wrapper messages: {0}", ex.Message);
            }
        }

        /// <summary>
        /// Uses the MIME structure the server already knows (BODYSTRUCTURE) to find messages with an
        /// Age of Wonders save attached. Costs one request per chunk instead of one download per message.
        /// </summary>
        public static HashSet<long> FindMessagesWithSaveGames(IMailFolder folder, List<long> uids)
        {
            HashSet<long> withSaveGame;
            HashSet<long> wrapperMessages;
            Classify(folder, uids, out withSaveGame, out wrapperMessages);
            return withSaveGame;
        }

        #endregion
    }
}
