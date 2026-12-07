using System;
using System.Collections.Generic;
using System.Linq;
using AowEmailWrapper.ConfigFramework;

namespace AowEmailWrapper.Helpers
{
    /// <summary>
    /// What a mailbox holds of the player's games, as a mail checker last saw it: the turns that came and are
    /// read, and the turns that went. Handed to the main form, which owns the activity log, to be compared with it.
    /// </summary>
    public class MailboxSync
    {
        public MailboxSync()
        {
            Received = new List<MailboxTurn>();
            Sent = new List<MailboxTurn>();
            ToFile = new List<MailboxTurn>();
        }

        /// <summary>The read messages in the inbox that carry a save game. Unread ones are the mail check's.</summary>
        public List<MailboxTurn> Received { get; set; }

        /// <summary>The messages in the Sent folder that carry a save game.</summary>
        public List<MailboxTurn> Sent { get; set; }

        /// <summary>False when the account has no Sent folder or it could not be read: what went is then unknown.</summary>
        public bool SentFolderRead { get; set; }

        /// <summary>When the look at the mailbox began, by this computer's clock (local time).</summary>
        public DateTime Taken { get; set; }

        /// <summary>Filled in by the main form: the turns this install is to download and file.</summary>
        public List<MailboxTurn> ToFile { get; set; }
    }

    /// <summary>
    /// Keeps an install in step with the player's other computers. A player with a desktop and a laptop runs a
    /// Wrapper on each, on one mailbox. Whichever checks first downloads a turn and marks its email as read, and the
    /// other, which only downloads unread mail, never sees it; a turn answered on the one stays waiting on the other.
    /// The mailbox knows better than either: the turn that came last, and, in the Sent folder, whether the player
    /// has answered it. So after each mail check an install compares the two with its activity log, files the turn
    /// the player still owes when it does not hold it, and shows a turn answered elsewhere as sent.
    /// </summary>
    public static class TurnSync
    {
        /// <summary>
        /// How far two clocks may disagree: this computer's, which dates the activity log's lines, and the mail
        /// server's or another computer's, which date the mail. Also how long a sent turn may take to show in the
        /// Sent folder.
        /// </summary>
        public static readonly TimeSpan ClockMargin = TimeSpan.FromMinutes(2);

        /// <summary>
        /// How much earlier than a line's time the Sent folder's copy of that send may be dated. A line's time is this
        /// computer's local time when the turn went, without its time zone, so a zone changed since (a laptop that
        /// travelled) moves it by up to the difference between two zones, which is never more than 26 hours.
        /// </summary>
        public static readonly TimeSpan ZoneMargin = TimeSpan.FromHours(26);

        /// <summary>
        /// How lately the turn of a game this install has no line for must have come to be filed. A game begun on
        /// another computer is a matter of days; a turn owed for months in a game long dropped from the log is not
        /// brought back.
        /// </summary>
        public const int NewGameDays = 30;

        /// <summary>A turn the Sent folder shows as answered, from another computer, and the game's line here.</summary>
        public class AnsweredTurn
        {
            public Activity Line { get; set; }
            public DateTimeOffset Sent { get; set; }
            public string Recipients { get; set; }
        }

        public class Plan
        {
            public Plan()
            {
                ToFile = new List<MailboxTurn>();
                Answered = new List<AnsweredTurn>();
            }

            /// <summary>Turns the player owes that this install does not hold: to download and file.</summary>
            public List<MailboxTurn> ToFile { get; private set; }

            /// <summary>Turns the player answered elsewhere: their lines are to show that send.</summary>
            public List<AnsweredTurn> Answered { get; private set; }
        }

        /// <summary>
        /// Compares the mailbox with the activity log, game by game. Nothing is changed here.
        ///
        /// The player owes a game's newest received turn when nothing sent for that game is newer (a copy from one
        /// of the player's own addresses in the inbox counts as sent, as with the BCC-myself option). Such a turn is
        /// filed when this install does not hold it:
        /// - the log has no line for the game, the Sent folder was read, and the turn came within
        ///   <see cref="NewGameDays"/> days: a game begun on another computer;
        /// - the game's line is Sent, and the turn came after that send. The Sent folder must hold that very send
        ///   or a later one, as proof that it records what this player sends: with an account whose sent mail is
        ///   kept elsewhere, a turn answered on the other computer would look owed for ever. A line newer than the
        ///   look at the mailbox is left for the next one, as its send may not have been in the folder yet;
        /// - the game's line is a waiting turn, the turn in the mailbox came after it, and the Sent folder holds a
        ///   send of that game: the player answered the waiting turn elsewhere and the next one has come.
        ///
        /// A waiting (or paused) turn was answered elsewhere when the player owes nothing in that game and the
        /// newest send is later than the line. A Sent line is brought up to date the same way when a whole round was
        /// played elsewhere since (a turn came after the line and was answered), so its date, and what other players'
        /// Wrappers are told about where the turn went, are those of the last send.
        /// </summary>
        public static Plan Decide(ActivityList log, MailboxSync mailbox, IEnumerable<string> ownAddresses, DateTimeOffset now)
        {
            Plan plan = new Plan();
            if (log == null || mailbox == null)
            {
                return plan;
            }

            HashSet<string> own = new HashSet<string>(
                (ownAddresses ?? Enumerable.Empty<string>()).Where(address => !string.IsNullOrWhiteSpace(address)).Select(address => address.Trim()),
                StringComparer.OrdinalIgnoreCase);
            List<MailboxTurn> received = mailbox.Received ?? new List<MailboxTurn>();

            ILookup<string, MailboxTurn> sends = (mailbox.Sent ?? new List<MailboxTurn>())
                .Concat(received.Where(turn => own.Contains(turn.From ?? string.Empty)))
                .ToLookup(turn => turn.GameKey);

            Dictionary<string, Activity> lines = new Dictionary<string, Activity>();
            foreach (Activity activity in log.Activities.Where(activity => !string.IsNullOrEmpty(activity.FileName) && TicksOf(activity) > 0))
            {
                string key = ContactHistory.GameKey(activity.FileName);
                Activity known;
                if (!lines.TryGetValue(key, out known) || TicksOf(activity) > TicksOf(known))
                {
                    lines[key] = activity;
                }
            }

            DateTimeOffset taken = new DateTimeOffset(DateTime.SpecifyKind(mailbox.Taken, DateTimeKind.Local));

            foreach (IGrouping<string, MailboxTurn> game in received.Where(turn => !own.Contains(turn.From ?? string.Empty)).GroupBy(turn => turn.GameKey))
            {
                MailboxTurn newest = game.OrderByDescending(turn => turn.Date).ThenByDescending(turn => turn.Uid).First();
                DateTimeOffset came = newest.Arrived ?? newest.Date;
                List<MailboxTurn> sent = sends[game.Key].ToList();
                MailboxTurn lastSend = sent.OrderByDescending(turn => turn.Date).FirstOrDefault();
                bool owed = lastSend == null || lastSend.Date < newest.Date;

                Activity line;
                lines.TryGetValue(game.Key, out line);

                if (line == null)
                {
                    if (owed && mailbox.SentFolderRead && came >= now.AddDays(-NewGameDays))
                    {
                        plan.ToFile.Add(newest);
                    }
                    continue;
                }

                DateTimeOffset lineTime = new DateTimeOffset(new DateTime(TicksOf(line), DateTimeKind.Local));
                bool waiting = line.Status == ActivityState.Received || line.Status == ActivityState.Paused;

                if (owed)
                {
                    if (line.Status == ActivityState.Sent)
                    {
                        if (came > lineTime &&
                            lineTime < taken - ClockMargin &&
                            sent.Any(turn => turn.Date >= lineTime - ZoneMargin))
                        {
                            plan.ToFile.Add(newest);
                        }
                    }
                    else if (waiting)
                    {
                        if (came > lineTime + ClockMargin && sent.Count > 0)
                        {
                            plan.ToFile.Add(newest);
                        }
                    }
                }
                else if (lineTime < taken &&
                    ((waiting && lastSend.Date > lineTime) ||
                     (line.Status == ActivityState.Sent && came > lineTime + ClockMargin && lastSend.Date > lineTime + ClockMargin)))
                {
                    plan.Answered.Add(new AnsweredTurn { Line = line, Sent = lastSend.Date, Recipients = lastSend.Recipients });
                }
            }

            return plan;
        }

        private static long TicksOf(Activity activity)
        {
            long ticks;
            return long.TryParse(activity.DateTicks, out ticks) ? ticks : 0;
        }
    }
}
