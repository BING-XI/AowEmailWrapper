using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;

namespace AowEmailWrapper.Helpers
{
    /// <summary>
    /// Finds where the tray icon was clicked when the Wrapper runs under Wine in KDE Plasma's Wayland session,
    /// where the cursor position that WinForms opens the tray menu at can be on another monitor.
    ///
    /// Wine shows the tray icon through the X11 tray protocol, and Plasma shows X11 tray icons through
    /// xembedsniproxy. On a click, Plasma's system tray works out the click's position in Xwayland's X11
    /// pixels; the proxy moves the icon there, puts the X11 pointer on it and clicks it, and WinForms opens the
    /// menu at that pointer. When X11 programs scale themselves, KWin gives X11 every point of the desktop
    /// multiplied by one factor, the Xwayland scale ([Xwayland] Scale in kwinrc). Plasma 6.6 to 6.8 instead
    /// multiplies only the click's offset from its monitor's top-left corner, by the monitor's own scale, and adds
    /// the corner's position unmultiplied (KDE bug 491582):
    ///
    ///     reported = corner + (click - corner) * monitorScale     (corner and click in logical pixels)
    ///
    /// Unless the panel's monitor is at the desktop's top-left corner with the Xwayland scale, the menu opens
    /// away from the icon, often on another monitor. This class solves the sum for the click, supposing the
    /// panel to be on each monitor in turn. A tray icon is on a panel, no further from an edge of its monitor
    /// than the deepest panel is thick (plasmashellrc), so when exactly one monitor puts the click that near an
    /// edge, the menu goes there. Everywhere else, Windows included, the menu opens where WinForms puts it.
    ///
    /// A Plasma that reported the click right would be taken for this one wherever the sum, worked backwards
    /// from the right point, also lands near an edge, and the menu would be moved away from the icon. When KDE
    /// fixes the bug, this has to be limited to the Plasma versions before the fix.
    /// </summary>
    public static class PlasmaTrayClick
    {
        /// <summary>
        /// The furthest a tray icon is taken to be from its monitor's edge, in logical pixels, when the panels are
        /// thinner or their thickness cannot be read.
        /// </summary>
        internal const double PanelDepth = 200;

        /// <summary>The gap a floating panel leaves between itself and the monitor's edge, generously, in logical pixels.</summary>
        internal const double FloatingGap = 16;

        /// <summary>The gap between the click and the tray menu's nearest corner, in screen pixels.</summary>
        internal const int MenuGap = 5;

        /// <summary>A monitor as KWin lays it out: its position and size in logical pixels, and its scale.</summary>
        internal readonly struct Monitor
        {
            public Monitor(RectangleF logical, double scale)
            {
                Logical = logical;
                Scale = scale;
            }

            public RectangleF Logical { get; }
            public double Scale { get; }
        }

        #region Win32 API routines

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandleW(string moduleName);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
        private static extern IntPtr GetProcAddress(IntPtr module, string procName);

        //Exported by Wine's kernel32 only: a Linux path as a Windows path, allocated on the process heap
        [DllImport("kernel32.dll", ExactSpelling = true, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr wine_get_dos_file_name([MarshalAs(UnmanagedType.LPUTF8Str)] string unixPath);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetProcessHeap();

        [DllImport("kernel32.dll")]
        private static extern bool HeapFree(IntPtr heap, uint flags, IntPtr memory);

        #endregion

        private static readonly Lazy<bool> s_inPlasmaUnderWine = new Lazy<bool>(() =>
        {
            IntPtr ntdll = GetModuleHandleW("ntdll.dll");
            bool wine = ntdll != IntPtr.Zero && GetProcAddress(ntdll, "wine_get_version") != IntPtr.Zero;
            string desktops = LinuxVariable("XDG_CURRENT_DESKTOP") ?? string.Empty;
            return wine &&
                string.Equals(LinuxVariable("XDG_SESSION_TYPE"), "wayland", StringComparison.OrdinalIgnoreCase) &&
                desktops.Split(':').Any(d => d.Equals("KDE", StringComparison.OrdinalIgnoreCase));
        });

        /// <summary>True when the Wrapper runs under Wine in KDE Plasma's Wayland session.</summary>
        public static bool InPlasmaUnderWine => s_inPlasmaUnderWine.Value;

        /// <summary>
        /// A variable of the Linux session. Wine passes the session's environment on to Windows programs,
        /// HOME and the XDG_ variables with WINE_HOST_ in front of their names.
        /// </summary>
        private static string LinuxVariable(string name)
        {
            return Environment.GetEnvironmentVariable("WINE_HOST_" + name) ?? Environment.GetEnvironmentVariable(name);
        }

        /// <summary>
        /// Where the tray menu should open for a click that left the cursor at <paramref name="cursor"/>, in screen
        /// coordinates. False when that is the cursor itself, which it is everywhere but under Wine in KDE Plasma's
        /// Wayland session.
        /// </summary>
        public static bool TryFindClick(Point cursor, out Point click)
        {
            click = cursor;
            if (!s_inPlasmaUnderWine.Value)
            {
                return false;
            }

            //The tray menu must open whatever happens here
            try
            {
                string configFolder = KdeConfigFolder();
                if (configFolder == null)
                {
                    return false;
                }

                //Read at every click: the player can change the scaling while the Wrapper runs
                double xwaylandScale = ParseNumber(ReadKdeValue(ReadLinuxFile(configFolder + "/kwinrc"), "Xwayland", "Scale")) ?? 1;
                string clientsScale = ReadKdeValue(ReadLinuxFile(configFolder + "/kdeglobals"), "KScreen", "XwaylandClientsScale");
                //With X11 programs scaled by KWin instead, Plasma reports the click unchanged and it is right
                if (string.Equals(clientsScale, "false", StringComparison.OrdinalIgnoreCase) || xwaylandScale <= 0)
                {
                    return false;
                }

                Rectangle desktop = SystemInformation.VirtualScreen;
                List<Monitor> monitors = MonitorsAsKWinHasThem(Screen.AllScreens.Select(s => s.Bounds), desktop.Location, xwaylandScale,
                    ReadLinuxFile(configFolder + "/kwinoutputconfig.json"));
                double panelDepth = Math.Max(PanelDepth, (DeepestPanel(ReadLinuxFile(configFolder + "/plasmashellrc")) ?? 0) + FloatingGap);
                //Xwayland's X11 pixels start at the desktop's top-left corner, as Wine's virtual screen does
                PointF reported = new PointF(cursor.X - desktop.X, cursor.Y - desktop.Y);
                PointF? meant = FindClick(reported, monitors, xwaylandScale, panelDepth);
                if (meant == null)
                {
                    Trace.TraceInformation("Tray click under Wine in KDE Plasma: the cursor is at {0}; no single monitor puts the icon within {1} px of an edge, so the menu opens there",
                        cursor, panelDepth);
                    return false;
                }

                click = new Point((int)Math.Round(meant.Value.X) + desktop.X, (int)Math.Round(meant.Value.Y) + desktop.Y);
                Trace.TraceInformation("Tray click under Wine in KDE Plasma: the cursor is at {0}, the icon was clicked at {1}", cursor, click);
                return true;
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not work out where the tray icon was clicked: {0}", ex.Message);
                click = cursor;
                return false;
            }
        }

        /// <summary>
        /// The point, in Xwayland's X11 pixels, that Plasma meant when it reported a tray click at
        /// <paramref name="reported"/>, for a tray icon no more than <paramref name="panelDepth"/> logical pixels
        /// from its monitor's edge; null when that cannot be told or is the reported point itself.
        /// </summary>
        internal static PointF? FindClick(PointF reported, IReadOnlyList<Monitor> monitors, double xwaylandScale, double panelDepth = PanelDepth)
        {
            List<PointF> candidates = Candidates(reported, monitors, panelDepth);
            if (candidates.Count != 1)
            {
                return null;
            }

            PointF meant = new PointF((float)(candidates[0].X * xwaylandScale), (float)(candidates[0].Y * xwaylandScale));
            if (Math.Abs(meant.X - reported.X) < 1 && Math.Abs(meant.Y - reported.Y) < 1)
            {
                return null;
            }
            return meant;
        }

        /// <summary>
        /// The clicks, in logical pixels, that Plasma could have reported at <paramref name="reported"/> with the panel on
        /// each of the monitors: those within <paramref name="panelDepth"/> of an edge of that monitor.
        /// </summary>
        private static List<PointF> Candidates(PointF reported, IEnumerable<Monitor> monitors, double panelDepth)
        {
            List<PointF> candidates = new List<PointF>();
            foreach (Monitor monitor in monitors)
            {
                if (monitor.Scale <= 0)
                {
                    continue;
                }

                PointF corner = monitor.Logical.Location;
                PointF click = new PointF(
                    (float)(corner.X + (reported.X - corner.X) / monitor.Scale),
                    (float)(corner.Y + (reported.Y - corner.Y) / monitor.Scale));
                if (monitor.Logical.Contains(click) && DistanceToEdge(monitor.Logical, click) <= panelDepth &&
                    !candidates.Any(c => Math.Abs(c.X - click.X) < 1 && Math.Abs(c.Y - click.Y) < 1))
                {
                    candidates.Add(click);
                }
            }
            return candidates;
        }

        /// <summary>
        /// Where a tray menu of <paramref name="size"/> goes for a click at <paramref name="click"/>: above and to the
        /// left of the click, below or to the right where that leaves the monitor, and within the monitor. Its
        /// nearest corner stays <see cref="MenuGap"/> pixels from the click each way, so the menu leaves the
        /// clicked part of the icon uncovered.
        /// </summary>
        internal static Point MenuLocation(Point click, Size size, Rectangle monitor)
        {
            int x = click.X - MenuGap - size.Width < monitor.Left ? click.X + MenuGap : click.X - MenuGap - size.Width;
            int y = click.Y - MenuGap - size.Height < monitor.Top ? click.Y + MenuGap : click.Y - MenuGap - size.Height;
            x = Math.Max(monitor.Left, Math.Min(x, monitor.Right - size.Width));
            y = Math.Max(monitor.Top, Math.Min(y, monitor.Bottom - size.Height));
            return new Point(x, y);
        }

        /// <summary>
        /// Where a tooltip at <paramref name="tooltip"/>, which Wine placed beside the cursor at
        /// <paramref name="cursor"/>, goes for a tray icon clicked at <paramref name="click"/>: as far from the click
        /// as it was from the cursor, above the click where that would leave the bottom of the monitor, and within the
        /// monitor.
        /// </summary>
        internal static Point TooltipLocation(Rectangle tooltip, Point cursor, Point click, Rectangle monitor)
        {
            int x = tooltip.X + click.X - cursor.X;
            int y = tooltip.Y + click.Y - cursor.Y;
            if (y + tooltip.Height > monitor.Bottom)
            {
                y = click.Y - MenuGap - tooltip.Height;
            }
            x = Math.Max(monitor.Left, Math.Min(x, monitor.Right - tooltip.Width));
            y = Math.Max(monitor.Top, Math.Min(y, monitor.Bottom - tooltip.Height));
            return new Point(x, y);
        }

        /// <summary>
        /// The monitors in KWin's logical pixels: Xwayland's X11 pixels, which Wine reports offset by
        /// <paramref name="desktopOrigin"/>, divided by the Xwayland scale. Each monitor's own scale comes from
        /// KWin's output configuration where a monitor there has the same position and size; otherwise it is
        /// taken to be the Xwayland scale.
        /// </summary>
        internal static List<Monitor> MonitorsAsKWinHasThem(IEnumerable<Rectangle> screens, Point desktopOrigin, double xwaylandScale, string outputConfigJson)
        {
            List<(RectangleF Logical, double Scale)> outputs = KWinOutputs(outputConfigJson);
            List<Monitor> monitors = new List<Monitor>();
            foreach (Rectangle screen in screens)
            {
                RectangleF logical = new RectangleF(
                    (float)((screen.X - desktopOrigin.X) / xwaylandScale),
                    (float)((screen.Y - desktopOrigin.Y) / xwaylandScale),
                    (float)(screen.Width / xwaylandScale),
                    (float)(screen.Height / xwaylandScale));
                List<double> scales = outputs.Where(o => Near(o.Logical, logical)).Select(o => o.Scale).Distinct().ToList();
                monitors.Add(new Monitor(logical, scales.Count == 1 ? scales[0] : xwaylandScale));
            }
            return monitors;
        }

        /// <summary>
        /// Every enabled output of every monitor setup in KWin's kwinoutputconfig.json, with its position and
        /// size in logical pixels and its scale; empty when there is no such file or it cannot be read.
        /// </summary>
        internal static List<(RectangleF Logical, double Scale)> KWinOutputs(string json)
        {
            List<(RectangleF, double)> found = new List<(RectangleF, double)>();
            if (string.IsNullOrEmpty(json))
            {
                return found;
            }

            try
            {
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement[] sections = document.RootElement.ValueKind == JsonValueKind.Array ? document.RootElement.EnumerateArray().ToArray() : new JsonElement[0];
                    JsonElement? outputs = Section(sections, "outputs");
                    JsonElement? setups = Section(sections, "setups");
                    if (outputs == null || setups == null)
                    {
                        return found;
                    }

                    JsonElement[] outputList = outputs.Value.EnumerateArray().ToArray();
                    foreach (JsonElement setup in setups.Value.EnumerateArray())
                    {
                        if (!setup.TryGetProperty("outputs", out JsonElement placed) || placed.ValueKind != JsonValueKind.Array)
                        {
                            continue;
                        }

                        foreach (JsonElement output in placed.EnumerateArray())
                        {
                            if ((output.TryGetProperty("enabled", out JsonElement enabled) && enabled.ValueKind == JsonValueKind.False) ||
                                !output.TryGetProperty("outputIndex", out JsonElement index) || !index.TryGetInt32(out int i) ||
                                i < 0 || i >= outputList.Length ||
                                !output.TryGetProperty("position", out JsonElement position))
                            {
                                continue;
                            }

                            JsonElement description = outputList[i];
                            if (!description.TryGetProperty("scale", out JsonElement scaleValue) || !scaleValue.TryGetDouble(out double scale) || scale <= 0 ||
                                !description.TryGetProperty("mode", out JsonElement mode) || !(ModeSize(mode) is (double modeWidth, double modeHeight)))
                            {
                                continue;
                            }

                            double width = modeWidth / scale;
                            double height = modeHeight / scale;
                            //A monitor turned on its side swaps its mode's width and height
                            if (description.TryGetProperty("transform", out JsonElement transform) && transform.ValueKind == JsonValueKind.String &&
                                (transform.GetString().Contains("90") || transform.GetString().Contains("270")))
                            {
                                (width, height) = (height, width);
                            }

                            found.Add((new RectangleF(
                                (float)position.GetProperty("x").GetDouble(),
                                (float)position.GetProperty("y").GetDouble(),
                                (float)width,
                                (float)height), scale));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidOperationException || ex is KeyNotFoundException || ex is FormatException)
            {
                Trace.TraceWarning("Could not read KWin's output configuration: {0}", ex.Message);
                found.Clear();
            }
            return found;
        }

        /// <summary>
        /// A value from a KDE configuration file (kwinrc, kdeglobals): the last one given for
        /// <paramref name="key"/> in the group <paramref name="group"/>, or null.
        /// </summary>
        internal static string ReadKdeValue(string text, string group, string key)
        {
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            string value = null;
            bool inGroup = false;
            foreach (string rawLine in text.Split('\n'))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line[0] == '#')
                {
                    continue;
                }

                if (line[0] == '[')
                {
                    inGroup = line == "[" + group + "]";
                    continue;
                }

                int equals = line.IndexOf('=');
                if (inGroup && equals > 0)
                {
                    //A key can carry options, as Scale[$i]=...
                    string name = line.Substring(0, equals).Trim();
                    int options = name.IndexOf('[');
                    if (options > 0)
                    {
                        name = name.Substring(0, options);
                    }
                    if (name == key)
                    {
                        value = line.Substring(equals + 1).Trim();
                    }
                }
            }
            return value;
        }

        /// <summary>
        /// A monitor mode's size in pixels as KWin stores it in kwinoutputconfig.json, or null. Plasma 6.6 keeps width
        /// and height in the mode itself; Plasma 6.8 keeps them under "basic", or keeps the timings under "cvt",
        /// where hdisplay and vdisplay are the size.
        /// </summary>
        private static (double Width, double Height)? ModeSize(JsonElement mode)
        {
            if (mode.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            JsonElement holder = mode;
            string widthName = "width", heightName = "height";
            if (mode.TryGetProperty("cvt", out JsonElement cvt) && cvt.ValueKind == JsonValueKind.Object)
            {
                holder = cvt;
                widthName = "hdisplay";
                heightName = "vdisplay";
            }
            else if (mode.TryGetProperty("basic", out JsonElement basic) && basic.ValueKind == JsonValueKind.Object)
            {
                holder = basic;
            }

            if (holder.TryGetProperty(widthName, out JsonElement width) && width.TryGetDouble(out double w) && w > 0 &&
                holder.TryGetProperty(heightName, out JsonElement height) && height.TryGetDouble(out double h) && h > 0)
            {
                return (w, h);
            }
            return null;
        }

        /// <summary>
        /// The thickness of the thickest Plasma panel in plasmashellrc, in logical pixels, or null. Plasma keeps it
        /// as "thickness" in a group under [PlasmaViews][Panel n], [Defaults] since Plasma 6.
        /// </summary>
        internal static double? DeepestPanel(string plasmashellrc)
        {
            if (string.IsNullOrEmpty(plasmashellrc))
            {
                return null;
            }

            double? deepest = null;
            bool inPanel = false;
            foreach (string rawLine in plasmashellrc.Split('\n'))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line[0] == '#')
                {
                    continue;
                }

                if (line[0] == '[')
                {
                    inPanel = line.StartsWith("[PlasmaViews][Panel ", StringComparison.Ordinal);
                    continue;
                }

                int equals = line.IndexOf('=');
                if (inPanel && equals > 0 && line.Substring(0, equals).Trim() == "thickness")
                {
                    double? thickness = ParseNumber(line.Substring(equals + 1).Trim());
                    if (thickness > 0 && (deepest == null || thickness > deepest))
                    {
                        deepest = thickness;
                    }
                }
            }
            return deepest;
        }

        private static JsonElement? Section(IEnumerable<JsonElement> sections, string name)
        {
            foreach (JsonElement section in sections)
            {
                if (section.ValueKind == JsonValueKind.Object &&
                    section.TryGetProperty("name", out JsonElement sectionName) && sectionName.ValueKind == JsonValueKind.String && sectionName.GetString() == name &&
                    section.TryGetProperty("data", out JsonElement data) && data.ValueKind == JsonValueKind.Array)
                {
                    return data;
                }
            }
            return null;
        }

        private static double? ParseNumber(string text)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double number) ? number : (double?)null;
        }

        private static bool Near(RectangleF a, RectangleF b)
        {
            const float tolerance = 2;
            return Math.Abs(a.X - b.X) <= tolerance && Math.Abs(a.Y - b.Y) <= tolerance &&
                Math.Abs(a.Width - b.Width) <= tolerance && Math.Abs(a.Height - b.Height) <= tolerance;
        }

        private static double DistanceToEdge(RectangleF monitor, PointF point)
        {
            return Math.Min(Math.Min(point.X - monitor.Left, monitor.Right - point.X), Math.Min(point.Y - monitor.Top, monitor.Bottom - point.Y));
        }

        /// <summary>The Linux folder KDE keeps its settings in, or null.</summary>
        private static string KdeConfigFolder()
        {
            string configHome = LinuxVariable("XDG_CONFIG_HOME");
            if (!string.IsNullOrEmpty(configHome) && configHome.StartsWith("/", StringComparison.Ordinal))
            {
                return configHome.TrimEnd('/');
            }

            string home = LinuxVariable("HOME");
            return !string.IsNullOrEmpty(home) && home.StartsWith("/", StringComparison.Ordinal) ? home.TrimEnd('/') + "/.config" : null;
        }

        /// <summary>A Linux file's text, read through Wine, or null when it is not there.</summary>
        private static string ReadLinuxFile(string unixPath)
        {
            IntPtr dosName = wine_get_dos_file_name(unixPath);
            if (dosName == IntPtr.Zero)
            {
                return null;
            }

            try
            {
                string path = Marshal.PtrToStringUni(dosName);
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }
            finally
            {
                HeapFree(GetProcessHeap(), 0, dosName);
            }
        }
    }
}
