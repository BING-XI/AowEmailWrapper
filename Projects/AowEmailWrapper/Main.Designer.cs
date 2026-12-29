namespace AowEmailWrapper
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                DisposeTrayIcons();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            AowEmailWrapper.ConfigFramework.PreferencesConfigValues preferencesConfigValues1 = new AowEmailWrapper.ConfigFramework.PreferencesConfigValues();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.imageListIcons = new System.Windows.Forms.ImageList(this.components);
            this.panelBottom = new System.Windows.Forms.Panel();
            this.cmdSave = new System.Windows.Forms.Button();
            this.panelLocalMessageStore = new System.Windows.Forms.Panel();
            this.cmdMessageStore = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.tabControlMain = new AowEmailWrapper.Controls.ThemedTabControl();
            this.tabAccounts = new System.Windows.Forms.TabPage();
            this.accountsConfig = new AowEmailWrapper.Controls.AccountsConfig();
            this.tabActivity = new System.Windows.Forms.TabPage();
            this.activityListView = new AowEmailWrapper.Controls.ActivityListView();
            this.tabAliases = new System.Windows.Forms.TabPage();
            this.aliasesConfig = new AowEmailWrapper.Controls.AliasesConfig();
            this.tabGames = new System.Windows.Forms.TabPage();
            this.gamesConfig = new AowEmailWrapper.Controls.GamesConfig();
            this.tabPreferences = new System.Windows.Forms.TabPage();
            this.preferencesConfig = new AowEmailWrapper.Controls.PreferencesConfig();
            this.tabAbout = new System.Windows.Forms.TabPage();
            this.panelAbout = new System.Windows.Forms.Panel();
            this.panelCredits = new System.Windows.Forms.Panel();
            this.groupCodeContributors = new System.Windows.Forms.GroupBox();
            this.lblCodeCon5 = new System.Windows.Forms.Label();
            this.lblCodeCon6 = new System.Windows.Forms.Label();
            this.lblCodeCon4 = new System.Windows.Forms.Label();
            this.lblCodeCon3 = new System.Windows.Forms.Label();
            this.lblCodeCon2 = new System.Windows.Forms.Label();
            this.lblCodeCon1 = new System.Windows.Forms.Label();
            this.groupTranslators = new System.Windows.Forms.GroupBox();
            this.lblTrans10 = new System.Windows.Forms.Label();
            this.lblTrans8 = new System.Windows.Forms.Label();
            this.lblTrans7 = new System.Windows.Forms.Label();
            this.lblTrans6 = new System.Windows.Forms.Label();
            this.lblTrans5 = new System.Windows.Forms.Label();
            this.lblTrans4 = new System.Windows.Forms.Label();
            this.lblTrans3 = new System.Windows.Forms.Label();
            this.lblTrans2 = new System.Windows.Forms.Label();
            this.lblTrans1 = new System.Windows.Forms.Label();
            this.groupBetaTesters = new System.Windows.Forms.GroupBox();
            this.lblTester10 = new System.Windows.Forms.Label();
            this.lblTester9 = new System.Windows.Forms.Label();
            this.lblTester8 = new System.Windows.Forms.Label();
            this.lblTester7 = new System.Windows.Forms.Label();
            this.lblTester6 = new System.Windows.Forms.Label();
            this.lblTester5 = new System.Windows.Forms.Label();
            this.lblTester4 = new System.Windows.Forms.Label();
            this.lblTester3 = new System.Windows.Forms.Label();
            this.lblTester2 = new System.Windows.Forms.Label();
            this.lblTester1 = new System.Windows.Forms.Label();
            this.groupAuthors = new System.Windows.Forms.GroupBox();
            this.lblAuthor2 = new System.Windows.Forms.Label();
            this.lblAuthor3 = new System.Windows.Forms.Label();
            this.lblAuthor1 = new System.Windows.Forms.Label();
            this.lblNotice = new System.Windows.Forms.Label();
            this.panelTitle = new System.Windows.Forms.Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.groupDedication = new System.Windows.Forms.GroupBox();
            this.lblDedication = new System.Windows.Forms.Label();
            this.lblDedicationQuote = new System.Windows.Forms.Label();
            this.lblDedicationBy = new System.Windows.Forms.Label();
            this.tableDedication = new System.Windows.Forms.TableLayoutPanel();
            this.tableDiscordIntro = new System.Windows.Forms.TableLayoutPanel();
            this.groupDiscord = new System.Windows.Forms.GroupBox();
            this.lblDiscordIntro = new System.Windows.Forms.Label();
            this.tableDiscord = new System.Windows.Forms.TableLayoutPanel();
            this.lblDiscordZig = new System.Windows.Forms.Label();
            this.linkDiscordZig = new System.Windows.Forms.LinkLabel();
            this.lblDiscordAow1 = new System.Windows.Forms.Label();
            this.linkDiscordAow1 = new System.Windows.Forms.LinkLabel();
            this.lblDiscordAowx = new System.Windows.Forms.Label();
            this.linkDiscordAowx = new System.Windows.Forms.LinkLabel();
            this.lblDiscordAow2 = new System.Windows.Forms.Label();
            this.linkDiscordAow2 = new System.Windows.Forms.LinkLabel();
            this.groupBoxSupport = new System.Windows.Forms.GroupBox();
            this.flowSupport = new System.Windows.Forms.FlowLayoutPanel();
            this.cmdQuickStart = new System.Windows.Forms.Button();
            this.cmdManual = new System.Windows.Forms.Button();
            this.cmdCheckUpdates = new System.Windows.Forms.Button();
            this.cmdLogFolder = new System.Windows.Forms.Button();
            this.cmdReportBug = new System.Windows.Forms.Button();
            this.lblTrans11 = new System.Windows.Forms.Label();
            this.panelBottom.SuspendLayout();
            this.panelLocalMessageStore.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabAccounts.SuspendLayout();
            this.tabActivity.SuspendLayout();
            this.tabAliases.SuspendLayout();
            this.tabGames.SuspendLayout();
            this.tabPreferences.SuspendLayout();
            this.tabAbout.SuspendLayout();
            this.panelAbout.SuspendLayout();
            this.groupDedication.SuspendLayout();
            this.tableDedication.SuspendLayout();
            this.tableDiscordIntro.SuspendLayout();
            this.groupDiscord.SuspendLayout();
            this.tableDiscord.SuspendLayout();
            this.groupBoxSupport.SuspendLayout();
            this.flowSupport.SuspendLayout();
            this.panelCredits.SuspendLayout();
            this.groupCodeContributors.SuspendLayout();
            this.groupTranslators.SuspendLayout();
            this.groupBetaTesters.SuspendLayout();
            this.groupAuthors.SuspendLayout();
            this.panelTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // notifyIcon
            // 
            this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Visible = true;
            this.notifyIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon_MouseDoubleClick);
            // 
            // imageListIcons
            // 
            this.imageListIcons.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.cmdSave);
            this.panelBottom.Controls.Add(this.panelLocalMessageStore);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 549);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(2, 5, 2, 5);
            this.panelBottom.Size = new System.Drawing.Size(522, 44);
            this.panelBottom.TabIndex = 2;
            // 
            // cmdSave
            // 
            this.cmdSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmdSave.Enabled = false;
            this.cmdSave.Location = new System.Drawing.Point(184, 5);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(336, 34);
            this.cmdSave.TabIndex = 2;
            this.cmdSave.Text = "Save Settings";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // panelLocalMessageStore
            // 
            this.panelLocalMessageStore.Controls.Add(this.cmdMessageStore);
            this.panelLocalMessageStore.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLocalMessageStore.Location = new System.Drawing.Point(2, 5);
            this.panelLocalMessageStore.Name = "panelLocalMessageStore";
            this.panelLocalMessageStore.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.panelLocalMessageStore.Size = new System.Drawing.Size(182, 34);
            this.panelLocalMessageStore.TabIndex = 1;
            this.panelLocalMessageStore.Visible = false;
            // 
            // cmdMessageStore
            // 
            this.cmdMessageStore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmdMessageStore.Location = new System.Drawing.Point(0, 0);
            this.cmdMessageStore.Name = "cmdMessageStore";
            this.cmdMessageStore.Size = new System.Drawing.Size(177, 34);
            this.cmdMessageStore.TabIndex = 3;
            this.cmdMessageStore.Text = "Show POP3 Emails";
            this.cmdMessageStore.UseVisualStyleBackColor = true;
            this.cmdMessageStore.Click += new System.EventHandler(this.cmdMessageStore_Click);
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.tabControlMain);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.panelMain.Size = new System.Drawing.Size(522, 549);
            this.panelMain.TabIndex = 3;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabAccounts);
            this.tabControlMain.Controls.Add(this.tabActivity);
            this.tabControlMain.Controls.Add(this.tabAliases);
            this.tabControlMain.Controls.Add(this.tabGames);
            this.tabControlMain.Controls.Add(this.tabPreferences);
            this.tabControlMain.Controls.Add(this.tabAbout);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 5);
            this.tabControlMain.Margin = new System.Windows.Forms.Padding(2);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(522, 544);
            this.tabControlMain.TabIndex = 2;
            // 
            // tabAccounts
            // 
            this.tabAccounts.Controls.Add(this.accountsConfig);
            this.tabAccounts.Location = new System.Drawing.Point(4, 22);
            this.tabAccounts.Name = "tabAccounts";
            this.tabAccounts.Padding = new System.Windows.Forms.Padding(5);
            this.tabAccounts.Size = new System.Drawing.Size(514, 518);
            this.tabAccounts.TabIndex = 6;
            this.tabAccounts.Text = "Accounts";
            this.tabAccounts.UseVisualStyleBackColor = true;
            // 
            // accountsConfig
            // 
            this.accountsConfig.Config = null;
            this.accountsConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accountsConfig.Location = new System.Drawing.Point(5, 5);
            this.accountsConfig.Name = "accountsConfig";
            this.accountsConfig.Size = new System.Drawing.Size(504, 508);
            this.accountsConfig.TabIndex = 0;
            // 
            // tabActivity
            // 
            this.tabActivity.Controls.Add(this.activityListView);
            this.tabActivity.Location = new System.Drawing.Point(4, 22);
            this.tabActivity.Name = "tabActivity";
            this.tabActivity.Size = new System.Drawing.Size(514, 518);
            this.tabActivity.TabIndex = 7;
            this.tabActivity.Text = "Activity Log";
            this.tabActivity.UseVisualStyleBackColor = true;
            // 
            // activityListView
            // 
            this.activityListView.ActivityLog = null;
            this.activityListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.activityListView.Location = new System.Drawing.Point(0, 0);
            this.activityListView.Name = "activityListView";
            this.activityListView.Padding = new System.Windows.Forms.Padding(5);
            this.activityListView.Size = new System.Drawing.Size(514, 518);
            this.activityListView.SmallImageList = null;
            this.activityListView.TabIndex = 0;
            //
            // tabAliases
            //
            this.tabAliases.Controls.Add(this.aliasesConfig);
            this.tabAliases.Location = new System.Drawing.Point(4, 22);
            this.tabAliases.Name = "tabAliases";
            this.tabAliases.Size = new System.Drawing.Size(514, 518);
            this.tabAliases.TabIndex = 9;
            this.tabAliases.Text = "Aliases";
            this.tabAliases.UseVisualStyleBackColor = true;
            //
            // aliasesConfig
            //
            this.aliasesConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.aliasesConfig.Location = new System.Drawing.Point(0, 0);
            this.aliasesConfig.Name = "aliasesConfig";
            this.aliasesConfig.Size = new System.Drawing.Size(514, 518);
            this.aliasesConfig.TabIndex = 0;
            //
            // tabGames
            //
            this.tabGames.Controls.Add(this.gamesConfig);
            this.tabGames.Location = new System.Drawing.Point(4, 22);
            this.tabGames.Name = "tabGames";
            this.tabGames.Size = new System.Drawing.Size(514, 518);
            this.tabGames.TabIndex = 8;
            this.tabGames.Text = "Games";
            this.tabGames.UseVisualStyleBackColor = true;
            //
            // gamesConfig
            //
            this.gamesConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamesConfig.Location = new System.Drawing.Point(0, 0);
            this.gamesConfig.Name = "gamesConfig";
            this.gamesConfig.Size = new System.Drawing.Size(514, 518);
            this.gamesConfig.TabIndex = 0;
            //
            // tabPreferences
            // 
            // The group box is added first so the top-docked preferences control is laid out above it
            this.tabPreferences.Controls.Add(this.groupBoxSupport);
            this.tabPreferences.Controls.Add(this.preferencesConfig);
            this.tabPreferences.Location = new System.Drawing.Point(4, 22);
            this.tabPreferences.Margin = new System.Windows.Forms.Padding(2);
            this.tabPreferences.Name = "tabPreferences";
            this.tabPreferences.Size = new System.Drawing.Size(514, 518);
            this.tabPreferences.TabIndex = 3;
            this.tabPreferences.Text = "Settings";
            this.tabPreferences.UseVisualStyleBackColor = true;
            // 
            // preferencesConfig
            // 
            preferencesConfigValues1.Autostart = false;
            preferencesConfigValues1.CopyToEmailOut = false;
            preferencesConfigValues1.GameWrapperDataPort = 49252;
            preferencesConfigValues1.LanguageCode = null;
            preferencesConfigValues1.PlaySoundOnEmail = false;
            preferencesConfigValues1.PlaySoundOnSend = false;
            preferencesConfigValues1.SaveFolder = AowEmailWrapper.ConfigFramework.EmailSaveFolder.EmailIn;
            this.preferencesConfig.Config = preferencesConfigValues1;
            this.preferencesConfig.Dock = System.Windows.Forms.DockStyle.Top;
            this.preferencesConfig.Location = new System.Drawing.Point(0, 0);
            this.preferencesConfig.Margin = new System.Windows.Forms.Padding(2);
            this.preferencesConfig.Name = "preferencesConfig";
            this.preferencesConfig.Padding = new System.Windows.Forms.Padding(5);
            this.preferencesConfig.Size = new System.Drawing.Size(514, 337);
            this.preferencesConfig.TabIndex = 0;
            // 
            // tabAbout
            // 
            this.tabAbout.Controls.Add(this.panelAbout);
            this.tabAbout.Location = new System.Drawing.Point(4, 22);
            this.tabAbout.Name = "tabAbout";
            this.tabAbout.Size = new System.Drawing.Size(514, 518);
            this.tabAbout.TabIndex = 5;
            this.tabAbout.Text = "About";
            this.tabAbout.UseVisualStyleBackColor = true;
            // 
            // panelAbout
            // 
            // The fill-docked credits panel is first so it is laid out after the top-docked sections;
            // those go in reverse order: title, notice, Discord servers, dedication
            this.panelAbout.Controls.Add(this.panelCredits);
            this.panelAbout.Controls.Add(this.groupDedication);
            this.panelAbout.Controls.Add(this.groupDiscord);
            this.panelAbout.Controls.Add(this.lblNotice);
            this.panelAbout.Controls.Add(this.panelTitle);
            this.panelAbout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAbout.Location = new System.Drawing.Point(0, 0);
            this.panelAbout.Name = "panelAbout";
            this.panelAbout.Padding = new System.Windows.Forms.Padding(5);
            this.panelAbout.Size = new System.Drawing.Size(514, 518);
            this.panelAbout.TabIndex = 0;
            // 
            // panelCredits
            // 
            this.panelCredits.AutoScroll = true;
            this.panelCredits.Controls.Add(this.groupCodeContributors);
            this.panelCredits.Controls.Add(this.groupTranslators);
            this.panelCredits.Controls.Add(this.groupBetaTesters);
            this.panelCredits.Controls.Add(this.groupAuthors);
            this.panelCredits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCredits.Location = new System.Drawing.Point(5, 128);
            this.panelCredits.Name = "panelCredits";
            this.panelCredits.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.panelCredits.Size = new System.Drawing.Size(504, 385);
            this.panelCredits.TabIndex = 14;
            // 
            // groupCodeContributors
            // 
            this.groupCodeContributors.Controls.Add(this.lblCodeCon6);
            this.groupCodeContributors.Controls.Add(this.lblCodeCon5);
            this.groupCodeContributors.Controls.Add(this.lblCodeCon4);
            this.groupCodeContributors.Controls.Add(this.lblCodeCon3);
            this.groupCodeContributors.Controls.Add(this.lblCodeCon2);
            this.groupCodeContributors.Controls.Add(this.lblCodeCon1);
            this.groupCodeContributors.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupCodeContributors.Location = new System.Drawing.Point(0, 775);
            this.groupCodeContributors.Name = "groupCodeContributors";
            this.groupCodeContributors.Size = new System.Drawing.Size(485, 202);
            this.groupCodeContributors.TabIndex = 17;
            this.groupCodeContributors.TabStop = false;
            this.groupCodeContributors.Text = "Code Contributors";
            // 
            // lblCodeCon5
            // 
            this.lblCodeCon6.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCodeCon6.Location = new System.Drawing.Point(3, 166);
            this.lblCodeCon6.Name = "lblCodeCon6";
            this.lblCodeCon6.Size = new System.Drawing.Size(479, 30);
            this.lblCodeCon6.TabIndex = 6;
            this.lblCodeCon6.Text = "Microsoft sign-in; MSAL (Microsoft Authentication Library)";
            this.lblCodeCon5.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCodeCon5.Location = new System.Drawing.Point(3, 136);
            this.lblCodeCon5.Name = "lblCodeCon5";
            this.lblCodeCon5.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblCodeCon5.Size = new System.Drawing.Size(479, 30);
            this.lblCodeCon5.TabIndex = 43;
            this.lblCodeCon5.Text = "Icon encoder library; Joshua Flanagan";
            // 
            // lblCodeCon4
            // 
            this.lblCodeCon4.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCodeCon4.Location = new System.Drawing.Point(3, 106);
            this.lblCodeCon4.Name = "lblCodeCon4";
            this.lblCodeCon4.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblCodeCon4.Size = new System.Drawing.Size(479, 30);
            this.lblCodeCon4.TabIndex = 42;
            this.lblCodeCon4.Text = "Mail library; MailKit by Jeffrey Stedfast";
            // 
            // lblCodeCon3
            // 
            this.lblCodeCon3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCodeCon3.Location = new System.Drawing.Point(3, 76);
            this.lblCodeCon3.Name = "lblCodeCon3";
            this.lblCodeCon3.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblCodeCon3.Size = new System.Drawing.Size(479, 30);
            this.lblCodeCon3.TabIndex = 41;
            this.lblCodeCon3.Text = "ASG file decoder; HellBrick";
            // 
            // lblCodeCon2
            // 
            this.lblCodeCon2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCodeCon2.Location = new System.Drawing.Point(3, 46);
            this.lblCodeCon2.Name = "lblCodeCon2";
            this.lblCodeCon2.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblCodeCon2.Size = new System.Drawing.Size(479, 30);
            this.lblCodeCon2.TabIndex = 39;
            this.lblCodeCon2.Text = "zlib.net library; Jean-loup Gailly, Mark Adler";
            // 
            // lblCodeCon1
            // 
            this.lblCodeCon1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCodeCon1.Location = new System.Drawing.Point(3, 16);
            this.lblCodeCon1.Name = "lblCodeCon1";
            this.lblCodeCon1.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblCodeCon1.Size = new System.Drawing.Size(479, 30);
            this.lblCodeCon1.TabIndex = 38;
            this.lblCodeCon1.Text = "c# Email Server; Eric Daugherty";
            // 
            // groupTranslators
            // 
            this.groupTranslators.Controls.Add(this.lblTrans11);
            this.groupTranslators.Controls.Add(this.lblTrans10);
            this.groupTranslators.Controls.Add(this.lblTrans8);
            this.groupTranslators.Controls.Add(this.lblTrans7);
            this.groupTranslators.Controls.Add(this.lblTrans6);
            this.groupTranslators.Controls.Add(this.lblTrans5);
            this.groupTranslators.Controls.Add(this.lblTrans4);
            this.groupTranslators.Controls.Add(this.lblTrans3);
            this.groupTranslators.Controls.Add(this.lblTrans2);
            this.groupTranslators.Controls.Add(this.lblTrans1);
            this.groupTranslators.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupTranslators.Location = new System.Drawing.Point(0, 453);
            this.groupTranslators.Name = "groupTranslators";
            this.groupTranslators.Size = new System.Drawing.Size(485, 322);
            this.groupTranslators.TabIndex = 16;
            this.groupTranslators.TabStop = false;
            this.groupTranslators.Text = "Translators";
            // 
            // lblTrans10
            // 
            this.lblTrans10.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans10.Location = new System.Drawing.Point(3, 256);
            this.lblTrans10.Name = "lblTrans10";
            this.lblTrans10.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans10.Size = new System.Drawing.Size(479, 30);
            this.lblTrans10.TabIndex = 37;
            this.lblTrans10.Text = "Русский; HellBrick";
            // 
            // lblTrans8
            // 
            this.lblTrans8.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans8.Location = new System.Drawing.Point(3, 226);
            this.lblTrans8.Name = "lblTrans8";
            this.lblTrans8.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans8.Size = new System.Drawing.Size(479, 30);
            this.lblTrans8.TabIndex = 35;
            this.lblTrans8.Text = "Română; David Roşca";
            // 
            // lblTrans7
            // 
            this.lblTrans7.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans7.Location = new System.Drawing.Point(3, 196);
            this.lblTrans7.Name = "lblTrans7";
            this.lblTrans7.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans7.Size = new System.Drawing.Size(479, 30);
            this.lblTrans7.TabIndex = 34;
            this.lblTrans7.Text = "Suomi; Joel Juntunen";
            // 
            // lblTrans6
            // 
            this.lblTrans6.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans6.Location = new System.Drawing.Point(3, 166);
            this.lblTrans6.Name = "lblTrans6";
            this.lblTrans6.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans6.Size = new System.Drawing.Size(479, 30);
            this.lblTrans6.TabIndex = 33;
            this.lblTrans6.Text = "Polski; Paweł Strzelec, Daniel Krefft";
            // 
            // lblTrans5
            // 
            this.lblTrans5.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans5.Location = new System.Drawing.Point(3, 136);
            this.lblTrans5.Name = "lblTrans5";
            this.lblTrans5.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans5.Size = new System.Drawing.Size(479, 30);
            this.lblTrans5.TabIndex = 32;
            this.lblTrans5.Text = "Dansk; Kasper Østergaard, Kaare Østergaard";
            // 
            // lblTrans4
            // 
            this.lblTrans4.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans4.Location = new System.Drawing.Point(3, 106);
            this.lblTrans4.Name = "lblTrans4";
            this.lblTrans4.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans4.Size = new System.Drawing.Size(479, 30);
            this.lblTrans4.TabIndex = 31;
            this.lblTrans4.Text = "Nederlands; Steven Woltering, Marin van Noord";
            // 
            // lblTrans3
            // 
            this.lblTrans3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans3.Location = new System.Drawing.Point(3, 76);
            this.lblTrans3.Name = "lblTrans3";
            this.lblTrans3.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans3.Size = new System.Drawing.Size(479, 30);
            this.lblTrans3.TabIndex = 30;
            this.lblTrans3.Text = "Español; Federico Abella";
            // 
            // lblTrans2
            // 
            this.lblTrans2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans2.Location = new System.Drawing.Point(3, 46);
            this.lblTrans2.Name = "lblTrans2";
            this.lblTrans2.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans2.Size = new System.Drawing.Size(479, 30);
            this.lblTrans2.TabIndex = 29;
            this.lblTrans2.Text = "Deutsch; Armin Jost";
            // 
            // lblTrans1
            // 
            this.lblTrans1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans1.Location = new System.Drawing.Point(3, 16);
            this.lblTrans1.Name = "lblTrans1";
            this.lblTrans1.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans1.Size = new System.Drawing.Size(479, 30);
            this.lblTrans1.TabIndex = 28;
            this.lblTrans1.Text = "Français; Nguyen Huy Hai, Aggelon";
            // 
            // groupBetaTesters
            // 
            this.groupBetaTesters.Controls.Add(this.lblTester10);
            this.groupBetaTesters.Controls.Add(this.lblTester9);
            this.groupBetaTesters.Controls.Add(this.lblTester8);
            this.groupBetaTesters.Controls.Add(this.lblTester7);
            this.groupBetaTesters.Controls.Add(this.lblTester6);
            this.groupBetaTesters.Controls.Add(this.lblTester5);
            this.groupBetaTesters.Controls.Add(this.lblTester4);
            this.groupBetaTesters.Controls.Add(this.lblTester3);
            this.groupBetaTesters.Controls.Add(this.lblTester2);
            this.groupBetaTesters.Controls.Add(this.lblTester1);
            this.groupBetaTesters.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBetaTesters.Location = new System.Drawing.Point(0, 91);
            this.groupBetaTesters.Name = "groupBetaTesters";
            this.groupBetaTesters.Size = new System.Drawing.Size(485, 362);
            this.groupBetaTesters.TabIndex = 15;
            this.groupBetaTesters.TabStop = false;
            this.groupBetaTesters.Text = "Beta Testers";
            // 
            // lblTester10
            // 
            this.lblTester10.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester10.Location = new System.Drawing.Point(3, 326);
            this.lblTester10.Name = "lblTester10";
            this.lblTester10.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester10.Size = new System.Drawing.Size(479, 30);
            this.lblTester10.TabIndex = 27;
            this.lblTester10.Text = "David Honess, United Kingdom: A big thank you to everyone who has contributed to " +
                "this program!";
            // 
            // lblTester9
            // 
            this.lblTester9.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester9.Location = new System.Drawing.Point(3, 296);
            this.lblTester9.Name = "lblTester9";
            this.lblTester9.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester9.Size = new System.Drawing.Size(479, 30);
            this.lblTester9.TabIndex = 26;
            this.lblTester9.Text = "Bryan Carter, United Kingdom: If it ain\'t broke, you haven\'t tested it long enoug" +
                "h!";
            // 
            // lblTester8
            // 
            this.lblTester8.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester8.Location = new System.Drawing.Point(3, 236);
            this.lblTester8.Name = "lblTester8";
            this.lblTester8.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester8.Size = new System.Drawing.Size(479, 60);
            this.lblTester8.TabIndex = 25;
            this.lblTester8.Text = resources.GetString("lblTester8.Text");
            // 
            // lblTester7
            // 
            this.lblTester7.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester7.Location = new System.Drawing.Point(3, 206);
            this.lblTester7.Name = "lblTester7";
            this.lblTester7.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester7.Size = new System.Drawing.Size(479, 30);
            this.lblTester7.TabIndex = 24;
            this.lblTester7.Text = "Kyle Welykholowa, Canada: Power to the peoples of the Age of Wonders!";
            // 
            // lblTester6
            // 
            this.lblTester6.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester6.Location = new System.Drawing.Point(3, 176);
            this.lblTester6.Name = "lblTester6";
            this.lblTester6.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester6.Size = new System.Drawing.Size(479, 30);
            this.lblTester6.TabIndex = 23;
            this.lblTester6.Text = "Jaime González Peña, Mexico: Thank you very much for the wrapper, it works wondro" +
                "usly.";
            // 
            // lblTester5
            // 
            this.lblTester5.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester5.Location = new System.Drawing.Point(3, 146);
            this.lblTester5.Name = "lblTester5";
            this.lblTester5.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester5.Size = new System.Drawing.Size(479, 30);
            this.lblTester5.TabIndex = 22;
            this.lblTester5.Text = "Frida Rodelo, Mexico: ¡A jugar!";
            // 
            // lblTester4
            // 
            this.lblTester4.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester4.Location = new System.Drawing.Point(3, 106);
            this.lblTester4.Name = "lblTester4";
            this.lblTester4.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester4.Size = new System.Drawing.Size(479, 40);
            this.lblTester4.TabIndex = 21;
            this.lblTester4.Text = "Kasper Bergh, Denmark: You live and learn. At any rate, you live. Unless of cours" +
                "e you\'re the Undead!";
            // 
            // lblTester3
            // 
            this.lblTester3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester3.Location = new System.Drawing.Point(3, 76);
            this.lblTester3.Name = "lblTester3";
            this.lblTester3.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester3.Size = new System.Drawing.Size(479, 30);
            this.lblTester3.TabIndex = 20;
            this.lblTester3.Text = "Aggelon, Nancy, France: Thanks Dave: this soft is a dream for PBEM players ! Enjo" +
                "y it !";
            // 
            // lblTester2
            // 
            this.lblTester2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester2.Location = new System.Drawing.Point(3, 46);
            this.lblTester2.Name = "lblTester2";
            this.lblTester2.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester2.Size = new System.Drawing.Size(479, 30);
            this.lblTester2.TabIndex = 19;
            this.lblTester2.Text = "Nguyen Huy Hai, Vietnam: I hope you enjoy playing game with the Wrapper as much a" +
                "s I do.";
            // 
            // lblTester1
            // 
            this.lblTester1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTester1.Location = new System.Drawing.Point(3, 16);
            this.lblTester1.Name = "lblTester1";
            this.lblTester1.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTester1.Size = new System.Drawing.Size(479, 30);
            this.lblTester1.TabIndex = 18;
            this.lblTester1.Text = "Travis, United States: I implore you to reconsider!!";
            // 
            // groupAuthors
            // 
            this.groupAuthors.Controls.Add(this.lblAuthor3);
            this.groupAuthors.Controls.Add(this.lblAuthor2);
            this.groupAuthors.Controls.Add(this.lblAuthor1);
            this.groupAuthors.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupAuthors.Location = new System.Drawing.Point(0, 0);
            this.groupAuthors.Name = "groupAuthors";
            this.groupAuthors.Size = new System.Drawing.Size(485, 124);
            this.groupAuthors.TabIndex = 13;
            this.groupAuthors.TabStop = false;
            this.groupAuthors.Text = "Authors";
            // 
            // lblAuthor2
            // 
            this.lblAuthor3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAuthor3.Location = new System.Drawing.Point(3, 82);
            this.lblAuthor3.Name = "lblAuthor3";
            this.lblAuthor3.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblAuthor3.Size = new System.Drawing.Size(479, 33);
            this.lblAuthor3.TabIndex = 8;
            this.lblAuthor3.Text = "Eugene Wolff: Version 2.0 (.NET 8, MailKit, Gmail and Microsoft sign-in)";
            this.lblAuthor2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAuthor2.Location = new System.Drawing.Point(3, 49);
            this.lblAuthor2.Name = "lblAuthor2";
            this.lblAuthor2.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblAuthor2.Size = new System.Drawing.Size(479, 33);
            this.lblAuthor2.TabIndex = 7;
            this.lblAuthor2.Text = "David N.T. Honess (Retired): Development, Programming";
            // 
            // lblAuthor1
            // 
            this.lblAuthor1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAuthor1.Location = new System.Drawing.Point(3, 16);
            this.lblAuthor1.Name = "lblAuthor1";
            this.lblAuthor1.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblAuthor1.Size = new System.Drawing.Size(479, 33);
            this.lblAuthor1.TabIndex = 6;
            this.lblAuthor1.Text = "Bryan S. Carter (Retired): Original concept, QA Testing";
            // 
            // lblNotice
            // 
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotice.Location = new System.Drawing.Point(5, 45);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Padding = new System.Windows.Forms.Padding(0, 10, 0, 6);
            this.lblNotice.Size = new System.Drawing.Size(504, 83);
            this.lblNotice.TabIndex = 10;
            this.lblNotice.Text = resources.GetString("lblNotice.Text");
            // 
            // panelTitle
            // 
            //
            // groupDedication
            //
            this.groupDedication.Controls.Add(this.tableDedication);
            this.groupDedication.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupDedication.Name = "groupDedication";
            this.groupDedication.Padding = new System.Windows.Forms.Padding(8, 3, 8, 8);
            this.groupDedication.Size = new System.Drawing.Size(504, 140);
            this.groupDedication.TabIndex = 18;
            this.groupDedication.TabStop = false;
            this.groupDedication.Text = "Dedication";
            //
            // lblDedication
            //
            this.lblDedication.AutoSize = true;
            this.lblDedication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDedication.Margin = new System.Windows.Forms.Padding(0);
            this.lblDedication.Name = "lblDedication";
            this.lblDedication.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.lblDedication.Text = "To the Heroes and Wizards who have been sent forever to the void - their towers torn asunder and their mounts slain.";
            //
            // lblDedicationQuote
            //
            this.lblDedicationQuote.AutoSize = true;
            this.lblDedicationQuote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDedicationQuote.Margin = new System.Windows.Forms.Padding(0);
            this.lblDedicationQuote.Font = new System.Drawing.Font(System.Drawing.SystemFonts.DefaultFont, System.Drawing.FontStyle.Italic);
            this.lblDedicationQuote.Name = "lblDedicationQuote";
            this.lblDedicationQuote.Padding = new System.Windows.Forms.Padding(12, 0, 12, 4);
            this.lblDedicationQuote.Text = "\"We escape to a realm that knows no Death. Though we do not know exactly what lies beyond this door, we hope that it will bring peace and immortalization for our peoples and a proper tribute to the fallen.\"";
            //
            // lblDedicationBy
            //
            this.lblDedicationBy.AutoSize = true;
            this.lblDedicationBy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDedicationBy.Margin = new System.Windows.Forms.Padding(0);
            this.lblDedicationBy.Name = "lblDedicationBy";
            this.lblDedicationBy.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.lblDedicationBy.Text = "- Black_Cat, Maugogam, Nov '24";
            //
            // tableDedication
            //
            this.tableDedication.AutoSize = true;
            this.tableDedication.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableDedication.ColumnCount = 1;
            this.tableDedication.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDedication.Controls.Add(this.lblDedication, 0, 0);
            this.tableDedication.Controls.Add(this.lblDedicationQuote, 0, 1);
            this.tableDedication.Controls.Add(this.lblDedicationBy, 0, 2);
            this.tableDedication.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableDedication.Name = "tableDedication";
            this.tableDedication.RowCount = 3;
            this.tableDedication.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableDedication.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableDedication.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // tableDiscordIntro
            //
            this.tableDiscordIntro.AutoSize = true;
            this.tableDiscordIntro.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableDiscordIntro.ColumnCount = 1;
            this.tableDiscordIntro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDiscordIntro.Controls.Add(this.lblDiscordIntro, 0, 0);
            this.tableDiscordIntro.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableDiscordIntro.Name = "tableDiscordIntro";
            this.tableDiscordIntro.RowCount = 1;
            this.tableDiscordIntro.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // groupDiscord
            //
            this.groupDiscord.Controls.Add(this.tableDiscord);
            this.groupDiscord.Controls.Add(this.tableDiscordIntro);
            this.groupDiscord.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupDiscord.Location = new System.Drawing.Point(5, 45);
            this.groupDiscord.Name = "groupDiscord";
            this.groupDiscord.Padding = new System.Windows.Forms.Padding(8, 3, 8, 8);
            this.groupDiscord.Size = new System.Drawing.Size(504, 140);
            this.groupDiscord.TabIndex = 17;
            this.groupDiscord.TabStop = false;
            this.groupDiscord.Text = "Discord servers";
            //
            // lblDiscordIntro
            //
            this.lblDiscordIntro.AutoSize = true;
            this.lblDiscordIntro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiscordIntro.Margin = new System.Windows.Forms.Padding(0);
            this.lblDiscordIntro.Name = "lblDiscordIntro";
            this.lblDiscordIntro.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.lblDiscordIntro.Text = "A few friendly places where players meet for play-by-email games:";
            //
            // tableDiscord
            //
            this.tableDiscord.AutoSize = true;
            this.tableDiscord.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableDiscord.ColumnCount = 2;
            this.tableDiscord.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableDiscord.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableDiscord.Controls.Add(this.lblDiscordZig, 0, 0);
            this.tableDiscord.Controls.Add(this.linkDiscordZig, 1, 0);
            this.tableDiscord.Controls.Add(this.lblDiscordAow1, 0, 1);
            this.tableDiscord.Controls.Add(this.linkDiscordAow1, 1, 1);
            this.tableDiscord.Controls.Add(this.lblDiscordAowx, 0, 2);
            this.tableDiscord.Controls.Add(this.linkDiscordAowx, 1, 2);
            this.tableDiscord.Controls.Add(this.lblDiscordAow2, 0, 3);
            this.tableDiscord.Controls.Add(this.linkDiscordAow2, 1, 3);
            this.tableDiscord.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableDiscord.Name = "tableDiscord";
            this.tableDiscord.RowCount = 4;
            this.tableDiscord.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableDiscord.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableDiscord.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableDiscord.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableDiscord.TabIndex = 1;
            //
            // lblDiscordZig
            //
            this.lblDiscordZig.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiscordZig.AutoSize = true;
            this.lblDiscordZig.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.lblDiscordZig.Name = "lblDiscordZig";
            this.lblDiscordZig.Text = "AoW 1 (Ziggurat)";
            //
            // linkDiscordZig
            //
            this.linkDiscordZig.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.linkDiscordZig.AutoSize = true;
            this.linkDiscordZig.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.linkDiscordZig.Name = "linkDiscordZig";
            this.linkDiscordZig.TabStop = true;
            this.linkDiscordZig.Tag = "https://discord.gg/UwnYdGwRrT";
            this.linkDiscordZig.Text = "discord.gg/UwnYdGwRrT";
            //
            // lblDiscordAow1
            //
            this.lblDiscordAow1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiscordAow1.AutoSize = true;
            this.lblDiscordAow1.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.lblDiscordAow1.Name = "lblDiscordAow1";
            this.lblDiscordAow1.Text = "AoW 1";
            //
            // linkDiscordAow1
            //
            this.linkDiscordAow1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.linkDiscordAow1.AutoSize = true;
            this.linkDiscordAow1.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.linkDiscordAow1.Name = "linkDiscordAow1";
            this.linkDiscordAow1.TabStop = true;
            this.linkDiscordAow1.Tag = "https://discord.gg/5kNCVaHNf5";
            this.linkDiscordAow1.Text = "discord.gg/5kNCVaHNf5";
            //
            // lblDiscordAowx
            //
            this.lblDiscordAowx.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiscordAowx.AutoSize = true;
            this.lblDiscordAowx.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.lblDiscordAowx.Name = "lblDiscordAowx";
            this.lblDiscordAowx.Text = "AoW 1 (AoWx)";
            //
            // linkDiscordAowx
            //
            this.linkDiscordAowx.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.linkDiscordAowx.AutoSize = true;
            this.linkDiscordAowx.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.linkDiscordAowx.Name = "linkDiscordAowx";
            this.linkDiscordAowx.TabStop = true;
            this.linkDiscordAowx.Tag = "https://discord.gg/a9je8DK7az";
            this.linkDiscordAowx.Text = "discord.gg/a9je8DK7az";
            //
            // lblDiscordAow2
            //
            this.lblDiscordAow2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiscordAow2.AutoSize = true;
            this.lblDiscordAow2.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.lblDiscordAow2.Name = "lblDiscordAow2";
            this.lblDiscordAow2.Text = "AoW 2";
            //
            // linkDiscordAow2
            //
            this.linkDiscordAow2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.linkDiscordAow2.AutoSize = true;
            this.linkDiscordAow2.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.linkDiscordAow2.Name = "linkDiscordAow2";
            this.linkDiscordAow2.TabStop = true;
            this.linkDiscordAow2.Tag = "https://discord.gg/s8MDNS3ERD";
            this.linkDiscordAow2.Text = "discord.gg/s8MDNS3ERD";
            //
            // groupBoxSupport
            //
            this.groupBoxSupport.Controls.Add(this.flowSupport);
            this.groupBoxSupport.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxSupport.Location = new System.Drawing.Point(0, 313);
            this.groupBoxSupport.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxSupport.Name = "groupBoxSupport";
            this.groupBoxSupport.Padding = new System.Windows.Forms.Padding(8, 3, 8, 8);
            this.groupBoxSupport.Size = new System.Drawing.Size(514, 60);
            this.groupBoxSupport.TabIndex = 1;
            this.groupBoxSupport.TabStop = false;
            this.groupBoxSupport.Text = "Support";
            //
            // flowSupport
            //
            this.flowSupport.AutoSize = true;
            this.flowSupport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSupport.Controls.Add(this.cmdQuickStart);
            this.flowSupport.Controls.Add(this.cmdManual);
            this.flowSupport.Controls.Add(this.cmdCheckUpdates);
            this.flowSupport.Controls.Add(this.cmdLogFolder);
            this.flowSupport.Controls.Add(this.cmdReportBug);
            this.flowSupport.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowSupport.Location = new System.Drawing.Point(8, 16);
            this.flowSupport.Name = "flowSupport";
            this.flowSupport.Size = new System.Drawing.Size(498, 34);
            this.flowSupport.TabIndex = 0;
            //
            // cmdQuickStart
            //
            this.cmdQuickStart.AutoSize = true;
            this.cmdQuickStart.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.cmdQuickStart.Name = "cmdQuickStart";
            this.cmdQuickStart.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.cmdQuickStart.Size = new System.Drawing.Size(110, 26);
            this.cmdQuickStart.TabIndex = 3;
            this.cmdQuickStart.Text = "Quick start guide";
            this.cmdQuickStart.UseVisualStyleBackColor = true;
            //
            // cmdManual
            //
            this.cmdManual.AutoSize = true;
            this.cmdManual.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.cmdManual.Name = "cmdManual";
            this.cmdManual.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.cmdManual.Size = new System.Drawing.Size(110, 26);
            this.cmdManual.TabIndex = 4;
            this.cmdManual.Text = "Manual";
            this.cmdManual.UseVisualStyleBackColor = true;
            //
            // cmdCheckUpdates
            //
            this.cmdCheckUpdates.AutoSize = true;
            this.cmdCheckUpdates.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.cmdCheckUpdates.Name = "cmdCheckUpdates";
            this.cmdCheckUpdates.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.cmdCheckUpdates.Size = new System.Drawing.Size(120, 26);
            this.cmdCheckUpdates.TabIndex = 0;
            this.cmdCheckUpdates.Text = "Check for updates";
            this.cmdCheckUpdates.UseVisualStyleBackColor = true;
            //
            // cmdLogFolder
            //
            this.cmdLogFolder.AutoSize = true;
            this.cmdLogFolder.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.cmdLogFolder.Name = "cmdLogFolder";
            this.cmdLogFolder.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.cmdLogFolder.Size = new System.Drawing.Size(110, 26);
            this.cmdLogFolder.TabIndex = 1;
            this.cmdLogFolder.Text = "Open log folder";
            this.cmdLogFolder.UseVisualStyleBackColor = true;
            //
            // cmdReportBug
            //
            this.cmdReportBug.AutoSize = true;
            this.cmdReportBug.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.cmdReportBug.Name = "cmdReportBug";
            this.cmdReportBug.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.cmdReportBug.Size = new System.Drawing.Size(110, 26);
            this.cmdReportBug.TabIndex = 2;
            this.cmdReportBug.Text = "Report a bug...";
            this.cmdReportBug.UseVisualStyleBackColor = true;
            this.panelTitle.Controls.Add(this.lblVersion);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(5, 5);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(504, 40);
            this.panelTitle.TabIndex = 13;
            // 
            // lblVersion
            // 
            this.lblVersion.BackColor = System.Drawing.SystemColors.Highlight;
            this.lblVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersion.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lblVersion.Location = new System.Drawing.Point(0, 0);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblVersion.Size = new System.Drawing.Size(464, 40);
            this.lblVersion.TabIndex = 10;
            this.lblVersion.Text = "Age of Wonders Email Wrapper [{0}]";
            //
            // lblTrans11
            // 
            this.lblTrans11.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrans11.Location = new System.Drawing.Point(3, 286);
            this.lblTrans11.Name = "lblTrans11";
            this.lblTrans11.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblTrans11.Size = new System.Drawing.Size(479, 30);
            this.lblTrans11.TabIndex = 38;
            this.lblTrans11.Text = "Svenska; Potato head";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 645);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelBottom);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Main";
            this.Text = "Age of Wonders Email Wrapper";
            this.panelBottom.ResumeLayout(false);
            this.panelLocalMessageStore.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.tabControlMain.ResumeLayout(false);
            this.tabAccounts.ResumeLayout(false);
            this.tabActivity.ResumeLayout(false);
            this.tabAliases.ResumeLayout(false);
            this.tabGames.ResumeLayout(false);
            this.tabPreferences.ResumeLayout(false);
            this.tabAbout.ResumeLayout(false);
            this.panelAbout.ResumeLayout(false);
            this.groupDedication.ResumeLayout(false);
            this.groupDedication.PerformLayout();
            this.tableDedication.ResumeLayout(false);
            this.tableDedication.PerformLayout();
            this.tableDiscordIntro.ResumeLayout(false);
            this.tableDiscordIntro.PerformLayout();
            this.groupDiscord.ResumeLayout(false);
            this.groupDiscord.PerformLayout();
            this.tableDiscord.ResumeLayout(false);
            this.tableDiscord.PerformLayout();
            this.groupBoxSupport.ResumeLayout(false);
            this.groupBoxSupport.PerformLayout();
            this.flowSupport.ResumeLayout(false);
            this.flowSupport.PerformLayout();
            this.panelCredits.ResumeLayout(false);
            this.groupCodeContributors.ResumeLayout(false);
            this.groupTranslators.ResumeLayout(false);
            this.groupBetaTesters.ResumeLayout(false);
            this.groupAuthors.ResumeLayout(false);
            this.panelTitle.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.ImageList imageListIcons;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelMain;
        private AowEmailWrapper.Controls.ThemedTabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPreferences;
        private System.Windows.Forms.TabPage tabGames;
        private AowEmailWrapper.Controls.GamesConfig gamesConfig;
        private AowEmailWrapper.Controls.PreferencesConfig preferencesConfig;
        private System.Windows.Forms.TabPage tabAbout;
        private System.Windows.Forms.TabPage tabAccounts;
        private AowEmailWrapper.Controls.AccountsConfig accountsConfig;
        private System.Windows.Forms.TabPage tabActivity;
        private AowEmailWrapper.Controls.ActivityListView activityListView;
        private System.Windows.Forms.TabPage tabAliases;
        private AowEmailWrapper.Controls.AliasesConfig aliasesConfig;
        private System.Windows.Forms.Panel panelAbout;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Panel panelLocalMessageStore;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Button cmdMessageStore;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.GroupBox groupDedication;
        private System.Windows.Forms.Label lblDedication;
        private System.Windows.Forms.Label lblDedicationQuote;
        private System.Windows.Forms.Label lblDedicationBy;
        private System.Windows.Forms.TableLayoutPanel tableDedication;
        private System.Windows.Forms.TableLayoutPanel tableDiscordIntro;
        private System.Windows.Forms.GroupBox groupDiscord;
        private System.Windows.Forms.Label lblDiscordIntro;
        private System.Windows.Forms.TableLayoutPanel tableDiscord;
        private System.Windows.Forms.Label lblDiscordZig;
        private System.Windows.Forms.LinkLabel linkDiscordZig;
        private System.Windows.Forms.Label lblDiscordAow1;
        private System.Windows.Forms.LinkLabel linkDiscordAow1;
        private System.Windows.Forms.Label lblDiscordAowx;
        private System.Windows.Forms.LinkLabel linkDiscordAowx;
        private System.Windows.Forms.Label lblDiscordAow2;
        private System.Windows.Forms.LinkLabel linkDiscordAow2;
        private System.Windows.Forms.GroupBox groupBoxSupport;
        private System.Windows.Forms.FlowLayoutPanel flowSupport;
        private System.Windows.Forms.Button cmdQuickStart;
        private System.Windows.Forms.Button cmdManual;
        private System.Windows.Forms.Button cmdCheckUpdates;
        private System.Windows.Forms.Button cmdLogFolder;
        private System.Windows.Forms.Button cmdReportBug;
        private System.Windows.Forms.Panel panelCredits;
        private System.Windows.Forms.GroupBox groupBetaTesters;
        private System.Windows.Forms.Label lblTester10;
        private System.Windows.Forms.Label lblTester9;
        private System.Windows.Forms.Label lblTester8;
        private System.Windows.Forms.Label lblTester7;
        private System.Windows.Forms.Label lblTester6;
        private System.Windows.Forms.Label lblTester5;
        private System.Windows.Forms.Label lblTester4;
        private System.Windows.Forms.Label lblTester3;
        private System.Windows.Forms.Label lblTester2;
        private System.Windows.Forms.Label lblTester1;
        private System.Windows.Forms.GroupBox groupAuthors;
        private System.Windows.Forms.Label lblAuthor2;
        private System.Windows.Forms.Label lblAuthor3;
        private System.Windows.Forms.Label lblAuthor1;
        private System.Windows.Forms.GroupBox groupCodeContributors;
        private System.Windows.Forms.GroupBox groupTranslators;
        private System.Windows.Forms.Label lblTrans4;
        private System.Windows.Forms.Label lblTrans3;
        private System.Windows.Forms.Label lblTrans2;
        private System.Windows.Forms.Label lblTrans1;
        private System.Windows.Forms.Label lblTrans8;
        private System.Windows.Forms.Label lblTrans7;
        private System.Windows.Forms.Label lblTrans6;
        private System.Windows.Forms.Label lblTrans5;
        private System.Windows.Forms.Label lblCodeCon1;
        private System.Windows.Forms.Label lblTrans10;
        private System.Windows.Forms.Label lblCodeCon2;
        private System.Windows.Forms.Label lblCodeCon5;
        private System.Windows.Forms.Label lblCodeCon6;
        private System.Windows.Forms.Label lblCodeCon4;
        private System.Windows.Forms.Label lblCodeCon3;
        private System.Windows.Forms.Label lblTrans11;
    }
}

