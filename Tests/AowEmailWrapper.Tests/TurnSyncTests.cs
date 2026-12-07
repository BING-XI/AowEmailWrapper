using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using AowEmailWrapper.ConfigFramework;
using AowEmailWrapper.Games;
using AowEmailWrapper.Helpers;
using AowEmailWrapper.Pollers;
using MailKit;
using MailKit.Net.Imap;
using MimeKit;
using Xunit;
using Xunit.Abstractions;
using FakeInbox = AowEmailWrapper.Tests.ReadWrapperMessageTests.FakeInbox;

namespace AowEmailWrapper.Tests
{
    /// <summary>
    /// A player with two computers runs a Wrapper on each, on one mailbox. The one that checks first downloads a
    /// turn and marks its email as read; the other only downloads unread mail and never saw it, and a turn answered
    /// on the one stayed waiting on the other. After each check an install now compares the mailbox's read and sent
    /// turns with its activity log: it files the turn the player owes when it does not hold it, and shows a turn
    /// answered elsewhere as sent.
    /// </summary>
    public class TurnSyncDecisionTests
    {
        private const string Me = "me@example.com";
        private const string Opponent = "opponent@example.com";
        private const string Game = "Hamardis 2026.asg";

        private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 11, 14, 12, 0, 0, TimeZoneInfo.Local.GetUtcOffset(new DateTime(2026, 11, 14, 12, 0, 0)));

        private static DateTimeOffset DaysAgo(double days)
        {
            return Now.AddDays(-days);
        }

        private static MailboxTurn Came(uint uid, DateTimeOffset when, string fileName = Game, string from = Opponent)
        {
            return new MailboxTurn { Uid = uid, FileName = fileName, From = from, Date = when, Arrived = when };
        }

        private static MailboxTurn Went(uint uid, DateTimeOffset when, string fileName = Game)
        {
            return new MailboxTurn { Uid = uid, FileName = fileName, From = Me, Date = when, Arrived = when, Recipients = Opponent };
        }

        private static ActivityList Log(ActivityState status, DateTimeOffset when, string fileName = Game)
        {
            ActivityList log = new ActivityList();
            log.Activities.Add(new Activity(status, AowGameType.Aow1, fileName, "Hamardis Citadel", "4") { DateTicks = when.LocalDateTime.Ticks.ToString() });
            return log;
        }

        private static MailboxSync Mailbox(IEnumerable<MailboxTurn> received, IEnumerable<MailboxTurn> sent, bool sentFolderRead = true)
        {
            return new MailboxSync { Received = received.ToList(), Sent = sent.ToList(), SentFolderRead = sentFolderRead, Taken = Now.LocalDateTime };
        }

        private static TurnSync.Plan Decide(ActivityList log, MailboxSync mailbox)
        {
            return TurnSync.Decide(log, mailbox, new[] { Me }, Now);
        }

        #region A turn another computer downloaded

        [Fact]
        public void A_turn_read_on_another_computer_is_filed_when_the_game_was_last_sent_from_here()
        {
            //Sent from here three weeks ago; the next turn came while only the other computer ran
            ActivityList log = Log(ActivityState.Sent, DaysAgo(25));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(26)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(25)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Equal(2u, Assert.Single(plan.ToFile).Uid);
            Assert.Empty(plan.Answered);
        }

        [Fact]
        public void A_turn_answered_on_the_other_computer_is_not_filed()
        {
            ActivityList log = Log(ActivityState.Sent, DaysAgo(25));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(26)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(25)), Went(2, DaysAgo(2)) });

            Assert.Empty(Decide(log, mailbox).ToFile);
        }

        [Fact]
        public void The_turn_this_install_answered_is_not_filed_again()
        {
            //The newest turn in the mailbox is the one the player answered from here
            ActivityList log = Log(ActivityState.Sent, DaysAgo(2));
            MailboxSync mailbox = Mailbox(new[] { Came(1, DaysAgo(3)) }, new[] { Went(1, DaysAgo(2)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Empty(plan.ToFile);
            Assert.Empty(plan.Answered);
        }

        [Fact]
        public void Without_this_installs_send_in_the_Sent_folder_nothing_is_filed()
        {
            //An account whose sent mail is kept elsewhere: what the player answered on the other computer cannot be seen
            ActivityList log = Log(ActivityState.Sent, DaysAgo(25));
            MailboxSync noSends = Mailbox(new[] { Came(2, DaysAgo(3)) }, new MailboxTurn[0]);
            MailboxSync onlyOlderSends = Mailbox(new[] { Came(2, DaysAgo(3)) }, new[] { Went(1, DaysAgo(40)) });
            MailboxSync noFolder = Mailbox(new[] { Came(2, DaysAgo(3)) }, new MailboxTurn[0], sentFolderRead: false);

            Assert.Empty(Decide(log, noSends).ToFile);
            Assert.Empty(Decide(log, onlyOlderSends).ToFile);
            Assert.Empty(Decide(log, noFolder).ToFile);
        }

        [Fact]
        public void A_turn_sent_a_moment_ago_waits_for_the_next_look()
        {
            //The send may not be in the Sent folder yet, so the turn just answered looks owed
            ActivityList log = Log(ActivityState.Sent, Now.AddSeconds(-20));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(2)), Came(2, Now.AddSeconds(-5)) },
                new[] { Went(1, DaysAgo(1)) });

            Assert.Empty(Decide(log, mailbox).ToFile);
        }

        [Fact]
        public void A_turn_that_came_before_the_send_is_the_one_answered()
        {
            //The Sent folder lacks the last send but holds an earlier one within the margin: the line's time decides
            ActivityList log = Log(ActivityState.Sent, DaysAgo(1));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(1.2)) },
                new[] { Went(1, DaysAgo(1.5)) });

            Assert.Empty(Decide(log, mailbox).ToFile);
        }

        [Fact]
        public void The_next_turn_is_filed_over_a_waiting_one_answered_elsewhere()
        {
            //Turn 4 waits here; it was answered on the other computer, and turn 5 came and was read there
            ActivityList log = Log(ActivityState.Received, DaysAgo(10));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(10)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(9)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Equal(2u, Assert.Single(plan.ToFile).Uid);
            Assert.Empty(plan.Answered);
        }

        [Fact]
        public void A_waiting_turn_already_held_is_not_filed_again()
        {
            //Filed here when it came: the line is a few seconds newer than the email
            ActivityList log = Log(ActivityState.Received, DaysAgo(3).AddSeconds(15));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(10)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(9)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Empty(plan.ToFile);
            Assert.Empty(plan.Answered);
        }

        [Theory]
        [InlineData(ActivityState.Ended)]
        [InlineData(ActivityState.Pending)]
        public void A_game_that_is_ended_or_has_a_send_pending_is_left_alone(ActivityState status)
        {
            ActivityList log = Log(status, DaysAgo(25));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(26)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(25)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Empty(plan.ToFile);
            Assert.Empty(plan.Answered);
        }

        #endregion

        #region A turn loaded again on purpose

        [Fact]
        public void An_earlier_turn_loaded_on_purpose_stays_waiting_though_the_mailbox_shows_the_game_answered()
        {
            //The players went back: the turn of ten days ago is loaded again now, after two rounds since
            ActivityList log = Log(ActivityState.Received, Now.AddMinutes(-30));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(10)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(9)), Went(2, DaysAgo(2)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Empty(plan.Answered);
            Assert.Empty(plan.ToFile);
        }

        [Fact]
        public void An_earlier_turn_loaded_on_purpose_is_not_replaced_by_the_newest_one_owed()
        {
            ActivityList log = Log(ActivityState.Received, Now.AddMinutes(-30));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(10)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(9)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Empty(plan.Answered);
            Assert.Empty(plan.ToFile);
        }

        #endregion

        #region A game this install has no line for

        [Fact]
        public void A_game_begun_on_another_computer_is_filed()
        {
            ActivityList log = Log(ActivityState.Sent, DaysAgo(25), "Another game.asg");
            MailboxSync mailbox = Mailbox(new[] { Came(7, DaysAgo(5)) }, new MailboxTurn[0]);

            Assert.Equal(7u, Assert.Single(Decide(log, mailbox).ToFile).Uid);
        }

        [Fact]
        public void A_turn_owed_for_months_in_a_game_not_in_the_log_is_not_brought_back()
        {
            MailboxSync mailbox = Mailbox(new[] { Came(7, DaysAgo(TurnSync.NewGameDays + 1)) }, new MailboxTurn[0]);

            Assert.Empty(Decide(new ActivityList(), mailbox).ToFile);
        }

        [Fact]
        public void A_game_not_in_the_log_is_not_filed_when_the_Sent_folder_could_not_be_read()
        {
            MailboxSync mailbox = Mailbox(new[] { Came(7, DaysAgo(5)) }, new MailboxTurn[0], sentFolderRead: false);

            Assert.Empty(Decide(new ActivityList(), mailbox).ToFile);
        }

        [Fact]
        public void A_copy_from_the_players_own_address_in_the_inbox_counts_as_sent()
        {
            //The BCC-myself option: the answer shows in the inbox, from the player
            MailboxSync mailbox = Mailbox(new[] { Came(7, DaysAgo(5)), Came(8, DaysAgo(4), from: Me) }, new MailboxTurn[0]);

            Assert.Empty(Decide(new ActivityList(), mailbox).ToFile);
        }

        [Fact]
        public void The_games_truncated_file_name_still_finds_its_line()
        {
            //The game cuts a name at its first dot
            ActivityList log = Log(ActivityState.Sent, DaysAgo(25), "Battle v1.2 final.asg");
            MailboxSync mailbox = Mailbox(
                new[] { Came(2, DaysAgo(3), "Battle v1.asg") },
                new[] { Went(1, DaysAgo(25), "Battle v1.2 final.asg") });

            Assert.Equal(2u, Assert.Single(Decide(log, mailbox).ToFile).Uid);
        }

        #endregion

        #region A turn answered on another computer

        [Fact]
        public void A_waiting_turn_answered_elsewhere_shows_as_sent()
        {
            ActivityList log = Log(ActivityState.Received, DaysAgo(3));
            MailboxSync mailbox = Mailbox(new[] { Came(1, DaysAgo(3)) }, new[] { Went(1, DaysAgo(2)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            TurnSync.AnsweredTurn answered = Assert.Single(plan.Answered);
            Assert.Same(log.Activities[0], answered.Line);
            Assert.Equal(DaysAgo(2), answered.Sent);
            Assert.Equal(Opponent, answered.Recipients);
            Assert.Empty(plan.ToFile);
        }

        [Fact]
        public void A_paused_turn_answered_elsewhere_shows_as_sent()
        {
            ActivityList log = Log(ActivityState.Paused, DaysAgo(3));
            MailboxSync mailbox = Mailbox(new[] { Came(1, DaysAgo(3)) }, new[] { Went(1, DaysAgo(2)) });

            Assert.Single(Decide(log, mailbox).Answered);
        }

        [Fact]
        public void A_waiting_turn_stays_waiting_when_the_last_send_is_older_than_it()
        {
            //Its own email is no longer in the inbox (deleted, or it came through another account); the mailbox's
            //newest turn is the one before, which the player did answer
            ActivityList log = Log(ActivityState.Received, DaysAgo(1));
            MailboxSync mailbox = Mailbox(new[] { Came(1, DaysAgo(5)) }, new[] { Went(1, DaysAgo(4)) });

            TurnSync.Plan plan = Decide(log, mailbox);

            Assert.Empty(plan.Answered);
            Assert.Empty(plan.ToFile);
        }

        [Fact]
        public void A_round_played_elsewhere_brings_a_sent_line_up_to_date()
        {
            //Sent from here; the next turn came and was answered on the other computer
            ActivityList log = Log(ActivityState.Sent, DaysAgo(25));
            MailboxSync mailbox = Mailbox(
                new[] { Came(1, DaysAgo(26)), Came(2, DaysAgo(3)) },
                new[] { Went(1, DaysAgo(25)), Went(2, DaysAgo(2)) });

            Assert.Equal(DaysAgo(2), Assert.Single(Decide(log, mailbox).Answered).Sent);
        }

        [Fact]
        public void A_line_newer_than_the_look_at_the_mailbox_is_left_alone()
        {
            //A turn filed while the mailbox was being read is not in what was read
            ActivityList log = Log(ActivityState.Received, Now.AddSeconds(5));
            MailboxSync mailbox = Mailbox(new[] { Came(1, DaysAgo(3)) }, new[] { Went(1, Now.AddSeconds(10)) });

            Assert.Empty(Decide(log, mailbox).Answered);
        }

        #endregion
    }

    /// <summary>The mail checker's part: reading the turns a folder holds, and filing the ones asked for.</summary>
    [Collection(nameof(ProcessStateCollection))]
    public class TurnSyncMailboxTests : IDisposable
    {
        private const string Me = "me@example.com";
        private const string Opponent = "opponent@example.com";
        private const string Game = "Swolterwood 1v1.asg";

        private readonly string _root;
        private readonly string _holding;
        private readonly string _oldAppData;
        private readonly ITestOutputHelper _output;

        public TurnSyncMailboxTests(ITestOutputHelper output)
        {
            _output = output;
            _root = Path.Combine(Path.GetTempPath(), "AowEmailWrapper.Tests", Guid.NewGuid().ToString("N"));
            string appData = Path.Combine(_root, "AppData");
            Directory.CreateDirectory(appData);
            _oldAppData = Environment.GetEnvironmentVariable("APPDATA");
            Environment.SetEnvironmentVariable("APPDATA", appData);
            ForgetAppDataFolders();

            _holding = Path.Combine(_root, "CheckEmail");
            Directory.CreateDirectory(_holding);
        }

        public void Dispose()
        {
            Environment.SetEnvironmentVariable("APPDATA", _oldAppData);
            ForgetAppDataFolders();
            try { Directory.Delete(_root, true); } catch { }
        }

        private static void ForgetAppDataFolders()
        {
            foreach (FieldInfo field in typeof(AppDataHelper).GetFields(BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.FieldType == typeof(DirectoryInfo)))
            {
                field.SetValue(null, null);
            }
        }

        private static MimeMessage TurnEmail(string from, string fileName = Game, int turn = 0, DateTimeOffset? date = null)
        {
            MimeMessage message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(from));
            message.To.Add(MailboxAddress.Parse(from == Me ? Opponent : Me));
            message.Subject = "AoW email game";
            if (date.HasValue)
            {
                message.Date = date.Value;
            }
            string text = "Age of Wonders email game";
            if (turn > 0)
            {
                //As the game and the Wrapper's turn log write it: the heading names the turn, the log's lines earlier ones
                text = "Age of Wonders email game\r\n--------\r\nName: Swolterwood\r\nMap: Swolterwood\r\nTurn: " + turn +
                    "\r\n\r\nTurn Log\r\n--------\r\n\r\nTurn: " + (turn - 1) + "; " + Opponent + "; 2026-11-17T14:10:08; 43 minutes\r\n";
            }
            BodyBuilder body = new BodyBuilder { TextBody = text };
            body.Attachments.Add(fileName, new byte[] { 2, 2, 2, 2 });
            message.Body = body.ToMessageBody();
            return message;
        }

        private static MimeMessage Letter()
        {
            MimeMessage message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(Opponent));
            message.To.Add(MailboxAddress.Parse(Me));
            message.Subject = "Hello";
            message.Body = new TextPart("plain") { Text = "No save game here" };
            return message;
        }

        private ImapPoller Poller(Action<AowGameSavedEventArgs> record)
        {
            AowGameManager games = new AowGameManager(_holding, new AowGame[0], null);
            games.OnGameSaved += (sender, e) => record(e);
            return new ImapPoller("imap.example.com", 993, SSLType.SSL, Me, "secret", 10, EmailSaveFolder.EmailIn, games);
        }

        [Fact]
        public void The_first_look_takes_the_read_turns_and_leaves_unread_mail_to_the_check()
        {
            DateTime now = DateTime.Now;
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent), seen: true, now.AddDays(-40));
            inbox.Add(2, Letter(), seen: true, now.AddDays(-2));
            inbox.Add(3, TurnEmail(Opponent, "Unread.asg"), seen: false, now.AddDays(-1));

            ImapPoller.FolderView view = null;
            List<MailboxTurn> turns = Poller(e => { }).ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);

            MailboxTurn turn = Assert.Single(turns);
            Assert.Equal(1u, turn.Uid);
            Assert.Equal(Opponent, turn.From);
            Assert.Null(turn.Recipients);
        }

        [Fact]
        public void A_later_look_adds_what_was_read_since_and_fetches_no_message_twice()
        {
            DateTime now = DateTime.Now;
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent), seen: true, now.AddDays(-40));
            ImapPoller poller = Poller(e => { });
            ImapPoller.FolderView view = null;
            poller.ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);

            //Another computer's Wrapper downloads a new turn and marks it as read
            inbox.Add(2, TurnEmail(Opponent, "Second.asg"), seen: true, now);
            List<MailboxTurn> turns = poller.ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);
            int fetched = inbox.Fetched;
            poller.ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);

            Assert.Equal(new uint[] { 1, 2 }, turns.Select(turn => turn.Uid).ToArray());
            Assert.Equal(fetched, inbox.Fetched);
        }

        [Fact]
        public void A_renumbered_folder_is_looked_through_anew()
        {
            DateTime now = DateTime.Now;
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent), seen: true, now.AddDays(-40));
            ImapPoller poller = Poller(e => { });
            ImapPoller.FolderView view = null;
            poller.ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);

            inbox.UidValidity = 2;
            List<MailboxTurn> turns = poller.ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);

            Assert.Equal(1u, Assert.Single(turns).Uid);
        }

        [Fact]
        public void A_sent_turn_carries_whom_it_went_to()
        {
            FakeInbox sent = FakeInbox.Create();
            sent.Add(1, TurnEmail(Me), seen: true, DateTime.Now.AddDays(-1));

            ImapPoller.FolderView view = null;
            MailboxTurn turn = Assert.Single(Poller(e => { }).ReadTurns(sent.Folder, ref view, true, CancellationToken.None));

            Assert.Equal(Opponent, turn.Recipients);
        }

        /// <summary>
        /// Against the real accounts and the real activity log, reading only: what a mail check would now file and
        /// show as sent. Nothing is downloaded, marked or written.
        /// </summary>
        [LiveFact]
        public void Every_imap_account_is_compared_with_the_activity_log()
        {
            string folder = Path.Combine(TestEnvironment.RealAppData, "AowEmailWrapper");
            Config config = FileHelper.LoadXmlFile<Config>(Path.Combine(folder, "Config", "config.xml"));
            ActivityList log = FileHelper.LoadXmlFile<ActivityList>(Path.Combine(folder, "ActivityLog", "activity.xml"));
            Assert.True(config != null && config.AccountsList != null && config.AccountsList.Accounts.Count > 0, "no accounts configured");
            Assert.NotNull(log);

            List<string> own = new List<string>();
            foreach (AccountConfigValues account in config.AccountsList.Accounts)
            {
                if (account.PollingConfig != null && !string.IsNullOrEmpty(account.PollingConfig.Username))
                {
                    own.Add(account.PollingConfig.Username);
                }
                if (account.SmtpConfig != null && !string.IsNullOrEmpty(account.SmtpConfig.EmailAddress))
                {
                    own.Add(account.SmtpConfig.EmailAddress);
                }
            }

            foreach (AccountConfigValues account in config.AccountsList.Accounts)
            {
                PollingConfigValues polling = account.PollingConfig;
                if (polling == null || polling.EmailType != EmailType.IMAP || MicrosoftOAuth.IsProvider(account.OAuthProvider))
                {
                    continue;
                }

                using (ImapClient imap = new ImapClient())
                {
                    imap.Connect(polling.Server, polling.Port, MailHelper.ToSecureSocketOptions(polling.SSLType));
                    MailHelper.Authenticate(imap, polling.Username, polling.PasswordTrue, account.OAuthProvider);

                    ImapPoller poller = Poller(e => { });
                    MailboxSync mailbox = new MailboxSync { Taken = DateTime.Now };
                    System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();

                    imap.Inbox.Open(FolderAccess.ReadOnly);
                    ImapPoller.FolderView inboxView = null;
                    mailbox.Received = poller.ReadTurns(imap.Inbox, ref inboxView, false, CancellationToken.None);
                    long first = watch.ElapsedMilliseconds;
                    poller.ReadTurns(imap.Inbox, ref inboxView, false, CancellationToken.None);
                    long again = watch.ElapsedMilliseconds - first;

                    IMailFolder sent = imap.GetFolder(SpecialFolder.Sent);
                    sent.Open(FolderAccess.ReadOnly);
                    ImapPoller.FolderView sentView = null;
                    mailbox.Sent = poller.ReadTurns(sent, ref sentView, true, CancellationToken.None);
                    mailbox.SentFolderRead = true;

                    TurnSync.Plan plan = TurnSync.Decide(log, mailbox, own, DateTimeOffset.Now);

                    _output.WriteLine("{0}: {1} read turn(s), {2} sent turn(s); first look {3} ms, a later look {4} ms, all {5} ms",
                        account.Name, mailbox.Received.Count, mailbox.Sent.Count, first, again, watch.ElapsedMilliseconds);
                    //The newest turns of each game with a line that is not ended, as the mailbox holds them
                    foreach (Activity line in log.Activities.Where(activity => activity.Status != ActivityState.Ended))
                    {
                        string key = ContactHistory.GameKey(line.FileName);
                        _output.WriteLine("  {0}: line {1} of {2:u}", line.FileName, line.Status, new DateTime(long.Parse(line.DateTicks), DateTimeKind.Local).ToUniversalTime());
                        foreach (var entry in mailbox.Received.Where(turn => turn.GameKey == key).Select(turn => new { Turn = turn, Way = "came" })
                            .Concat(mailbox.Sent.Where(turn => turn.GameKey == key).Select(turn => new { Turn = turn, Way = "went" }))
                            .OrderByDescending(entry => entry.Turn.Date).Take(6))
                        {
                            _output.WriteLine("      {0} {1:u} uid {2} {3}", entry.Way, entry.Turn.Date.ToUniversalTime(), entry.Turn.Uid, entry.Way == "came" ? "from " + entry.Turn.From : "to " + entry.Turn.Recipients);
                        }
                    }
                    foreach (MailboxTurn turn in plan.ToFile)
                    {
                        _output.WriteLine("  to file: {0}, came {1:u}", turn, turn.Arrived);
                    }
                    foreach (TurnSync.AnsweredTurn answered in plan.Answered)
                    {
                        _output.WriteLine("  answered elsewhere: {0} ({1}), sent {2:u} to {3}", answered.Line.FileName, answered.Line.Status, answered.Sent, answered.Recipients);
                    }
                    imap.Disconnect(true);
                }

                //The mail checker's own round, twice on one connection as the watcher does: the inbox must be left
                //open for it, and the second round must not go through the folders again. Nothing is asked to be filed.
                using (ImapClient imap = new ImapClient())
                {
                    imap.Connect(polling.Server, polling.Port, MailHelper.ToSecureSocketOptions(polling.SSLType));
                    MailHelper.Authenticate(imap, polling.Username, polling.PasswordTrue, account.OAuthProvider);
                    imap.Inbox.Open(FolderAccess.ReadWrite);

                    ImapPoller poller = Poller(e => { });
                    List<MailboxSync> rounds = new List<MailboxSync>();
                    poller.OnMailboxSynced += (sender, mailbox) => rounds.Add(mailbox);

                    System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                    poller.SyncWithMailbox(imap, CancellationToken.None);
                    long first = watch.ElapsedMilliseconds;
                    Assert.True(imap.Inbox.IsOpen && imap.Inbox.Access == FolderAccess.ReadWrite, "the inbox should be left open for the mail check");
                    poller.SyncWithMailbox(imap, CancellationToken.None);
                    long second = watch.ElapsedMilliseconds - first;
                    Assert.True(imap.Inbox.IsOpen && imap.Inbox.Access == FolderAccess.ReadWrite, "the inbox should be left open for the mail check");

                    Assert.Equal(2, rounds.Count);
                    Assert.True(rounds[0].SentFolderRead && rounds[1].SentFolderRead);
                    Assert.Equal(rounds[0].Received.Count, rounds[1].Received.Count);
                    Assert.Equal(rounds[0].Sent.Count, rounds[1].Sent.Count);
                    Assert.True(rounds[0].Sent.Count > 0);
                    _output.WriteLine("{0}: the checker's round took {1} ms, the next one {2} ms", account.Name, first, second);
                    imap.Disconnect(true);
                }
            }
        }

        [Fact]
        public void A_later_look_goes_back_to_the_last_one_when_that_is_longer_ago_than_the_usual_days()
        {
            //The computer slept for two weeks; another computer read a turn ten days ago
            DateTime now = DateTime.Now;
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent), seen: true, now.AddDays(-40));
            ImapPoller poller = Poller(e => { });
            ImapPoller.FolderView view = null;
            poller.ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);
            inbox.Add(2, TurnEmail(Opponent, "Second.asg"), seen: true, now.AddDays(-10));

            view.LastLook = now.AddDays(-14);
            List<MailboxTurn> turns = poller.ReadTurns(inbox.Folder, ref view, false, CancellationToken.None);

            Assert.Equal(new uint[] { 1, 2 }, turns.Select(turn => turn.Uid).ToArray());
            Assert.True(view.LastLook > now.AddMinutes(-1));
        }

        [Fact]
        public void A_resend_of_a_turn_answered_since_is_neither_filed_nor_announced()
        {
            MimeMessage resend = TurnEmail(Opponent);
            resend.Date = DateTimeOffset.Now.AddDays(-2);
            ResendHelper.Renew(resend);
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(5, resend, seen: true, DateTime.Now.AddDays(-1));
            int offered = 0;
            ImapPoller poller = Poller(e => { offered++; e.Recorded = true; });
            poller.IsAnsweredResend = (fileName, firstSent) => true;
            List<int> announced = new List<int>();
            poller.OnTurnsRecovered += (sender, count) => announced.Add(count);

            int filed = poller.FileOwedTurns(inbox.Folder, new[] { new MailboxTurn { Uid = 5, FileName = Game, From = Opponent } }, CancellationToken.None);

            Assert.Equal(0, filed);
            Assert.Equal(0, offered);
            Assert.Empty(announced);
        }

        #region Turn history

        [Theory]
        [InlineData("Age of Wonders email game\r\n----\r\nName: X\r\nMap: Y\r\nTurn: 23\r\n\r\nTurn Log\r\n----\r\nTurn: 22; a@example.com; 2026-11-17T14:10:08; 43 minutes", "23")]
        [InlineData("Turn: 7\n", "7")]
        [InlineData("Age of Wonders email game ---- Name: X Map: Y Turn: 23 Players: A at a@example.com Turn Log ---- Turn: 22; a@example.com; 2026-11-17T14:10:08; 43 minutes", "23")]
        [InlineData("Name: Last Turn: the return Map: Y Turn: 5", "5")]
        [InlineData("No heading here\r\nTurn: 22; a@example.com; 2026-11-17T14:10:08; 43 minutes", null)]
        [InlineData("", null)]
        [InlineData(null, null)]
        public void The_turn_is_read_from_the_heading_of_an_emails_text(string body, string expected)
        {
            Assert.Equal(expected, ContactHistory.TurnNumberIn(body));
        }

        [Fact]
        public void A_games_history_lists_what_came_and_what_went_newest_first_with_the_turns()
        {
            DateTimeOffset now = DateTimeOffset.Now;
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent, turn: 4, date: now.AddDays(-9)), seen: true, now.AddDays(-9).LocalDateTime);
            inbox.Add(2, TurnEmail(Opponent, "Another game.asg", turn: 9, date: now.AddDays(-5)), seen: true, now.AddDays(-5).LocalDateTime);
            inbox.Add(3, TurnEmail(Opponent, turn: 5, date: now.AddDays(-3)), seen: false, now.AddDays(-3).LocalDateTime);
            //BCC myself: the player's own turn shows in the inbox too, and is listed once, from the Sent folder
            inbox.Add(4, TurnEmail(Me, turn: 4, date: now.AddDays(-8)), seen: true, now.AddDays(-8).LocalDateTime);
            inbox.Add(5, TurnEmail(Opponent, turn: 1, date: now.AddDays(-ImapPoller.HistoryDays - 5)), seen: true, now.AddDays(-ImapPoller.HistoryDays - 5).LocalDateTime);
            FakeInbox sent = FakeInbox.Create();
            sent.Add(1, TurnEmail(Me, turn: 4, date: now.AddDays(-8)), seen: true, now.AddDays(-8).LocalDateTime);
            ImapPoller poller = Poller(e => { });
            poller.OwnAddresses = new[] { Me };

            List<MailboxTurn> history = poller.TurnHistory(inbox.Folder, sent.Folder, Game, new[] { Me, Opponent }, CancellationToken.None);

            Assert.Equal(new[] { "came 3 turn 5", "went 1 turn 4", "came 1 turn 4" },
                history.Select(turn => (turn.Outgoing ? "went " : "came ") + turn.Uid + " turn " + turn.TurnNumber).ToArray());
            Assert.Equal(Opponent, history[1].Recipients);
            Assert.Equal(Opponent, history[0].From);
            Assert.Equal(0, inbox.Downloads);
        }

        [Fact]
        public void A_history_without_a_Sent_folder_lists_what_came()
        {
            DateTimeOffset now = DateTimeOffset.Now;
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent, turn: 4, date: now.AddDays(-9)), seen: true, now.AddDays(-9).LocalDateTime);

            List<MailboxTurn> history = Poller(e => { }).TurnHistory(inbox.Folder, null, Game, null, CancellationToken.None);

            Assert.Equal(1u, Assert.Single(history).Uid);
        }

        [Fact]
        public void With_the_players_known_only_their_mail_is_looked_through()
        {
            DateTimeOffset now = DateTimeOffset.Now;
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent, turn: 4, date: now.AddDays(-9)), seen: true, now.AddDays(-9).LocalDateTime);
            inbox.Add(2, Letter(), seen: true, now.AddDays(-2).LocalDateTime);
            MimeMessage stranger = TurnEmail("stranger@example.com", turn: 5, date: now.AddDays(-1));
            inbox.Add(3, stranger, seen: true, now.AddDays(-1).LocalDateTime);

            List<MailboxTurn> history = Poller(e => { }).TurnHistory(inbox.Folder, null, Game, new[] { Opponent }, CancellationToken.None);

            Assert.Equal(1u, Assert.Single(history).Uid);
        }

        [Fact]
        public void An_earlier_turn_is_loaded_from_its_email_even_as_a_resend_answered_since()
        {
            //Going back a turn: the old turn is wanted again, though the player has played on since
            MimeMessage old = TurnEmail(Opponent);
            old.Date = DateTimeOffset.Now.AddDays(-9);
            ResendHelper.Renew(old);
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, old, seen: true, DateTime.Now.AddDays(-9));
            List<AowGameSavedEventArgs> recorded = new List<AowGameSavedEventArgs>();
            ImapPoller poller = Poller(e => { e.Recorded = true; recorded.Add(e); });
            poller.IsAnsweredResend = (fileName, firstSent) => true;

            ImapPoller.RestartResult result = poller.LoadTurn(inbox.Folder, 1, Game, CancellationToken.None);

            Assert.Equal(ImapPoller.RestartResult.Restarted, result);
            Assert.Equal(Opponent, Assert.Single(recorded).Sender);
            Assert.Equal(new byte[] { 2, 2, 2, 2 }, File.ReadAllBytes(Path.Combine(_holding, Game)));
            //The mailbox is left as it was
            Assert.True(inbox.IsSeen(1));
            //And the sync does not hand the same email to the player a second time
            Assert.Equal(0, poller.FileOwedTurns(inbox.Folder, new[] { new MailboxTurn { Uid = 1, FileName = Game, From = Opponent } }, CancellationToken.None));
        }

        [Fact]
        public void An_email_of_another_game_is_not_loaded()
        {
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(1, TurnEmail(Opponent, "Another game.asg"), seen: true, DateTime.Now.AddDays(-1));
            int offered = 0;

            ImapPoller.RestartResult result = Poller(e => offered++).LoadTurn(inbox.Folder, 1, Game, CancellationToken.None);

            Assert.Equal(ImapPoller.RestartResult.NotFound, result);
            Assert.Equal(0, offered);
        }

        #endregion

        /// <summary>
        /// Against the real accounts, reading only: the history of each game that is not ended, as the Turn history
        /// window lists it. With AOW_HISTORY_PNG set, the window of the first game is drawn to that file.
        /// </summary>
        [LiveFact]
        public void Every_game_in_play_has_its_history_read()
        {
            string folder = Path.Combine(TestEnvironment.RealAppData, "AowEmailWrapper");
            Config config = FileHelper.LoadXmlFile<Config>(Path.Combine(folder, "Config", "config.xml"));
            ActivityList log = FileHelper.LoadXmlFile<ActivityList>(Path.Combine(folder, "ActivityLog", "activity.xml"));
            string picture = Environment.GetEnvironmentVariable("AOW_HISTORY_PNG");

            foreach (AccountConfigValues account in config.AccountsList.Accounts)
            {
                PollingConfigValues polling = account.PollingConfig;
                if (polling == null || polling.EmailType != EmailType.IMAP || MicrosoftOAuth.IsProvider(account.OAuthProvider))
                {
                    continue;
                }
                AowGameManager games = new AowGameManager(_holding, new AowGame[0], null);
                ImapPoller poller = new ImapPoller(polling.Server, polling.Port, polling.SSLType, polling.Username, polling.PasswordTrue, 10, EmailSaveFolder.EmailIn, games);
                poller.OAuthProvider = account.OAuthProvider;
                poller.OwnAddresses = new[] { polling.Username };

                foreach (Activity line in log.Activities.Where(activity => activity.Status != ActivityState.Ended && activity.AccountName == account.Name))
                {
                    System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                    string error;
                    List<MailboxTurn> history = poller.TurnHistory(line.FileName, (line.Players ?? string.Empty).Split(';'), out error);
                    Assert.True(history != null, error);
                    _output.WriteLine("{0}: {1} email(s) in {2} ms; players {3}", line.FileName, history.Count, watch.ElapsedMilliseconds, line.Players);
                    foreach (MailboxTurn turn in history.Take(8))
                    {
                        _output.WriteLine("   {0:u} turn {1} {2}", turn.Date.ToUniversalTime(), turn.TurnNumber, turn.Outgoing ? "went to " + turn.Recipients : "came from " + turn.From);
                    }

                    if (!string.IsNullOrEmpty(picture))
                    {
                        AowEmailWrapper.Localization.Translator.SetLanguage(AowEmailWrapper.Localization.Translator.DefaultLanguageCode, LocalizationTests.Load());
                        using (AowEmailWrapper.Controls.TurnHistoryDialog dialog = new AowEmailWrapper.Controls.TurnHistoryDialog(line.FileName, (line.Players ?? string.Empty).Split(';')))
                        {
                            dialog.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
                            dialog.Location = new System.Drawing.Point(-3000, -3000);
                            dialog.Show();
                            dialog.ShowHistory(history, "none");
                            System.Windows.Forms.Application.DoEvents();
                            using (System.Drawing.Bitmap image = new System.Drawing.Bitmap(dialog.Width, dialog.Height))
                            {
                                dialog.DrawToBitmap(image, new System.Drawing.Rectangle(0, 0, dialog.Width, dialog.Height));
                                image.Save(picture, System.Drawing.Imaging.ImageFormat.Png);
                            }
                        }
                        picture = null;
                    }
                }
            }
        }

        [Fact]
        public void A_turn_asked_for_is_filed_and_announced_once()
        {
            FakeInbox inbox = FakeInbox.Create();
            inbox.Add(5, TurnEmail(Opponent), seen: true, DateTime.Now.AddDays(-1));
            List<AowGameSavedEventArgs> recorded = new List<AowGameSavedEventArgs>();
            ImapPoller poller = Poller(e => { e.Recorded = true; recorded.Add(e); });
            List<int> announced = new List<int>();
            poller.OnTurnsRecovered += (sender, count) => announced.Add(count);
            MailboxTurn[] owed = { new MailboxTurn { Uid = 5, FileName = Game, From = Opponent } };

            int first = poller.FileOwedTurns(inbox.Folder, owed, CancellationToken.None);
            int second = poller.FileOwedTurns(inbox.Folder, owed, CancellationToken.None);

            Assert.Equal(1, first);
            Assert.Equal(0, second);
            Assert.Equal(Opponent, Assert.Single(recorded).Sender);
            Assert.Equal(new[] { 1 }, announced.ToArray());
            Assert.Equal(1, inbox.Downloads);
        }
    }
}
