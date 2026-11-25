using System.Collections.Generic;
using System.Drawing;
using AowEmailWrapper.Helpers;
using Xunit;

namespace AowEmailWrapper.Tests
{
    /// <summary>
    /// Tray clicks as KDE Plasma 6.6 reports them to X11 programs under Xwayland scaling, and where the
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
        public void TheMenuOpensAboveAndLeftOfTheClickAndStaysOnTheMonitor()
        {
            Rectangle monitor = new Rectangle(3264, 0, 3840, 2160);

            Assert.Equal(new Point(3000, 1800), PlasmaTrayClick.MenuLocation(new Point(3300, 2000), new Size(300, 200), new Rectangle(0, 0, 7104, 2160)));
            //At the left edge it opens to the right, at the top edge below
            Assert.Equal(new Point(3368, 34), PlasmaTrayClick.MenuLocation(new Point(3368, 34), new Size(300, 200), monitor));
            //Never past the monitor's far edges
            Assert.Equal(new Point(6804, 1960), PlasmaTrayClick.MenuLocation(new Point(7200, 2300), new Size(300, 200), monitor));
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
