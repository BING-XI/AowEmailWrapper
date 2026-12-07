using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AowEmailWrapper.ConfigFramework;
using AowEmailWrapper.Helpers;
using AowEmailWrapper.Localization;

namespace AowEmailWrapper.Controls
{
    /// <summary>
    /// A game's emails as the mailbox holds them, received and sent, newest first, under the order the players take
    /// their turns in: who sent which turn to whom and when, for settling whose turn it is. A received email can be
    /// loaded again as the waiting turn, which is how the players go back to an earlier turn.
    /// </summary>
    public class TurnHistoryDialog : Form
    {
        private const string TitleKey = "menuItemTurnHistory";
        private const string LoadingKey = "msgTurnHistoryLoading";
        private const string OrderKey = "msgTurnHistoryOrder";
        private const string CameKey = "msgTurnHistoryCame";
        private const string WentKey = "msgTurnHistoryWent";
        private const string LoadKey = "buttonLoadTurn";
        private const string CloseKey = "cmdClose";
        private const string DateColumnKey = "messageStoreListlistView2";
        private const string TurnColumnKey = "activityListViewlistView2";
        private const int Pad = 12;

        private readonly Label _order;
        private readonly Label _status;
        private readonly ListView _list;
        private readonly Button _load;
        private readonly Button _close;

        /// <summary>Raised with the received email the player wants loaded as the waiting turn.</summary>
        public event Action<MailboxTurn> LoadRequested;

        public TurnHistoryDialog(string fileName, IEnumerable<string> playersInOrder)
        {
            Text = Translator.Translate(TitleKey).Replace("&", string.Empty) + " - " + fileName;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(620, 400);
            MinimumSize = new Size(460, 280);

            string order = OrderText(playersInOrder);
            _order = new Label
            {
                Text = order,
                AutoSize = false,
                Location = new Point(Pad, Pad),
                Size = new Size(ClientSize.Width - 2 * Pad, order.Length > 0 ? 34 : 0),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _close = new Button
            {
                Text = Translator.Translate(CloseKey),
                Size = new Size(96, 26),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                DialogResult = DialogResult.Cancel
            };
            _close.Location = new Point(ClientSize.Width - Pad - _close.Width, ClientSize.Height - Pad - _close.Height);

            _load = new Button
            {
                Text = Translator.Translate(LoadKey),
                Size = new Size(150, 26),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Enabled = false
            };
            _load.Location = new Point(_close.Left - 8 - _load.Width, _close.Top);
            _load.Click += (sender, e) =>
            {
                MailboxTurn turn = Selected;
                if (turn != null && !turn.Outgoing && LoadRequested != null)
                {
                    LoadRequested(turn);
                }
            };

            _status = new Label
            {
                Text = Translator.Translate(LoadingKey),
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(Pad, _close.Top),
                Size = new Size(_load.Left - 2 * Pad, _close.Height),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            int listTop = _order.Bottom + (order.Length > 0 ? 6 : 0);
            _list = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = false,
                HideSelection = false,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                Location = new Point(Pad, listTop),
                Size = new Size(ClientSize.Width - 2 * Pad, _close.Top - Pad - listTop),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            _list.Columns.Add(Translator.Translate(DateColumnKey), 140);
            _list.Columns.Add(Translator.Translate(TurnColumnKey), 50);
            _list.Columns.Add(string.Empty, 400);
            _list.SelectedIndexChanged += (sender, e) => UpdateLoad();
            _list.Resize += (sender, e) => FitLastColumn();

            Controls.AddRange(new Control[] { _order, _list, _status, _load, _close });
            CancelButton = _close;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Theme.Apply(this);
            FitLastColumn();
        }

        /// <summary>The players in the order they take their turns, by the names the player knows them under.</summary>
        internal static string OrderText(IEnumerable<string> playersInOrder)
        {
            List<string> names = (playersInOrder ?? Enumerable.Empty<string>())
                .Where(address => !string.IsNullOrWhiteSpace(address))
                .Select(address => AliasHelper.Display(address.Trim()))
                .ToList();
            return names.Count == 0 ? string.Empty : Translator.Translate(OrderKey, string.Join(" → ", names));
        }

        /// <summary>What a row says of its email: whom it came from, or whom the player sent it to.</summary>
        internal static string Describe(MailboxTurn turn)
        {
            if (turn.Outgoing)
            {
                IEnumerable<string> to = (turn.Recipients ?? string.Empty).Split(ActivityList.AddressSeparator)
                    .Where(address => address.Trim().Length > 0)
                    .Select(address => AliasHelper.Display(address.Trim()));
                return Translator.Translate(WentKey, string.Join(", ", to));
            }
            return Translator.Translate(CameKey, AliasHelper.Display(turn.From ?? string.Empty));
        }

        /// <summary>Fills the list; an empty history shows <paramref name="emptyText"/> below it.</summary>
        public void ShowHistory(IList<MailboxTurn> history, string emptyText)
        {
            _list.BeginUpdate();
            _list.Items.Clear();
            foreach (MailboxTurn turn in history ?? new List<MailboxTurn>())
            {
                ListViewItem item = new ListViewItem(turn.Date.LocalDateTime.ToString("g"));
                item.SubItems.Add(turn.TurnNumber ?? string.Empty);
                item.SubItems.Add(Describe(turn));
                item.Tag = turn;
                _list.Items.Add(item);
            }
            _list.EndUpdate();
            _status.Text = _list.Items.Count == 0 ? emptyText : string.Empty;
            UpdateLoad();
        }

        /// <summary>Shows a line below the list: that the mailbox could not be read, say.</summary>
        public void ShowStatus(string text)
        {
            _status.Text = text ?? string.Empty;
        }

        /// <summary>While a turn is being loaded nothing else can be asked for.</summary>
        public void SetBusy(bool busy)
        {
            _list.Enabled = !busy;
            UseWaitCursor = busy;
            UpdateLoad();
        }

        private MailboxTurn Selected
        {
            get { return _list.SelectedItems.Count == 1 ? _list.SelectedItems[0].Tag as MailboxTurn : null; }
        }

        private void UpdateLoad()
        {
            MailboxTurn turn = Selected;
            _load.Enabled = _list.Enabled && turn != null && !turn.Outgoing;
        }

        private void FitLastColumn()
        {
            if (_list.Columns.Count == 3)
            {
                int rest = _list.ClientSize.Width - _list.Columns[0].Width - _list.Columns[1].Width - SystemInformation.VerticalScrollBarWidth;
                _list.Columns[2].Width = Math.Max(120, rest);
            }
        }
    }
}
