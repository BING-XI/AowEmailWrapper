using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AowEmailWrapper.Helpers
{
    /// <summary>
    /// Moves the tooltip of Wine's tray icons to the clicked icon under Wine in KDE Plasma's Wayland session.
    ///
    /// Wine's explorer.exe draws the tray icon's tooltip half a second after a click on the icon, below the cursor.
    /// Plasma leaves the cursor where it wrongly reported the click (see <see cref="PlasmaTrayClick"/>), so the
    /// tooltip appears away from the icon, often on another monitor. Wine tells the Wrapper whenever a window of any
    /// Wine program appears; when it is a tray icon's tooltip, the Wrapper moves it as far from the clicked point as
    /// it was from the cursor.
    /// </summary>
    public static class WineTrayTooltip
    {
        #region Win32 API routines

        private delegate void WinEventProc(IntPtr hook, uint winEvent, IntPtr hwnd, int idObject, int idChild, uint thread, uint time);

        [DllImport("user32.dll")]
        private static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr module, WinEventProc callback, uint process, uint thread, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassNameW(IntPtr hwnd, StringBuilder className, int maxCount);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hwnd, uint command);

        [DllImport("user32.dll")]
        private static extern int GetWindowLongW(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        private const uint EVENT_OBJECT_SHOW = 0x8002;
        private const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        private const uint WINEVENT_SKIPOWNPROCESS = 0x0002;
        private const int OBJID_WINDOW = 0;
        private const uint GW_OWNER = 4;
        private const int GWL_STYLE = -16;
        private const int TTS_BALLOON = 0x40;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;

        #endregion

        //Wine's class names for a tooltip and for the window of a tray icon in explorer.exe
        private const string TooltipClass = "tooltips_class32";
        private const string TrayIconClass = "__wine_tray_icon";

        //Kept here: Wine calls it for as long as the hook is set
        private static WinEventProc s_onShow;
        private static IntPtr s_hook;

        /// <summary>
        /// Starts moving tray icon tooltips, under Wine in KDE Plasma's Wayland session only. Call on the thread that
        /// runs the tray icon's messages: Wine reports each window through it.
        /// </summary>
        public static void Start()
        {
            if (s_hook != IntPtr.Zero || !PlasmaTrayClick.InPlasmaUnderWine)
            {
                return;
            }

            s_onShow = OnShow;
            s_hook = SetWinEventHook(EVENT_OBJECT_SHOW, EVENT_OBJECT_SHOW, IntPtr.Zero, s_onShow, 0, 0, WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS);
            if (s_hook == IntPtr.Zero)
            {
                Trace.TraceWarning("Could not watch for the tray icon's tooltip; it opens where Wine puts it");
            }
        }

        private static void OnShow(IntPtr hook, uint winEvent, IntPtr hwnd, int idObject, int idChild, uint thread, uint time)
        {
            if (idObject != OBJID_WINDOW || hwnd == IntPtr.Zero || ClassName(hwnd) != TooltipClass)
            {
                return;
            }

            //Notification balloons point at the icon itself, not at the cursor
            IntPtr owner = GetWindow(hwnd, GW_OWNER);
            if (owner == IntPtr.Zero || ClassName(owner) != TrayIconClass || (GetWindowLongW(hwnd, GWL_STYLE) & TTS_BALLOON) != 0)
            {
                return;
            }

            try
            {
                Point cursor = Cursor.Position;
                if (!PlasmaTrayClick.TryFindClick(cursor, out Point click) || !GetWindowRect(hwnd, out RECT rect))
                {
                    return;
                }

                Rectangle tooltip = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);
                Point location = PlasmaTrayClick.TooltipLocation(tooltip, cursor, click, Screen.FromPoint(click).Bounds);
                SetWindowPos(hwnd, IntPtr.Zero, location.X, location.Y, 0, 0, SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Could not move the tray icon's tooltip: {0}", ex.Message);
            }
        }

        private static string ClassName(IntPtr hwnd)
        {
            StringBuilder name = new StringBuilder(64);
            return GetClassNameW(hwnd, name, name.Capacity) > 0 ? name.ToString() : string.Empty;
        }
    }
}
