using System;
using System.Drawing;
using System.Drawing.Imaging;
using AowEmailWrapper.ConfigFramework;
using AowEmailWrapper.Helpers;
using AowEmailWrapper.Pollers;
using MailKit;
using Xunit;

namespace AowEmailWrapper.Tests
{
    public class TrayIconAndPollingTests
    {
        #region IMAP CountChanged and reopen detection

        [Fact]
        public void CountChanged_requests_a_scan_only_when_the_inbox_grows_outside_a_reopen()
        {
            int known = 100;

            //A new message arrives during IDLE
            Assert.True(ImapPoller.ShouldScanOnCountChanged(101, ref known, reopeningInbox: false));
            Assert.Equal(101, known);

            //Unchanged count (e.g. redundant EXISTS) does not rescan
            Assert.False(ImapPoller.ShouldScanOnCountChanged(101, ref known, reopeningInbox: false));
            Assert.Equal(101, known);

            //Deleting mail or expunging wrapper notices lowers the count and does not rescan
            Assert.False(ImapPoller.ShouldScanOnCountChanged(99, ref known, reopeningInbox: false));
            Assert.Equal(99, known);

            //A new message after a delete raises the count above the updated baseline and rescans
            Assert.True(ImapPoller.ShouldScanOnCountChanged(100, ref known, reopeningInbox: false));
            Assert.Equal(100, known);
        }

        [Fact]
        public void CountChanged_from_reopening_the_inbox_does_not_trigger_another_scan()
        {
            //MailKit's SELECT INBOX fires OnExists -> CountChanged unconditionally; during ReadSentFolder's
            //reopen it must only sync knownCount and never re-arm _scanRequest
            int known = 0;

            Assert.False(ImapPoller.ShouldScanOnCountChanged(500, ref known, reopeningInbox: true));
            Assert.Equal(500, known);
        }

        [Fact]
        public void InboxChangedWhileClosed_detects_real_arrivals_without_false_positives()
        {
            //Unchanged inbox after reopening from Sent
            Assert.False(ImapPoller.InboxChangedWhileClosed(10, 500, new UniqueId(1000), 10, 500, new UniqueId(1000)));

            //Message deleted while Sent was open (count dropped, UidNext unchanged)
            Assert.False(ImapPoller.InboxChangedWhileClosed(10, 500, new UniqueId(1000), 10, 499, new UniqueId(1000)));

            //Message arrived AND another was deleted while Sent was open: UidNext grew even though count stayed equal
            Assert.True(ImapPoller.InboxChangedWhileClosed(10, 500, new UniqueId(1000), 10, 500, new UniqueId(1001)));

            //Mailbox renumbered while Sent was open
            Assert.True(ImapPoller.InboxChangedWhileClosed(10, 500, new UniqueId(1000), 11, 500, new UniqueId(1000)));

            //Server without UidNext falls back to message count
            Assert.False(ImapPoller.InboxChangedWhileClosed(10, 500, null, 10, 500, null));
            Assert.False(ImapPoller.InboxChangedWhileClosed(10, 500, null, 10, 499, null));
            Assert.True(ImapPoller.InboxChangedWhileClosed(10, 500, null, 10, 501, null));
        }

        #endregion

        #region BasePoller IsChecking vs IsPolling

        private sealed class ProbePoller : BasePoller
        {
            public ProbePoller()
                : base("imap.example.com", 993, SSLType.SSL, "me@example.com", "secret", 10, EmailSaveFolder.EmailIn, null)
            { }

            public bool BeginCheck() { return TryPollBegin(); }
            public void EndCheck() { PollEnd(false, null); }
            public bool BeginConnection() { return TryBeginConnectionWork(); }
            public void EndConnection() { EndConnectionWork(false); }
        }

        [Fact]
        public void Background_connection_work_blocks_shutdown_without_marking_the_tray_as_checking()
        {
            ProbePoller poller = new ProbePoller();

            Assert.False(poller.IsPolling);
            Assert.False(poller.IsChecking);

            //Signing in, SyncWithMailbox, or TurnHistory: shutdown waits (IsPolling), tray stays clear (IsChecking)
            Assert.True(poller.BeginConnection());
            Assert.True(poller.IsPolling);
            Assert.False(poller.IsChecking);

            //Active incoming scan marks both
            Assert.True(poller.BeginCheck());
            Assert.True(poller.IsPolling);
            Assert.True(poller.IsChecking);

            //Finishing the incoming scan clears IsChecking even while background connection work continues
            poller.EndCheck();
            Assert.True(poller.IsPolling);
            Assert.False(poller.IsChecking);

            poller.EndConnection();
            Assert.False(poller.IsPolling);
            Assert.False(poller.IsChecking);
        }

        #endregion

        #region Tray icon state resolution and badge overlay

        [Theory]
        [InlineData(false, false, 0, IconState.Normal, IconState.None)]
        [InlineData(false, false, 2, IconState.EmailWaiting, IconState.None)]
        [InlineData(false, true, 0, IconState.Normal, IconState.Checking)]
        [InlineData(false, true, 1, IconState.EmailWaiting, IconState.Checking)]
        [InlineData(true, false, 0, IconState.Normal, IconState.Sending)]
        [InlineData(true, false, 3, IconState.EmailWaiting, IconState.Sending)]
        [InlineData(true, true, 2, IconState.EmailWaiting, IconState.Sending)]
        public void Tray_state_keeps_the_waiting_envelope_underneath_checking_and_sending(
            bool sending, bool checking, int waiting, IconState expectedBase, IconState expectedActivity)
        {
            IconState baseState;
            IconState activity;
            Main.ResolveTrayState(sending, checking, waiting, out baseState, out activity);

            Assert.Equal(expectedBase, baseState);
            Assert.Equal(expectedActivity, activity);
        }

        [Fact]
        public void Overlay_preserves_the_underlying_icon_and_distinguishes_checking_from_sending()
        {
            using (Bitmap waiting = ImageListLoader.LoadBitmap("Main", IconState.EmailWaiting.ToString()))
            using (Bitmap normal = MakeSolidBitmap(16, 16, Color.FromArgb(255, 200, 150, 40)))
            {
                Assert.NotNull(waiting);
                Assert.Equal(16, waiting.Width);
                Assert.Equal(16, waiting.Height);
                Assert.Equal(0, waiting.GetPixel(0, 0).A);

                using (Bitmap normalChecking = TrayIconBuilder.Compose(normal, IconState.Checking))
                using (Bitmap waitingChecking = TrayIconBuilder.Compose(waiting, IconState.Checking))
                using (Bitmap waitingSending = TrayIconBuilder.Compose(waiting, IconState.Sending))
                using (Bitmap waitingPlain = TrayIconBuilder.Compose(waiting, IconState.None))
                {
                    //Upper-left pixels stay those of the underlying icon so Normal and EmailWaiting stay distinct
                    Assert.Equal(normal.GetPixel(3, 3), normalChecking.GetPixel(3, 3));
                    Assert.Equal(waiting.GetPixel(3, 3), waitingChecking.GetPixel(3, 3));
                    Assert.NotEqual(normalChecking.GetPixel(3, 3), waitingChecking.GetPixel(3, 3));

                    //None leaves the base bitmap untouched
                    Assert.Equal(waiting.GetPixel(11, 11), waitingPlain.GetPixel(11, 11));

                    //Checking and Sending draw opaque green arrow badges in the bottom-right corner
                    //and differ in direction (narrow tip at bottom for Checking, wide shaft base at bottom for Sending)
                    Assert.Equal(255, waitingChecking.GetPixel(11, 15).A);
                    Assert.Equal(255, waitingSending.GetPixel(11, 7).A);
                    Assert.NotEqual(waitingChecking.GetPixel(11, 11), waitingPlain.GetPixel(11, 11));
                    Assert.NotEqual(waitingChecking.GetPixel(9, 15), waitingSending.GetPixel(9, 15));
                    Assert.NotEqual(waitingChecking.GetPixel(9, 8), waitingSending.GetPixel(9, 8));
                }
            }
        }

        [Fact]
        public void EncodeIcon_produces_a_valid_32bit_ico_with_alpha_and_over_255_colours()
        {
            using (Bitmap icon16 = new Bitmap(16, 16, PixelFormat.Format32bppArgb))
            {
                for (int y = 0; y < 16; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        if (x == 0 && y == 0)
                        {
                            icon16.SetPixel(x, y, Color.FromArgb(0, 0, 0, 0));
                        }
                        else
                        {
                            icon16.SetPixel(x, y, Color.FromArgb(255, x * 16, y * 16, (x + y) * 8));
                        }
                    }
                }

                byte[] bytes = TrayIconBuilder.EncodeIcon(icon16);
                //6-byte ICONDIR + 16-byte entry + 40-byte DIB header + 1024-byte XOR + 64-byte AND
                Assert.Equal(1150, bytes.Length);
                Assert.Equal(1, BitConverter.ToUInt16(bytes, 2));   //type = icon
                Assert.Equal(1, BitConverter.ToUInt16(bytes, 4));   //count = 1
                Assert.Equal(16, bytes[6]);                         //width
                Assert.Equal(16, bytes[7]);                         //height
                Assert.Equal(32, BitConverter.ToUInt16(bytes, 12)); //32 bpp

                //Top-left pixel (x=0, y=0) is the last row of the bottom-up AND mask, MSB set (0x80)
                Assert.Equal(0x80, bytes[bytes.Length - 4]);

                //Loads cleanly into System.Drawing.Icon
                using (Icon icon = TrayIconBuilder.ToIcon(icon16))
                {
                    Assert.Equal(16, icon.Width);
                    Assert.Equal(16, icon.Height);
                }
            }

            //More than 256 unique colours (FlimFlan.IconEncoder throws NotSupportedException above 255)
            using (Bitmap rich32 = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        rich32.SetPixel(x, y, Color.FromArgb(255, x * 8, y * 8, ((x + y) * 4) & 255));
                    }
                }

                using (Icon icon = TrayIconBuilder.ToIcon(rich32))
                {
                    Assert.Equal(32, icon.Width);
                    Assert.Equal(32, icon.Height);
                }
            }
        }

        private static Bitmap MakeSolidBitmap(int width, int height, Color color)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bitmap.SetPixel(x, y, color);
                }
            }
            return bitmap;
        }

        #endregion
    }
}
