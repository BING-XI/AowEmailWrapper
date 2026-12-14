using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AowEmailWrapper.Helpers;

namespace AowEmailWrapper.Controls
{
    /// <summary>
    /// The tray menu, which can be told in its Opening event where to open. A ContextMenuStrip cannot: a location
    /// set while it opens is put back to where NotifyIcon placed it as the menu is shown.
    ///
    /// Under Wine in KDE Plasma's Wayland session it also closes when the player clicks anywhere else. There a
    /// click on a Wayland window or the desktop reaches no Wine program, so nothing would close the menu. While the
    /// menu is open, an invisible window of the Wrapper holds the focus instead (<see cref="FocusHolder"/>).
    /// </summary>
    public class TrayMenuStrip : ContextMenuStrip
    {
        private Point? _openAt;
        private FocusHolder _focusHolder;

        /// <summary>
        /// The menu's items have no tooltips, so item tooltips are turned off. Left on, they give the menu a tooltip
        /// window of its own, owned by the menu, once the pointer has rested on an item. Under Wine a window that
        /// owns another is handed to the window manager for good, and KWin then lists the menu in its window
        /// switcher.
        /// </summary>
        public TrayMenuStrip()
        {
            ShowItemToolTips = false;
        }

        protected override void OnItemAdded(ToolStripItemEventArgs e)
        {
            base.OnItemAdded(e);
            if (e.Item is ToolStripDropDownItem item && item.HasDropDown)
            {
                item.DropDown.ShowItemToolTips = false;
            }
        }

        /// <summary>
        /// Called from the Opening event: open at <paramref name="location"/>, in screen coordinates, instead of where
        /// NotifyIcon placed the menu; null leaves the menu there.
        /// </summary>
        public void OpenAt(Point? location)
        {
            _openAt = location;
            if (location.HasValue)
            {
                Location = location.Value;
            }
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (_openAt.HasValue && (specified & BoundsSpecified.Location) != 0)
            {
                x = _openAt.Value.X;
                y = _openAt.Value.Y;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        protected override void OnOpening(CancelEventArgs e)
        {
            base.OnOpening(e);

            //Before the menu shows: WinForms keeps a menu open only while the window active when it opened stays so
            if (!e.Cancel && PlasmaTrayClick.InPlasmaUnderWine)
            {
                _focusHolder?.Release();
                _focusHolder = new FocusHolder(this, _openAt ?? Cursor.Position);
            }
        }

        protected override void OnClosed(ToolStripDropDownClosedEventArgs e)
        {
            _openAt = null;
            _focusHolder?.Release();
            _focusHolder = null;
            base.OnClosed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _focusHolder?.Release();
                _focusHolder = null;
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// An invisible window, one pixel in size, active while the tray menu is open under Wine in KDE Plasma's
        /// Wayland session. Wine has KWin manage and activate it, so a click anywhere else, on the window that was
        /// active before the menu opened too, takes the focus from it. Wine then sends it WM_CANCELMODE.
        ///
        /// It then makes itself inactive, with no other window activated: activated by Wine, a window could be a
        /// game's, and KWin would bring it to the front. WinForms sees the active window change, closes the menu and
        /// leaves its menu mode. Closing the menu directly would leave WinForms in menu mode with this window,
        /// destroyed by then, as the one to stay active, and it would close the next menu as soon as it opened.
        /// </summary>
        private sealed class FocusHolder : NativeWindow
        {
            #region Win32 API routines

            [DllImport("user32.dll")]
            private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint colorKey, byte alpha, uint flags);

            [DllImport("user32.dll")]
            private static extern bool ShowWindow(IntPtr hwnd, int command);

            [DllImport("user32.dll")]
            private static extern bool SetForegroundWindow(IntPtr hwnd);

            [DllImport("user32.dll")]
            private static extern IntPtr GetActiveWindow();

            [DllImport("user32.dll")]
            private static extern IntPtr SetActiveWindow(IntPtr hwnd);

            private const int WS_POPUP = unchecked((int)0x80000000);
            private const int WS_EX_TOOLWINDOW = 0x00000080;
            private const int WS_EX_LAYERED = 0x00080000;
            private const uint LWA_ALPHA = 0x2;
            private const int SW_SHOW = 5;
            private const int WM_CANCELMODE = 0x001F;

            #endregion

            private readonly ToolStripDropDown _menu;

            public FocusHolder(ToolStripDropDown menu, Point location)
            {
                _menu = menu;

                //A tool window stays out of the taskbar and the window switcher
                CreateHandle(new CreateParams
                {
                    Caption = string.Empty,
                    X = location.X,
                    Y = location.Y,
                    Width = 1,
                    Height = 1,
                    Style = WS_POPUP,
                    ExStyle = WS_EX_TOOLWINDOW | WS_EX_LAYERED,
                });
                SetLayeredWindowAttributes(Handle, 0, 0, LWA_ALPHA);
                //Shown active: Wine hands an active window to KWin to manage and asks KWin to activate it
                ShowWindow(Handle, SW_SHOW);
                SetForegroundWindow(Handle);
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_CANCELMODE && _menu.Visible && !_menu.IsDisposed)
                {
                    //Not from inside this window's own message: the menu's closing destroys the window
                    _menu.BeginInvoke(new Action(Deactivate));
                }
                base.WndProc(ref m);
            }

            /// <summary>Makes the window inactive and destroys it.</summary>
            public void Release()
            {
                if (Handle == IntPtr.Zero)
                {
                    return;
                }
                Deactivate();
                DestroyHandle();
            }

            private void Deactivate()
            {
                if (Handle != IntPtr.Zero && GetActiveWindow() == Handle)
                {
                    SetActiveWindow(IntPtr.Zero);
                }
            }
        }
    }
}
