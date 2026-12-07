using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AowEmailWrapper.ConfigFramework;
using AowEmailWrapper.Games;
using AowEmailWrapper.Classes;
using AowEmailWrapper.Helpers;
using AowEmailWrapper.Localization;

namespace AowEmailWrapper.Controls
{
    public delegate void ActivityListViewEventHandler(object sender, List<Activity> list);
    public delegate void ActivityMoveEventHandler(object sender, Activity activity, AowGame target);

    public partial class ActivityListView : UserControl
    {
        #region Private Members

        private ActivityList _activityLog;
        private ListViewColumnSorter _lvwColumnSorter;
        private ContextMenuStrip _contextMenu;
        private ToolStripMenuItem _resendMenuItem;
        private ToolStripMenuItem _moveToMenuItem;

        private const string Menu_Remove_Tag = "menuItemRemove";
        private const string Menu_MarkEnded_Tag = "menuItemMarkEnded";
        private const string Menu_MarkSent_Tag = "menuItemMarkSent";
        private const string Menu_Resend_Tag = "menuItemResend";
        private const string Menu_MoveTo_Tag = "menuItemMoveTo";
        private const string NewSenderKey = "activityNewSender";
        private const string NewSenderFallback = "new sender";
        private const string Menu_WhereIs_Tag = "menuItemWhereIs";
        private const string WhereIsFallback = "Who has the turn?";
        private const string ProbablyWithKey = "activityProbablyWith";
        private const string ProbablyWithFallback = "probably with {0}";
        private ToolStripMenuItem _whereIsMenuItem;
        private const string Menu_RestartTurn_Tag = "menuItemRestartTurn";
        private const string Menu_TurnHistory_Tag = "menuItemTurnHistory";
        private ToolStripMenuItem _restartMenuItem;
        private ToolStripMenuItem _historyMenuItem;
        private const string Menu_MarkPaused_Tag = "menuItemMarkPaused";
        private const string MarkPausedFallback = "Mark as &Paused";
        private const string ResumeKey = "menuItemResume";
        private const string ResumeFallback = "&Resume";
        private ToolStripMenuItem _pauseMenuItem;

        #endregion

        #region Public Properties

        new public ActivityListViewEventHandler OnDoubleClick;
        public ActivityListViewEventHandler OnMarkAsEnded;
        /// <summary>Games just paused that had been marked as ended, whose files may have been moved into the Ended folders.</summary>
        public ActivityListViewEventHandler OnMarkAsPaused;
        public ActivityListViewEventHandler OnResendClick;
        public ActivityListViewEventHandler OnDeleteClick;
        public EventHandler OnListChanged;
        public ActivityMoveEventHandler OnMoveTo;
        public ActivityListViewEventHandler OnWhereIs;
        /// <summary>Restart turn: the waiting turn is to be downloaded again from the email it came in.</summary>
        public ActivityListViewEventHandler OnRestartTurn;
        public ActivityListViewEventHandler OnTurnHistory;

        /// <summary>Used to name the copy a game lives in and to offer the other copies under Move to.</summary>
        public AowGameManager GameManager { get; set; }

        public ActivityList ActivityLog
        {
            get 
            { 
                return _activityLog; 
            }
            set 
            { 
                _activityLog = value;
                Populate();
            }
        }

        //The hidden column the list is sorted on, newest first
        private const int TicksColumn = 7;
        //Where the Who has it column went in; widths saved before it came are moved along
        private const int HolderColumn = 5;

        /// <summary>
        /// Widths saved by a version without the Who has it column ("7|..."), with the columns from its place on
        /// moved along one, so the widths the player dragged are not dropped as belonging to other columns.
        /// </summary>
        internal static string UpgradeSavedWidths(string saved)
        {
            const string Before = "7";
            string[] parts = (saved ?? string.Empty).Split('|');
            if (parts[0] != Before)
            {
                return saved;
            }
            parts[0] = (TicksColumn + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
            for (int i = 1; i < parts.Length; i++)
            {
                int equals = parts[i].IndexOf('=');
                int index;
                if (equals > 0 && int.TryParse(parts[i].Substring(0, equals), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out index) && index >= HolderColumn)
                {
                    parts[i] = (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture) + parts[i].Substring(equals);
                }
            }
            return string.Join("|", parts);
        }

        /// <summary>The column widths the player has dragged, kept in the preferences between runs.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ColumnWidths
        {
            get
            {
                return ListViewColumnResizer.SavedWidths(listView);
            }
            set
            {
                ListViewColumnResizer.RestoreWidths(listView, UpgradeSavedWidths(value));
                listView.BeginUpdate();
                ListViewColumnResizer.ResizeColumns(listView);
                listView.EndUpdate();
            }
        }

        public ImageList SmallImageList
        {
            get { return listView.SmallImageList; }
            set { listView.SmallImageList = value; }
        }

        #endregion

        #region Constructors

        public ActivityListView()
        {
            InitializeComponent();
            _lvwColumnSorter = new ListViewColumnSorter();
            _lvwColumnSorter.Order = SortOrder.Descending;
            listView.ListViewItemSorter = _lvwColumnSorter;
            listView.ClientSizeChanged += new EventHandler(ActivityListView_Resize);
            ListViewColumnResizer.AllowUserResizing(listView);
            CreateContextMenu();
        }

        #endregion

        #region Public Methods

        public override void Refresh()
        {            
            Populate();
            base.Refresh();
        }

        #endregion

        #region Private Methods

        private void Populate()
        {
            listView.BeginUpdate();

            listView.Items.Clear();

            if (_activityLog != null && _activityLog.Activities != null && _activityLog.Activities.Count > 0)
            {
                foreach (Activity activity in _activityLog.Activities)
                {
                    ListViewItem item = new ListViewItem();
                    int age = GetAgeInDays(activity.DateTicks);                    
                    SetItemColour(item, activity, age);
                    
                    item.Text = activity.FileName;
                    item.ToolTipText = ToolTipFor(activity);
                    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, activity.MapTitle));
                    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, activity.TurnNumber));
                    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, (age > 0) ? age.ToString() : string.Empty));
                    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, StatusLabel(activity)));
                    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, HolderLabel(activity)));
                    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, CopyLabel(activity)));
                    item.SubItems.Add(new ListViewItem.ListViewSubItem(item, activity.DateTicks));

                    item.Tag = activity;

                    switch (activity.GameType)
                    {
                        case AowGameType.Aow1:
                            //A mod with its own dragon (Ziggurat, AoWx) by key, the stock game by index
                            string imageKey = ImageKeyFor(activity);
                            if (imageKey != AowGameType.Aow1.ToString())
                            {
                                item.ImageKey = imageKey;
                            }
                            else
                            {
                                item.ImageIndex = 3;
                            }
                            break;
                        case AowGameType.Aow2:
                            item.ImageIndex = 4;
                            break;
                        case AowGameType.AowSm:
                            item.ImageIndex = 5;
                            break;
                        case AowGameType.AowMpe:
                            item.ImageIndex = 6;
                            break;
                        case AowGameType.Unknown:
                            item.ImageIndex = 7;
                            break;
                    }

                    listView.Items.Add(item);
                }

                _lvwColumnSorter.SortColumn = TicksColumn;
                listView.Sort();

                ListViewColumnResizer.ResizeColumns(listView);
            }
            else
            {
                ListViewColumnResizer.ResizeColumns(listView);
            }

            listView.EndUpdate();
        }

        /// <summary>The status text, with a "new sender" tag on a received turn from an address not seen before.</summary>
        private static string StatusLabel(Activity activity)
        {
            string label = activity.Status.Equals(ActivityState.None) ? string.Empty : Translator.TranslateEnum(activity.Status);
            if (activity.NewSender && activity.Status == ActivityState.Received)
            {
                string tag = Translator.Translate(NewSenderKey);
                label = string.Format("{0} ({1})", label, string.IsNullOrEmpty(tag) ? NewSenderFallback : tag);
            }
            return label;
        }

        /// <summary>
        /// Who has a sent turn, as "Who has the turn?" last found out: the player whose Wrapper says it holds the
        /// turn, or "probably with" the player the answers point at. Blank until anyone has been asked, and for a
        /// turn that is not out with the others.
        /// </summary>
        internal static string HolderLabel(Activity activity)
        {
            if (activity.Status != ActivityState.Sent)
            {
                return string.Empty;
            }
            if (!string.IsNullOrEmpty(activity.Holder))
            {
                return AliasHelper.Display(activity.Holder);
            }
            if (!string.IsNullOrEmpty(activity.LikelyHolder))
            {
                string likely = AliasHelper.Display(activity.LikelyHolder);
                string probably = Translator.Translate(ProbablyWithKey, likely);
                return string.IsNullOrEmpty(probably) ? string.Format(ProbablyWithFallback, likely) : probably;
            }
            return string.Empty;
        }

        private static string ToolTipFor(Activity activity)
        {
            StringBuilder tip = new StringBuilder(activity.FileName);
            //A narrow window shortens the map and status columns, so the tooltip carries them whole
            if (!string.IsNullOrEmpty(activity.MapTitle))
            {
                tip.Append(Environment.NewLine).Append("Map: ").Append(activity.MapTitle);
            }
            tip.Append(Environment.NewLine).Append("Status: ").Append(StatusLabel(activity));
            string holder = HolderLabel(activity);
            if (holder.Length > 0)
            {
                tip.Append(Environment.NewLine).Append("Who has it: ").Append(holder);
            }
            if (!string.IsNullOrEmpty(activity.Sender))
            {
                tip.Append(Environment.NewLine).Append("From: ").Append(AliasHelper.DisplayListWithAddresses(activity.Sender));
            }
            if (!string.IsNullOrEmpty(activity.Recipients))
            {
                tip.Append(Environment.NewLine).Append("To: ").Append(AliasHelper.DisplayListWithAddresses(activity.Recipients));
            }
            if (!string.IsNullOrEmpty(activity.Players))
            {
                tip.Append(Environment.NewLine).Append("Players: ").Append(AliasHelper.DisplayListWithAddresses(activity.Players));
            }
            if (!string.IsNullOrEmpty(activity.Whereabouts))
            {
                foreach (string line in activity.Whereabouts.Split(new[] { TurnQuery.WhereaboutsSeparator }, StringSplitOptions.RemoveEmptyEntries))
                {
                    tip.Append(Environment.NewLine).Append(AliasHelper.InText(line));
                }
            }
            return tip.ToString();
        }

        /// <summary>The label of the copy a game lives in, or the label it arrived with when the copy is unknown.</summary>
        private string CopyLabel(Activity activity)
        {
            if (GameManager != null && !string.IsNullOrEmpty(activity.InstallFolder))
            {
                AowGame game = GameManager.GetGameByFolder(activity.GameType, activity.InstallFolder);
                if (game != null)
                {
                    return game.Label;
                }
            }
            return activity.ModLabel ?? string.Empty;
        }

        private string ImageKeyFor(Activity activity)
        {
            return GameManager != null ? GameManager.ImageKeyFor(activity) : AowGame.ImageKeyFor(activity.GameType, activity.ModLabel);
        }

        private void RaiseListChanged()
        {
            if (OnListChanged != null)
            {
                OnListChanged(this, new EventArgs());
            }
        }

        private List<Activity> GetSelectedActivities()
        {
            List<Activity> returnVal = new List<Activity>();

            if (listView.SelectedItems.Count > 0)
            {
                foreach (ListViewItem selected in listView.SelectedItems)
                {
                    returnVal.Add((Activity)selected.Tag);
                }
            }

            return returnVal;
        }

        private void RemoveSelected(List<Activity> theActivities)
        {
            if (theActivities != null && theActivities.Count > 0)
            {
                foreach (Activity activity in theActivities)
                {
                    _activityLog.Activities.Remove(activity);
                }                
                Refresh();
                RaiseListChanged();
            }
        }

        private void MarkState(ActivityState state, List<Activity> theActivities)
        {
            if (theActivities != null && theActivities.Count > 0)
            {
                foreach (Activity activity in theActivities)
                {
                    activity.Status = state;
                }
                Refresh();
                RaiseListChanged();
            }
        }

        private void listView_DoubleClick(object sender, System.EventArgs e)
        {
            if (OnDoubleClick != null)
            {
                List<Activity> theList = GetSelectedActivities();

                if (theList != null && theList.Count == 1)
                {
                    OnDoubleClick(this, theList);
                }
            }
        }

        private void SetItemColour(ListViewItem listItem, Activity activity, int age)
        {
            switch (activity.Status)
            { 
                case ActivityState.Received:
                    listItem.BackColor = SystemColors.Info;
                    if (activity.NewSender)
                    {
                        listItem.ForeColor = Color.DarkRed;
                        listItem.Font = new Font(listItem.Font ?? SystemFonts.DefaultFont, FontStyle.Bold);
                    }
                    break;
                case ActivityState.Sent:
                    if (age >= 14 && age < 28)
                    {
                        listItem.BackColor = Color.PeachPuff;
                    }
                    else if (age >= 28)
                    {
                        listItem.BackColor = Color.MistyRose;
                    }
                    break;
                case ActivityState.Pending:
                    listItem.ForeColor = Color.Blue;
                    break;
                case ActivityState.Ended:
                    listItem.ForeColor = Color.Gray;
                    break;
                case ActivityState.Paused:
                    listItem.Font = new Font(listItem.Font ?? SystemFonts.DefaultFont, FontStyle.Italic);
                    break;
            }
        }

        private int GetAgeInDays(string theTicks)
        {
            int returnVal = 0;
            long ticks;
            if (long.TryParse(theTicks, out ticks))
            {
                DateTime timeStamp = new DateTime(ticks);

                TimeSpan age = DateTime.Now.Subtract(timeStamp);
                returnVal = age.Days;
            }
            return returnVal;
        }

        private void ActivityListView_Resize(object sender, EventArgs e)
        {
            listView.BeginUpdate();
            ListViewColumnResizer.ResizeColumns(listView);
            listView.EndUpdate();
        }

        #endregion

        #region Context Menu

        private void CreateContextMenu()
        {
            _contextMenu = new ContextMenuStrip();


            EventHandler menuItemClickEvent = new EventHandler(ContextMenu_Click);
            _contextMenu = new ContextMenuStrip();

            ToolStripMenuItem remove = new ToolStripMenuItem();
            ToolStripMenuItem markEnded = new ToolStripMenuItem();
            _pauseMenuItem = new ToolStripMenuItem();
            ToolStripMenuItem markSent = new ToolStripMenuItem();
            _resendMenuItem = new ToolStripMenuItem();
            _moveToMenuItem = new ToolStripMenuItem();
            _whereIsMenuItem = new ToolStripMenuItem();
            _restartMenuItem = new ToolStripMenuItem();
            _historyMenuItem = new ToolStripMenuItem();

            _contextMenu.Items.AddRange(new ToolStripMenuItem[] { _resendMenuItem, _moveToMenuItem, _whereIsMenuItem, _historyMenuItem, _restartMenuItem, _pauseMenuItem, markEnded, markSent, remove });

            _historyMenuItem.Text = Translator.Translate(Menu_TurnHistory_Tag);
            _historyMenuItem.Tag = Menu_TurnHistory_Tag;
            _historyMenuItem.Click += menuItemClickEvent;

            _restartMenuItem.Text = Translator.Translate(Menu_RestartTurn_Tag);
            _restartMenuItem.Tag = Menu_RestartTurn_Tag;
            _restartMenuItem.Click += menuItemClickEvent;

            string whereIs = Translator.Translate(Menu_WhereIs_Tag);
            _whereIsMenuItem.Text = string.IsNullOrEmpty(whereIs) ? WhereIsFallback : whereIs;
            _whereIsMenuItem.Tag = Menu_WhereIs_Tag;
            _whereIsMenuItem.Click += menuItemClickEvent;

            _contextMenu.Opening += new System.ComponentModel.CancelEventHandler(ContextMenu_Popup);

            _resendMenuItem.Text = Translator.Translate(Menu_Resend_Tag);
            _resendMenuItem.Tag = Menu_Resend_Tag;
            _resendMenuItem.Click += menuItemClickEvent;

            _moveToMenuItem.Text = Translator.Translate(Menu_MoveTo_Tag);
            _moveToMenuItem.Tag = Menu_MoveTo_Tag;

            _pauseMenuItem.Tag = Menu_MarkPaused_Tag;
            _pauseMenuItem.Click += menuItemClickEvent;

            markEnded.Text = Translator.Translate(Menu_MarkEnded_Tag);
            markEnded.Tag = Menu_MarkEnded_Tag;
            markEnded.Click += menuItemClickEvent;

            markSent.Text = Translator.Translate(Menu_MarkSent_Tag);
            markSent.Tag = Menu_MarkSent_Tag;
            markSent.Click += menuItemClickEvent;

            remove.Text = Translator.Translate(Menu_Remove_Tag);
            remove.Tag = Menu_Remove_Tag;
            remove.Click += menuItemClickEvent;

            listView.ContextMenuStrip = _contextMenu;
        }

        private void ContextMenu_Click(object sender, EventArgs e)
        {
            List<Activity> selected = GetSelectedActivities();

            if (selected != null && selected.Count > 0)
            {
                string senderTag = ((ToolStripMenuItem)sender).Tag.ToString();

                switch (senderTag)
                {
                    case Menu_Remove_Tag:
                        RemoveSelected(selected);
                        if (OnDeleteClick != null)
                        {
                            OnDeleteClick(this, selected);
                        }
                        break;
                    case Menu_MarkEnded_Tag:
                        MarkState(ActivityState.Ended, selected);
                        if (OnMarkAsEnded != null)
                        {
                            OnMarkAsEnded(this, selected);
                        }
                        break;
                    case Menu_MarkSent_Tag:
                        MarkState(ActivityState.Sent, selected);
                        break;
                    case Menu_MarkPaused_Tag:
                        if (selected.All(activity => activity.Status == ActivityState.Paused))
                        {
                            //Taken up again: the turn waits for the player as it did
                            MarkState(ActivityState.Received, selected);
                        }
                        else
                        {
                            List<Activity> wereEnded = selected.Where(activity => activity.Status == ActivityState.Ended).ToList();
                            MarkState(ActivityState.Paused, selected);
                            if (OnMarkAsPaused != null && wereEnded.Count > 0)
                            {
                                OnMarkAsPaused(this, wereEnded);
                            }
                        }
                        break;
                    case Menu_Resend_Tag:
                        if (OnResendClick != null)
                        {
                            OnResendClick(this, selected);
                        }
                        break;
                    case Menu_WhereIs_Tag:
                        if (OnWhereIs != null)
                        {
                            OnWhereIs(this, selected);
                        }
                        break;
                    case Menu_TurnHistory_Tag:
                        if (OnTurnHistory != null && CanShowHistory(selected))
                        {
                            OnTurnHistory(this, selected);
                        }
                        break;
                    case Menu_RestartTurn_Tag:
                        if (OnRestartTurn != null && CanRestart(selected))
                        {
                            OnRestartTurn(this, selected);
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Restart turn is for one game whose turn waits for the player. A turn already sent is not offered: playing it
        /// again would send the next player a second, different turn.
        /// </summary>
        /// <summary>One game at a time has its emails listed.</summary>
        internal static bool CanShowHistory(IList<Activity> selected)
        {
            return selected != null && selected.Count == 1 && selected[0] != null && !string.IsNullOrEmpty(selected[0].FileName);
        }

        internal static bool CanRestart(IList<Activity> selected)
        {
            return selected != null && selected.Count == 1 && selected[0] != null &&
                selected[0].Status == ActivityState.Received && !string.IsNullOrEmpty(selected[0].FileName);
        }

        private void ContextMenu_Popup(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool enabled = listView.SelectedItems.Count > 0;
            foreach (ToolStripMenuItem menu in _contextMenu.Items)
            {
                menu.Enabled = enabled;
            }

            bool resend = false;
            foreach (Activity activity in GetSelectedActivities())
            {
                resend = !activity.Status.Equals(ActivityState.Ended) && AowEmailWrapper.Helpers.ResendHelper.CanResend(activity.FileName);
                if (!resend)
                {
                    break;
                }
            }

            _resendMenuItem.Enabled = resend;

            _restartMenuItem.Enabled = CanRestart(GetSelectedActivities());
            _historyMenuItem.Enabled = CanShowHistory(GetSelectedActivities());

            //Only a turn that has left this player can be somewhere else
            _whereIsMenuItem.Enabled = enabled && GetSelectedActivities().All(activity => activity.Status.Equals(ActivityState.Sent) && TurnQuery.PlayersToAsk(activity, null).Count > 0);

            //Only a turn the player holds (or a game ended by mistake) can be put aside; paused ones can be resumed
            List<Activity> chosen = GetSelectedActivities();
            bool allPaused = chosen.Count > 0 && chosen.All(activity => activity.Status == ActivityState.Paused);
            string pauseText = Translator.Translate(allPaused ? ResumeKey : Menu_MarkPaused_Tag);
            _pauseMenuItem.Text = string.IsNullOrEmpty(pauseText) ? (allPaused ? ResumeFallback : MarkPausedFallback) : pauseText;
            _pauseMenuItem.Enabled = enabled && (allPaused || chosen.All(activity => activity.Status == ActivityState.Received || activity.Status == ActivityState.Ended));

            PopulateMoveTo();
        }

        /// <summary>Lists the other copies of the selected game's type; hidden when there is only one copy.</summary>
        private void PopulateMoveTo()
        {
            _moveToMenuItem.DropDownItems.Clear();
            _moveToMenuItem.Visible = false;

            List<Activity> selected = GetSelectedActivities();
            if (GameManager == null || selected.Count != 1 || selected[0].GameType.Equals(AowGameType.Unknown))
            {
                return;
            }

            Activity activity = selected[0];
            AowGame current = GameManager.GetGameForActivity(activity);

            foreach (AowGame game in GameManager.GetInstalls(activity.GameType))
            {
                if (current != null && game.Id == current.Id)
                {
                    continue;
                }

                AowGame target = game;
                ToolStripMenuItem item = new ToolStripMenuItem(AowGameManager.MenuName(GameManager.Games, game));
                item.ToolTipText = game.Folder;
                item.Click += (sender, e) =>
                {
                    if (OnMoveTo != null)
                    {
                        OnMoveTo(this, activity, target);
                    }
                };
                _moveToMenuItem.DropDownItems.Add(item);
            }

            _moveToMenuItem.Visible = _moveToMenuItem.DropDownItems.Count > 0;
            _moveToMenuItem.Enabled = true;
        }

        #endregion
    }
}
