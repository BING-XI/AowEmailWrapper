using System.Drawing;
using System.Windows.Forms;

namespace AowEmailWrapper.Controls
{
    /// <summary>
    /// The tray menu, which can be told in its Opening event where to open. A ContextMenuStrip cannot: a location
    /// set while it opens is put back to where NotifyIcon placed it as the menu is shown.
    /// </summary>
    public class TrayMenuStrip : ContextMenuStrip
    {
        private Point? _openAt;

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

        protected override void OnClosed(ToolStripDropDownClosedEventArgs e)
        {
            _openAt = null;
            base.OnClosed(e);
        }
    }
}
