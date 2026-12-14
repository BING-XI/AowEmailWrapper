using System.Collections.Generic;
using System.Drawing;
using AowEmailWrapper.Helpers;
using Xunit;

namespace AowEmailWrapper.Tests
{
    /// <summary>
    /// Tray clicks as KDE Plasma 6.6 to 6.8 reports them to X11 programs under Xwayland scaling, and where the
    /// icon really was. Positions are in logical pixels for monitors and in Xwayland's X11 pixels for clicks.
    /// </summary>
    public class PlasmaTrayClickTests
    {
        private const double Xwayland = 1.7;

        //A 4K monitor at 170% with a 1080p monitor at 100% on each side and one below, the panel on the 4K one's left edge
        private static readonly List<PlasmaTrayClick.Monitor> FourMonitors = new List<PlasmaTrayClick.Monitor>
        {
            new PlasmaTrayClick.Monitor(new RectangleF(0, 191, 1920, 1080), 1),
            new PlasmaTrayClick.Monitor(new RectangleF(1920, 0, 2259, 1271), 1.7),
            new PlasmaTrayClick.Monitor(new RectangleF(4179, 191, 1920, 1080), 1),
            new PlasmaTrayClick.Monitor(new RectangleF(2338, 1271, 1423, 800), 1.35),
        };

        //The same desk later: the 4K monitor at 175%, 1080p monitors at 100% on each side and one below it,
        //and a vertical panel 276 logical pixels thick on the 4K monitor's right edge
        private const double XwaylandLater = 1.75;
        private static readonly List<PlasmaTrayClick.Monitor> ThickPanelDesk = new List<PlasmaTrayClick.Monitor>
        {
            new PlasmaTrayClick.Monitor(new RectangleF(1920, 0, 2194.29f, 1234.29f), 1.75),
            new PlasmaTrayClick.Monitor(new RectangleF(0, 155, 1920, 1080), 1),
            new PlasmaTrayClick.Monitor(new RectangleF(4114.29f, 155, 1920, 1080), 1),
            new PlasmaTrayClick.Monitor(new RectangleF(2057.14f, 1234.29f, 1920, 1080), 1),
        };

        //What Plasma 6.6 reports for a click at a logical point on a monitor
        private static PointF Reported(PlasmaTrayClick.Monitor monitor, PointF click)
        {
            PointF corner = monitor.Logical.Location;
            return new PointF((float)(corner.X + (click.X - corner.X) * monitor.Scale), (float)(corner.Y + (click.Y - corner.Y) * monitor.Scale));
        }

        [Fact]
        public void AClickOnAPanelAwayFromTheDesktopsCornerIsFoundOnItsMonitor()
        {
            PointF reported = Reported(FourMonitors[1], new PointF(1981, 639));
            //Plasma's point is on the monitor to the left, 1344 X11 pixels short
            Assert.Equal(2023.7f, reported.X, 1);

            PointF? meant = PlasmaTrayClick.FindClick(reported, FourMonitors, Xwayland);

            Assert.NotNull(meant);
            Assert.Equal(1981 * Xwayland, meant.Value.X, 1);
            Assert.Equal(639 * Xwayland, meant.Value.Y, 1);
        }

        [Fact]
        public void AClickOnAPanelOnAMonitorAt100PercentIsFound()
        {
            //The panel on the left monitor's left edge: Plasma reports the logical point as if it were X11 pixels
            PointF reported = Reported(FourMonitors[0], new PointF(60, 700));

            PointF? meant = PlasmaTrayClick.FindClick(reported, FourMonitors, Xwayland);

            Assert.NotNull(meant);
            Assert.Equal(60 * Xwayland, meant.Value.X, 1);
            Assert.Equal(700 * Xwayland, meant.Value.Y, 1);
        }

        [Fact]
        public void AClickReportedRightIsLeftAlone()
        {
            //Where a fixed Plasma would report the click on the 4K monitor's panel
            PointF reported = new PointF((float)(1981 * Xwayland), (float)(639 * Xwayland));

            Assert.Null(PlasmaTrayClick.FindClick(reported, FourMonitors, Xwayland));
        }

        [Fact]
        public void AMonitorAtTheDesktopsCornerWithTheXwaylandScaleNeedsNothing()
        {
            List<PlasmaTrayClick.Monitor> monitors = new List<PlasmaTrayClick.Monitor>
            {
                new PlasmaTrayClick.Monitor(new RectangleF(0, 0, 2259, 1271), 1.7),
                new PlasmaTrayClick.Monitor(new RectangleF(2259, 100, 1920, 1080), 1),
            };

            Assert.Null(PlasmaTrayClick.FindClick(Reported(monitors[0], new PointF(30, 1250)), monitors, Xwayland));
        }

        [Fact]
        public void AClickAwayFromEveryEdgeIsLeftAlone()
        {
            //A tray widget on the desktop, not in a panel, cannot be told apart from a misreported panel click
            PointF reported = Reported(FourMonitors[1], new PointF(3000, 600));

            Assert.Null(PlasmaTrayClick.FindClick(reported, FourMonitors, Xwayland));
        }

        [Fact]
        public void TwoMonitorsThatEachExplainTheClickLeaveItAlone()
        {
            //Two monitors on top of each other at the same place: either could hold the panel
            List<PlasmaTrayClick.Monitor> monitors = new List<PlasmaTrayClick.Monitor>
            {
                new PlasmaTrayClick.Monitor(new RectangleF(1920, 0, 1920, 1080), 1),
                new PlasmaTrayClick.Monitor(new RectangleF(1920, 0, 2259, 1271), 1.7),
            };

            Assert.Null(PlasmaTrayClick.FindClick(Reported(monitors[1], new PointF(1950, 500)), monitors, Xwayland));
        }

        [Fact]
        public void AClickOnAThickVerticalPanelIsFoundOnItsMonitor()
        {
            //236 logical pixels from the 4K monitor's right edge, inside the 276-pixel panel
            PointF reported = Reported(ThickPanelDesk[0], new PointF(3878, 863));
            //Plasma's point is 1440 X11 pixels short, where the cursor was seen
            Assert.Equal(5346.5f, reported.X, 1);

            PointF? meant = PlasmaTrayClick.FindClick(reported, ThickPanelDesk, XwaylandLater, 276 + PlasmaTrayClick.FloatingGap);

            Assert.NotNull(meant);
            Assert.Equal(3878 * XwaylandLater, meant.Value.X, 1);
            Assert.Equal(863 * XwaylandLater, meant.Value.Y, 1);
        }

        [Fact]
        public void AClickDeeperThanAnyPanelIsLeftAloneAndNotMovedToAnotherMonitor()
        {
            //With panels taken to be 200 pixels deep the click above fits no monitor. Supposing the panel on the monitor
            //below with the Xwayland scale used to explain it, 40 pixels from that monitor's edge, and moved the menu there.
            PointF reported = Reported(ThickPanelDesk[0], new PointF(3878, 863));

            Assert.Null(PlasmaTrayClick.FindClick(reported, ThickPanelDesk, XwaylandLater));
        }

        [Fact]
        public void MonitorScalesComeFromPlasma68sOutputConfiguration()
        {
            //Plasma 6.8 keeps a mode as CVT timings or under "basic"; a mode it cannot read leaves the other monitors alone
            const string json = @"[
 {""name"": ""outputs"", ""data"": [
   {""connectorName"": ""HDMI-A-3"", ""mode"": {""cvt"": {""clock"": 1333330, ""hdisplay"": 3840, ""vdisplay"": 2160, ""htotal"": 4000, ""vtotal"": 2314}, ""flags"": 0}, ""scale"": 1.75},
   {""connectorName"": ""DP-4"", ""mode"": {""basic"": {""width"": 1920, ""height"": 1080, ""refreshRate"": 60000}, ""flags"": 0}, ""scale"": 1},
   {""connectorName"": ""DP-3"", ""mode"": {""flags"": 0}, ""scale"": 1}]},
 {""name"": ""setups"", ""data"": [
   {""outputs"": [
     {""enabled"": true, ""outputIndex"": 0, ""position"": {""x"": 1920, ""y"": 0}, ""priority"": 1},
     {""enabled"": true, ""outputIndex"": 1, ""position"": {""x"": 0, ""y"": 155}, ""priority"": 3},
     {""enabled"": true, ""outputIndex"": 2, ""position"": {""x"": 4115, ""y"": 155}, ""priority"": 2}]}]}
]";
            List<(RectangleF Logical, double Scale)> outputs = PlasmaTrayClick.KWinOutputs(json);

            Assert.Equal(2, outputs.Count);
            Assert.Equal(1.75, outputs[0].Scale);
            Assert.Equal(2194.3f, outputs[0].Logical.Width, 1);
            Assert.Equal(1234.3f, outputs[0].Logical.Height, 1);
            Assert.Equal(1, outputs[1].Scale);
            Assert.Equal(1920, outputs[1].Logical.Width, 1);
        }

        [Fact]
        public void AClickLoggedOnAPlasma68DeskOpensTheMenuAtTheIcon()
        {
            const string json = @"[
 {""name"": ""outputs"", ""data"": [
   {""connectorName"": ""DP-3"", ""mode"": {""cvt"": {""clock"": 148500, ""hdisplay"": 1920, ""vdisplay"": 1080}, ""flags"": 1}, ""scale"": 1},
   {""connectorName"": ""DP-4"", ""mode"": {""cvt"": {""clock"": 174500, ""hdisplay"": 1920, ""vdisplay"": 1080}, ""flags"": 0}, ""scale"": 1},
   {""connectorName"": ""HDMI-A-3"", ""mode"": {""cvt"": {""clock"": 1333330, ""hdisplay"": 3840, ""vdisplay"": 2160}, ""flags"": 0}, ""scale"": 1.75},
   {""connectorName"": ""HDMI-A-1"", ""mode"": {""cvt"": {""clock"": 148500, ""hdisplay"": 1920, ""vdisplay"": 1080}, ""flags"": 0}, ""scale"": 1}]},
 {""name"": ""setups"", ""data"": [
   {""outputs"": [
     {""enabled"": true, ""outputIndex"": 3, ""position"": {""x"": 2057, ""y"": 1235}, ""priority"": 4},
     {""enabled"": true, ""outputIndex"": 1, ""position"": {""x"": 0, ""y"": 155}, ""priority"": 3},
     {""enabled"": true, ""outputIndex"": 0, ""position"": {""x"": 4115, ""y"": 155}, ""priority"": 2},
     {""enabled"": true, ""outputIndex"": 2, ""position"": {""x"": 1920, ""y"": 0}, ""priority"": 1}]}]}
]";
            //As Wine reports the monitors, with the 4K one's corner at 0,0, and the cursor after a click on the panel's tray icon
            Rectangle[] screens =
            {
                new Rectangle(0, 0, 3840, 2160), new Rectangle(-3360, 271, 3360, 1890),
                new Rectangle(3841, 271, 3360, 1890), new Rectangle(240, 2161, 3360, 1890),
            };
            Point desktopOrigin = new Point(-3360, 0);
            Point cursor = new Point(1987, 1510);

            List<PlasmaTrayClick.Monitor> monitors = PlasmaTrayClick.MonitorsAsKWinHasThem(screens, desktopOrigin, XwaylandLater, json);
            PointF? meant = PlasmaTrayClick.FindClick(new PointF(cursor.X - desktopOrigin.X, cursor.Y - desktopOrigin.Y), monitors, XwaylandLater,
                276 + PlasmaTrayClick.FloatingGap);

            Assert.Equal(new[] { 1.75, 1, 1, 1 }, monitors.ConvertAll(m => m.Scale));
            Assert.NotNull(meant);
            //1440 X11 pixels to the right, on the 4K monitor's panel, instead of on the monitor below
            Assert.Equal(cursor.X - desktopOrigin.X + 1440, meant.Value.X, 0);
            Assert.Equal(cursor.Y, meant.Value.Y, 0);
        }

        [Fact]
        public void TheThickestPanelIsReadFromPlasmashellrc()
        {
            string plasmashellrc = "[PlasmaViews][Panel 4]\nalignment=1\nfloating=0\n\n[PlasmaViews][Panel 4][Defaults]\nthickness=276\n\n" +
                "[PlasmaViews][Panel 9][Horizontal1920]\nthickness=44\n\n[Updates]\nthickness=900\n";

            Assert.Equal(276, PlasmaTrayClick.DeepestPanel(plasmashellrc));
            Assert.Null(PlasmaTrayClick.DeepestPanel("[Updates]\nperformed=x\n"));
            Assert.Null(PlasmaTrayClick.DeepestPanel(null));
        }

        [Fact]
        public void TheMenuOpensAboveAndLeftOfTheClickAndStaysOnTheMonitor()
        {
            Rectangle monitor = new Rectangle(3264, 0, 3840, 2160);

            //Its nearest corner 5 px from the click each way, clear of the clicked part of the icon
            Assert.Equal(new Point(2995, 1795), PlasmaTrayClick.MenuLocation(new Point(3300, 2000), new Size(300, 200), new Rectangle(0, 0, 7104, 2160)));
            //At the left edge it opens to the right, at the top edge below
            Assert.Equal(new Point(3373, 39), PlasmaTrayClick.MenuLocation(new Point(3368, 34), new Size(300, 200), monitor));
            //Never past the monitor's far edges
            Assert.Equal(new Point(6804, 1960), PlasmaTrayClick.MenuLocation(new Point(7200, 2300), new Size(300, 200), monitor));
        }

        [Fact]
        public void TheMenuOnAPlasma68DeskLeavesTheIconUncovered()
        {
            //The 378 x 186 menu, clicked at (3427, 1510) on the 4K monitor; 2.1.18 put its corner on the click
            Point location = PlasmaTrayClick.MenuLocation(new Point(3427, 1510), new Size(378, 186), new Rectangle(0, 0, 3840, 2160));

            Assert.Equal(new Point(3044, 1319), location);
            Assert.Equal(new Point(3422, 1505), location + new Size(378, 186));
        }

        [Fact]
        public void TheTooltipMovesFromTheCursorToTheClick()
        {
            Rectangle monitor = new Rectangle(0, 0, 3840, 2160);
            //Wine put it 20 px below the cursor, which Plasma left 1440 px left of the click
            Rectangle tooltip = new Rectangle(1987, 1530, 490, 50);

            //Past the right edge it is pulled back onto the monitor
            Assert.Equal(new Point(3350, 1530), PlasmaTrayClick.TooltipLocation(tooltip, new Point(1987, 1510), new Point(3427, 1510), monitor));
            Assert.Equal(new Point(2440, 1530), PlasmaTrayClick.TooltipLocation(tooltip, new Point(1987, 1510), new Point(2440, 1510), monitor));
            //Below the monitor's bottom it goes above the click
            Assert.Equal(new Point(2440, 2085), PlasmaTrayClick.TooltipLocation(new Rectangle(1987, 2130, 490, 50), new Point(1987, 2110), new Point(2440, 2140), monitor));
        }

        [Fact]
        public void KdeValuesAreReadFromTheirGroup()
        {
            string kwinrc = "[Plugins]\nScale=3\n\n# comment\n[Xwayland]\nScale[$i]=1.7\n\n[Xwayland][Other]\nScale=2\n";

            Assert.Equal("1.7", PlasmaTrayClick.ReadKdeValue(kwinrc, "Xwayland", "Scale"));
            Assert.Null(PlasmaTrayClick.ReadKdeValue(kwinrc, "KScreen", "XwaylandClientsScale"));
            Assert.Null(PlasmaTrayClick.ReadKdeValue(null, "Xwayland", "Scale"));
        }

        [Fact]
        public void MonitorScalesComeFromKWinsOutputConfiguration()
        {
            const string json = @"[
 {""name"": ""outputs"", ""data"": [
   {""connectorName"": ""DP-3"", ""mode"": {""width"": 1920, ""height"": 1080, ""refreshRate"": 74973}, ""scale"": 1},
   {""connectorName"": ""HDMI-A-1"", ""mode"": {""width"": 3840, ""height"": 2160, ""refreshRate"": 120000}, ""scale"": 1.7}]},
 {""name"": ""setups"", ""data"": [
   {""lidClosed"": false, ""outputs"": [
     {""enabled"": true, ""outputIndex"": 0, ""position"": {""x"": 0, ""y"": 191}, ""priority"": 2},
     {""enabled"": true, ""outputIndex"": 1, ""position"": {""x"": 1920, ""y"": 0}, ""priority"": 1}]}]}
]";
            //As Wine reports them: X11 pixels, with the primary monitor's corner at 0,0
            Rectangle[] screens = { new Rectangle(-3264, 325, 3264, 1836), new Rectangle(0, 0, 3840, 2160) };

            List<PlasmaTrayClick.Monitor> monitors = PlasmaTrayClick.MonitorsAsKWinHasThem(screens, new Point(-3264, 0), Xwayland, json);

            Assert.Equal(2, monitors.Count);
            Assert.Equal(1, monitors[0].Scale);
            Assert.Equal(191, monitors[0].Logical.Y, 0);
            Assert.Equal(1.7, monitors[1].Scale);
            Assert.Equal(1920, monitors[1].Logical.X, 0);
            //Without the file every monitor is taken to have the Xwayland scale
            Assert.All(PlasmaTrayClick.MonitorsAsKWinHasThem(screens, new Point(-3264, 0), Xwayland, null), m => Assert.Equal(Xwayland, m.Scale));
        }
    }
}
