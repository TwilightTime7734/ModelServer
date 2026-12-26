namespace WorkStationC_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _serverStatusTimer.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            mainLayout = new TableLayoutPanel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            mainSplit = new SplitContainer();
            tabMain = new TabControl();
            tabWorkstation = new TabPage();
            workstationLayout = new TableLayoutPanel();
            lblWorkstationHeading = new Label();
            modelRootLayout = new TableLayoutPanel();
            lblWorkstationTarget = new Label();
            txtServerStatus = new TextBox();
            lblKvCacheSize = new Label();
            cboKvCacheSize = new ComboBox();
            lblKvCachePrecision = new Label();
            cboKvCachePrecision = new ComboBox();
            lblServerStatus = new Label();
            lblModelRoot = new Label();
            txtModelRoot = new TextBox();
            btnBrowseModelRoot = new Button();
            splitContainer1 = new SplitContainer();
            cboWorkstationTarget = new ComboBox();
            btnCheckWorkstation = new Button();
            lblWorkstationMultiTarget = new Label();
            cboWorkstationMultiTarget = new ComboBox();
            lblModelCapabilities = new Label();
            txtModelCapabilities = new TextBox();
            btnConnectServer = new Button();
            modelPortLayout = new TableLayoutPanel();
            model8000 = new TextBox();
            address8000 = new TextBox();
            status8000 = new Label();
            select8000 = new Button();
            size8000 = new Label();
            load8000 = new Button();
            unload8000 = new Button();
            model8020 = new TextBox();
            address8020 = new TextBox();
            status8020 = new Label();
            select8020 = new Button();
            size8020 = new Label();
            load8020 = new Button();
            unload8020 = new Button();
            model8040 = new TextBox();
            address8040 = new TextBox();
            status8040 = new Label();
            select8040 = new Button();
            size8040 = new Label();
            load8040 = new Button();
            unload8040 = new Button();
            model8060 = new TextBox();
            address8060 = new TextBox();
            status8060 = new Label();
            select8060 = new Button();
            size8060 = new Label();
            load8060 = new Button();
            unload8060 = new Button();
            tabDownloads = new TabPage();
            modelsScroll = new Panel();
            modelsLayout = new Panel();
            lblDownloadUrl = new Label();
            txtDownloadUrl = new TextBox();
            btnFindDownloadAddress = new Button();
            btnDownload = new Button();
            btnPullFromDownloads = new Button();
            progressDownload = new ProgressBar();
            lblDownloadStatus = new Label();
            tabOvmsPull = new TabPage();
            ovmsPullLayout = new Panel();
            lblOvmsPullHeading = new Label();
            lblOvmsSourceFormat = new Label();
            cboOvmsSourceFormat = new ComboBox();
            lblOvmsTask = new Label();
            cboOvmsTask = new ComboBox();
            lblOvmsPipelineType = new Label();
            cboOvmsPipelineType = new ComboBox();
            lblOvmsWeightFormat = new Label();
            cboOvmsWeightFormat = new ComboBox();
            lblOvmsSourceModel = new Label();
            cboOvmsSourceModel = new ComboBox();
            lblOvmsGgufFilename = new Label();
            txtOvmsGgufFilename = new TextBox();
            lblOvmsModelRepository = new Label();
            txtOvmsModelRepository = new TextBox();
            lblOvmsLogPath = new Label();
            txtOvmsLogPath = new TextBox();
            chkOvmsOverwrite = new CheckBox();
            chkOvmsDebug = new CheckBox();
            btnCheckOvmsVersions = new Button();
            btnPreviewOvmsPull = new Button();
            btnRunOvmsPull = new Button();
            lblOvmsPullStatus = new Label();
            tabSetting = new TabPage();
            settingLayout = new Panel();
            lblSettingHeading = new Label();
            lblOvmsExecutable = new Label();
            txtOvmsExecutable = new TextBox();
            btnBrowseOvmsExecutable = new Button();
            lblOvmsPythonPath = new Label();
            txtOvmsPythonPath = new TextBox();
            btnBrowseOvmsPythonPath = new Button();
            lblOvmsExportToolsPath = new Label();
            txtOvmsExportToolsPath = new TextBox();
            btnBrowseOvmsExportToolsPath = new Button();
            lblWebSearchKey = new Label();
            txtWebSearchKey = new TextBox();
            btnBrowseWebSearchKey = new Button();
            btnCreateWebSearchKey = new Button();
            tabChat = new TabPage();
            chatLayout = new TableLayoutPanel();
            lblChatModel = new Label();
            cboChatModel = new ComboBox();
            btnChatRefresh = new Button();
            btnChatNew = new Button();
            txtChatTranscript = new RichTextBox();
            lblChatImages = new Label();
            chkChatTools = new CheckBox();
            lblChatFolder = new Label();
            btnChatFolder = new Button();
            btnChatFolderClear = new Button();
            chkChatRunCommands = new CheckBox();
            chkChatImageGeneration = new CheckBox();
            txtChatInput = new TextBox();
            btnChatAttach = new Button();
            btnChatSend = new Button();
            lblChatSpeed = new Label();
            outputLayout = new TableLayoutPanel();
            grpOutput = new GroupBox();
            outputContentLayout = new TableLayoutPanel();
            lblOutputInfo = new Label();
            txtOutput = new RichTextBox();
            outputButtons = new TableLayoutPanel();
            btnClearOutput = new Button();
            activityLayout = new TableLayoutPanel();
            lblActivityStatus = new Label();
            progressActivity = new ProgressBar();
            btnCancelActivity = new Button();
            btnHelp = new Button();
            mainLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mainSplit).BeginInit();
            mainSplit.Panel1.SuspendLayout();
            mainSplit.Panel2.SuspendLayout();
            mainSplit.SuspendLayout();
            tabMain.SuspendLayout();
            tabWorkstation.SuspendLayout();
            workstationLayout.SuspendLayout();
            modelRootLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            modelPortLayout.SuspendLayout();
            tabDownloads.SuspendLayout();
            modelsScroll.SuspendLayout();
            modelsLayout.SuspendLayout();
            tabOvmsPull.SuspendLayout();
            ovmsPullLayout.SuspendLayout();
            tabSetting.SuspendLayout();
            settingLayout.SuspendLayout();
            tabChat.SuspendLayout();
            chatLayout.SuspendLayout();
            outputLayout.SuspendLayout();
            grpOutput.SuspendLayout();
            outputContentLayout.SuspendLayout();
            outputButtons.SuspendLayout();
            activityLayout.SuspendLayout();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(lblTitle, 0, 0);
            mainLayout.Controls.Add(lblSubtitle, 0, 1);
            mainLayout.Controls.Add(mainSplit, 0, 2);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(12, 10, 12, 12);
            mainLayout.RowCount = 3;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Size = new Size(1103, 853);
            mainLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(160, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ModelStation";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = SystemColors.GrayText;
            lblSubtitle.Location = new Point(15, 44);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(341, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Download models, serve them with OVMS, and chat with them.";
            // 
            // mainSplit
            // 
            mainSplit.BorderStyle = BorderStyle.FixedSingle;
            mainSplit.Dock = DockStyle.Fill;
            mainSplit.FixedPanel = FixedPanel.Panel2;
            mainSplit.Location = new Point(15, 75);
            mainSplit.Name = "mainSplit";
            mainSplit.Orientation = Orientation.Horizontal;
            // 
            // mainSplit.Panel1
            // 
            mainSplit.Panel1.Controls.Add(tabMain);
            // 
            // mainSplit.Panel2
            // 
            mainSplit.Panel2.Controls.Add(outputLayout);
            mainSplit.Panel2MinSize = 120;
            mainSplit.Size = new Size(1073, 763);
            mainSplit.SplitterDistance = 340;
            mainSplit.SplitterWidth = 12;
            mainSplit.TabIndex = 2;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabWorkstation);
            tabMain.Controls.Add(tabDownloads);
            tabMain.Controls.Add(tabOvmsPull);
            tabMain.Controls.Add(tabSetting);
            tabMain.Controls.Add(tabChat);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1071, 338);
            tabMain.TabIndex = 0;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            // 
            // tabWorkstation
            // 
            tabWorkstation.AutoScroll = true;
            tabWorkstation.Controls.Add(workstationLayout);
            tabWorkstation.Location = new Point(4, 32);
            tabWorkstation.Name = "tabWorkstation";
            tabWorkstation.Padding = new Padding(12, 12, 12, 6);
            tabWorkstation.Size = new Size(1063, 302);
            tabWorkstation.TabIndex = 0;
            tabWorkstation.Text = "Workstation";
            // 
            // workstationLayout
            // 
            workstationLayout.AutoSize = true;
            workstationLayout.ColumnCount = 1;
            workstationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            workstationLayout.Controls.Add(lblWorkstationHeading, 0, 0);
            workstationLayout.Controls.Add(modelRootLayout, 0, 1);
            workstationLayout.Dock = DockStyle.Top;
            workstationLayout.Location = new Point(12, 12);
            workstationLayout.Name = "workstationLayout";
            workstationLayout.RowCount = 2;
            workstationLayout.RowStyles.Add(new RowStyle());
            workstationLayout.RowStyles.Add(new RowStyle());
            workstationLayout.Size = new Size(1022, 439);
            workstationLayout.TabIndex = 0;
            // 
            // lblWorkstationHeading
            // 
            lblWorkstationHeading.AutoSize = true;
            lblWorkstationHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblWorkstationHeading.Location = new Point(3, 0);
            lblWorkstationHeading.Name = "lblWorkstationHeading";
            lblWorkstationHeading.Size = new Size(185, 20);
            lblWorkstationHeading.TabIndex = 0;
            lblWorkstationHeading.Text = "Serve models with OVMS";
            // 
            // modelRootLayout
            // 
            modelRootLayout.AutoSize = true;
            modelRootLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            modelRootLayout.ColumnCount = 7;
            modelRootLayout.ColumnStyles.Add(new ColumnStyle());
            modelRootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            modelRootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            modelRootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            modelRootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            modelRootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            modelRootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 141F));
            modelRootLayout.Controls.Add(lblWorkstationTarget, 0, 2);
            modelRootLayout.Controls.Add(txtServerStatus, 1, 6);
            modelRootLayout.Controls.Add(lblKvCacheSize, 2, 6);
            modelRootLayout.Controls.Add(cboKvCacheSize, 3, 6);
            modelRootLayout.Controls.Add(lblKvCachePrecision, 4, 6);
            modelRootLayout.Controls.Add(cboKvCachePrecision, 5, 6);
            modelRootLayout.Controls.Add(lblServerStatus, 0, 6);
            modelRootLayout.Controls.Add(lblModelRoot, 0, 0);
            modelRootLayout.Controls.Add(txtModelRoot, 1, 0);
            modelRootLayout.Controls.Add(btnBrowseModelRoot, 2, 0);
            modelRootLayout.Controls.Add(splitContainer1, 1, 2);
            modelRootLayout.Controls.Add(lblWorkstationMultiTarget, 0, 3);
            modelRootLayout.Controls.Add(cboWorkstationMultiTarget, 1, 3);
            modelRootLayout.Controls.Add(lblModelCapabilities, 0, 4);
            modelRootLayout.Controls.Add(txtModelCapabilities, 1, 4);
            modelRootLayout.Controls.Add(btnConnectServer, 6, 6);
            modelRootLayout.Controls.Add(modelPortLayout, 0, 7);
            modelRootLayout.Dock = DockStyle.Top;
            modelRootLayout.Location = new Point(3, 23);
            modelRootLayout.Name = "modelRootLayout";
            modelRootLayout.RowCount = 8;
            modelRootLayout.RowStyles.Add(new RowStyle());
            modelRootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            modelRootLayout.RowStyles.Add(new RowStyle());
            modelRootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            modelRootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            modelRootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            modelRootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            modelRootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            modelRootLayout.Size = new Size(1016, 413);
            modelRootLayout.TabIndex = 1;
            // 
            // lblWorkstationTarget
            // 
            lblWorkstationTarget.AutoSize = true;
            lblWorkstationTarget.Dock = DockStyle.Fill;
            lblWorkstationTarget.Location = new Point(3, 48);
            lblWorkstationTarget.Margin = new Padding(3, 8, 3, 0);
            lblWorkstationTarget.Name = "lblWorkstationTarget";
            lblWorkstationTarget.Size = new Size(124, 33);
            lblWorkstationTarget.TabIndex = 1;
            lblWorkstationTarget.Text = "Model target:";
            lblWorkstationTarget.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtServerStatus
            // 
            txtServerStatus.Anchor = AnchorStyles.Left;
            txtServerStatus.Location = new Point(133, 192);
            txtServerStatus.Name = "txtServerStatus";
            txtServerStatus.ReadOnly = true;
            txtServerStatus.Size = new Size(287, 25);
            txtServerStatus.TabIndex = 29;
            txtServerStatus.Text = "Stopped";
            // 
            // lblKvCacheSize
            // 
            lblKvCacheSize.AutoSize = true;
            lblKvCacheSize.Dock = DockStyle.Fill;
            lblKvCacheSize.Location = new Point(426, 187);
            lblKvCacheSize.Name = "lblKvCacheSize";
            lblKvCacheSize.Size = new Size(66, 36);
            lblKvCacheSize.TabIndex = 30;
            lblKvCacheSize.Text = "KV size:";
            lblKvCacheSize.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboKvCacheSize
            // 
            cboKvCacheSize.Dock = DockStyle.Fill;
            cboKvCacheSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKvCacheSize.Location = new Point(498, 190);
            cboKvCacheSize.Name = "cboKvCacheSize";
            cboKvCacheSize.Size = new Size(184, 25);
            cboKvCacheSize.TabIndex = 30;
            // 
            // lblKvCachePrecision
            // 
            lblKvCachePrecision.AutoSize = true;
            lblKvCachePrecision.Dock = DockStyle.Fill;
            lblKvCachePrecision.Location = new Point(688, 187);
            lblKvCachePrecision.Name = "lblKvCachePrecision";
            lblKvCachePrecision.Size = new Size(94, 36);
            lblKvCachePrecision.TabIndex = 31;
            lblKvCachePrecision.Text = "KV precision:";
            lblKvCachePrecision.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboKvCachePrecision
            // 
            cboKvCachePrecision.Dock = DockStyle.Fill;
            cboKvCachePrecision.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKvCachePrecision.Location = new Point(788, 190);
            cboKvCachePrecision.Name = "cboKvCachePrecision";
            cboKvCachePrecision.Size = new Size(84, 25);
            cboKvCachePrecision.TabIndex = 31;
            // 
            // lblServerStatus
            // 
            lblServerStatus.AutoSize = true;
            lblServerStatus.Dock = DockStyle.Fill;
            lblServerStatus.Location = new Point(3, 187);
            lblServerStatus.Name = "lblServerStatus";
            lblServerStatus.Size = new Size(124, 36);
            lblServerStatus.TabIndex = 28;
            lblServerStatus.Text = "Status:";
            lblServerStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblModelRoot
            // 
            lblModelRoot.AutoSize = true;
            lblModelRoot.Dock = DockStyle.Fill;
            lblModelRoot.Location = new Point(3, 0);
            lblModelRoot.Name = "lblModelRoot";
            lblModelRoot.Size = new Size(124, 40);
            lblModelRoot.TabIndex = 0;
            lblModelRoot.Text = "Main model folder:";
            lblModelRoot.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtModelRoot
            // 
            txtModelRoot.Dock = DockStyle.Fill;
            txtModelRoot.Location = new Point(133, 3);
            txtModelRoot.Name = "txtModelRoot";
            txtModelRoot.Size = new Size(287, 25);
            txtModelRoot.TabIndex = 1;
            txtModelRoot.KeyDown += txtModelRoot_KeyDown;
            txtModelRoot.Leave += txtModelRoot_Leave;
            // 
            // btnBrowseModelRoot
            // 
            modelRootLayout.SetColumnSpan(btnBrowseModelRoot, 3);
            btnBrowseModelRoot.Dock = DockStyle.Fill;
            btnBrowseModelRoot.Location = new Point(426, 2);
            btnBrowseModelRoot.Margin = new Padding(3, 2, 3, 2);
            btnBrowseModelRoot.Name = "btnBrowseModelRoot";
            btnBrowseModelRoot.Size = new Size(356, 36);
            btnBrowseModelRoot.TabIndex = 2;
            btnBrowseModelRoot.Text = "Browse...";
            btnBrowseModelRoot.Click += btnBrowseModelRoot_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(133, 43);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(cboWorkstationTarget);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnCheckWorkstation);
            splitContainer1.Size = new Size(287, 35);
            splitContainer1.SplitterDistance = 136;
            splitContainer1.TabIndex = 16;
            // 
            // cboWorkstationTarget
            // 
            cboWorkstationTarget.Dock = DockStyle.Fill;
            cboWorkstationTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWorkstationTarget.Location = new Point(0, 0);
            cboWorkstationTarget.Margin = new Padding(3, 5, 3, 0);
            cboWorkstationTarget.Name = "cboWorkstationTarget";
            cboWorkstationTarget.Size = new Size(136, 25);
            cboWorkstationTarget.TabIndex = 2;
            cboWorkstationTarget.SelectedIndexChanged += cboWorkstationTarget_SelectedIndexChanged;
            // 
            // btnCheckWorkstation
            // 
            btnCheckWorkstation.Dock = DockStyle.Fill;
            btnCheckWorkstation.Location = new Point(0, 0);
            btnCheckWorkstation.Margin = new Padding(3, 1, 3, 1);
            btnCheckWorkstation.Name = "btnCheckWorkstation";
            btnCheckWorkstation.Size = new Size(147, 35);
            btnCheckWorkstation.TabIndex = 0;
            btnCheckWorkstation.Text = "Check Workstation";
            btnCheckWorkstation.Click += btnCheckWorkstation_Click;
            // 
            // lblWorkstationMultiTarget
            // 
            lblWorkstationMultiTarget.AutoSize = true;
            lblWorkstationMultiTarget.Dock = DockStyle.Fill;
            lblWorkstationMultiTarget.Location = new Point(3, 89);
            lblWorkstationMultiTarget.Margin = new Padding(3, 8, 3, 0);
            lblWorkstationMultiTarget.Name = "lblWorkstationMultiTarget";
            lblWorkstationMultiTarget.Size = new Size(124, 28);
            lblWorkstationMultiTarget.TabIndex = 31;
            lblWorkstationMultiTarget.Text = "Multi devices:";
            lblWorkstationMultiTarget.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboWorkstationMultiTarget
            // 
            modelRootLayout.SetColumnSpan(cboWorkstationMultiTarget, 3);
            cboWorkstationMultiTarget.Dock = DockStyle.Fill;
            cboWorkstationMultiTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWorkstationMultiTarget.Enabled = false;
            cboWorkstationMultiTarget.Location = new Point(133, 84);
            cboWorkstationMultiTarget.Name = "cboWorkstationMultiTarget";
            cboWorkstationMultiTarget.Size = new Size(549, 25);
            cboWorkstationMultiTarget.TabIndex = 32;
            // 
            // lblModelCapabilities
            // 
            lblModelCapabilities.AutoSize = true;
            lblModelCapabilities.Dock = DockStyle.Fill;
            lblModelCapabilities.Location = new Point(3, 125);
            lblModelCapabilities.Margin = new Padding(3, 8, 3, 0);
            lblModelCapabilities.Name = "lblModelCapabilities";
            lblModelCapabilities.Size = new Size(124, 62);
            lblModelCapabilities.TabIndex = 17;
            lblModelCapabilities.Text = "Loaded model:";
            lblModelCapabilities.TextAlign = ContentAlignment.TopRight;
            // 
            // txtModelCapabilities
            // 
            modelRootLayout.SetColumnSpan(txtModelCapabilities, 3);
            txtModelCapabilities.Dock = DockStyle.Fill;
            txtModelCapabilities.Location = new Point(133, 120);
            txtModelCapabilities.Multiline = true;
            txtModelCapabilities.Name = "txtModelCapabilities";
            txtModelCapabilities.ReadOnly = true;
            txtModelCapabilities.ScrollBars = ScrollBars.Vertical;
            txtModelCapabilities.Size = new Size(549, 64);
            txtModelCapabilities.TabIndex = 18;
            txtModelCapabilities.Text = "No model loaded by this app.";
            // 
            // btnConnectServer
            // 
            btnConnectServer.Dock = DockStyle.Fill;
            btnConnectServer.Location = new Point(878, 190);
            btnConnectServer.Name = "btnConnectServer";
            btnConnectServer.Size = new Size(135, 30);
            btnConnectServer.TabIndex = 27;
            btnConnectServer.Text = "Connect";
            btnConnectServer.Click += btnConnectServer_Click;
            // 
            // modelPortLayout
            // 
            modelPortLayout.ColumnCount = 7;
            modelRootLayout.SetColumnSpan(modelPortLayout, 7);
            modelPortLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53.1782951F));
            modelPortLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31.472868F));
            modelPortLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.3488369F));
            modelPortLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            modelPortLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            modelPortLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            modelPortLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            modelPortLayout.Controls.Add(model8000, 0, 0);
            modelPortLayout.Controls.Add(address8000, 1, 0);
            modelPortLayout.Controls.Add(status8000, 2, 0);
            modelPortLayout.Controls.Add(select8000, 3, 0);
            modelPortLayout.Controls.Add(size8000, 4, 0);
            modelPortLayout.Controls.Add(load8000, 5, 0);
            modelPortLayout.Controls.Add(unload8000, 6, 0);
            modelPortLayout.Controls.Add(model8020, 0, 1);
            modelPortLayout.Controls.Add(address8020, 1, 1);
            modelPortLayout.Controls.Add(status8020, 2, 1);
            modelPortLayout.Controls.Add(select8020, 3, 1);
            modelPortLayout.Controls.Add(size8020, 4, 1);
            modelPortLayout.Controls.Add(load8020, 5, 1);
            modelPortLayout.Controls.Add(unload8020, 6, 1);
            modelPortLayout.Controls.Add(model8040, 0, 2);
            modelPortLayout.Controls.Add(address8040, 1, 2);
            modelPortLayout.Controls.Add(status8040, 2, 2);
            modelPortLayout.Controls.Add(select8040, 3, 2);
            modelPortLayout.Controls.Add(size8040, 4, 2);
            modelPortLayout.Controls.Add(load8040, 5, 2);
            modelPortLayout.Controls.Add(unload8040, 6, 2);
            modelPortLayout.Controls.Add(model8060, 0, 3);
            modelPortLayout.Controls.Add(address8060, 1, 3);
            modelPortLayout.Controls.Add(status8060, 2, 3);
            modelPortLayout.Controls.Add(select8060, 3, 3);
            modelPortLayout.Controls.Add(size8060, 4, 3);
            modelPortLayout.Controls.Add(load8060, 5, 3);
            modelPortLayout.Controls.Add(unload8060, 6, 3);
            modelPortLayout.Dock = DockStyle.Fill;
            modelPortLayout.Location = new Point(3, 226);
            modelPortLayout.Name = "modelPortLayout";
            modelPortLayout.RowCount = 4;
            modelPortLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            modelPortLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            modelPortLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            modelPortLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            modelPortLayout.Size = new Size(1010, 184);
            modelPortLayout.TabIndex = 33;
            // 
            // model8000
            // 
            model8000.Dock = DockStyle.Fill;
            model8000.Location = new Point(3, 3);
            model8000.Name = "model8000";
            model8000.PlaceholderText = "Model folder";
            model8000.Size = new Size(365, 25);
            model8000.TabIndex = 0;
            // 
            // address8000
            // 
            address8000.Dock = DockStyle.Fill;
            address8000.Location = new Point(374, 3);
            address8000.Name = "address8000";
            address8000.PlaceholderText = "http://host:port";
            address8000.Size = new Size(213, 25);
            address8000.TabIndex = 1;
            address8000.Text = "http://localhost:8000";
            // 
            // status8000
            // 
            status8000.AutoEllipsis = true;
            status8000.Dock = DockStyle.Fill;
            status8000.Location = new Point(593, 0);
            status8000.Name = "status8000";
            status8000.Size = new Size(101, 46);
            status8000.TabIndex = 2;
            status8000.Text = "Stopped";
            status8000.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // select8000
            // 
            select8000.Dock = DockStyle.Fill;
            select8000.Location = new Point(700, 3);
            select8000.Name = "select8000";
            select8000.Size = new Size(70, 40);
            select8000.TabIndex = 2;
            select8000.Text = "Select";
            // 
            // size8000
            // 
            size8000.AutoEllipsis = true;
            size8000.Dock = DockStyle.Fill;
            size8000.Location = new Point(776, 0);
            size8000.Name = "size8000";
            size8000.Size = new Size(74, 46);
            size8000.TabIndex = 3;
            size8000.Text = "—";
            size8000.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // load8000
            // 
            load8000.Dock = DockStyle.Fill;
            load8000.Location = new Point(856, 3);
            load8000.Name = "load8000";
            load8000.Size = new Size(72, 40);
            load8000.TabIndex = 3;
            load8000.Text = "Load";
            // 
            // unload8000
            // 
            unload8000.Dock = DockStyle.Fill;
            unload8000.Location = new Point(934, 3);
            unload8000.Name = "unload8000";
            unload8000.Size = new Size(73, 40);
            unload8000.TabIndex = 4;
            unload8000.Text = "Unload";
            // 
            // model8020
            // 
            model8020.Dock = DockStyle.Fill;
            model8020.Location = new Point(3, 49);
            model8020.Name = "model8020";
            model8020.PlaceholderText = "Model folder";
            model8020.Size = new Size(365, 25);
            model8020.TabIndex = 5;
            // 
            // address8020
            // 
            address8020.Dock = DockStyle.Fill;
            address8020.Location = new Point(374, 49);
            address8020.Name = "address8020";
            address8020.PlaceholderText = "http://host:port";
            address8020.Size = new Size(213, 25);
            address8020.TabIndex = 6;
            address8020.Text = "http://localhost:8020";
            // 
            // status8020
            // 
            status8020.AutoEllipsis = true;
            status8020.Dock = DockStyle.Fill;
            status8020.Location = new Point(593, 46);
            status8020.Name = "status8020";
            status8020.Size = new Size(101, 46);
            status8020.TabIndex = 7;
            status8020.Text = "Stopped";
            status8020.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // select8020
            // 
            select8020.Dock = DockStyle.Fill;
            select8020.Location = new Point(700, 49);
            select8020.Name = "select8020";
            select8020.Size = new Size(70, 40);
            select8020.TabIndex = 7;
            select8020.Text = "Select";
            // 
            // size8020
            // 
            size8020.AutoEllipsis = true;
            size8020.Dock = DockStyle.Fill;
            size8020.Location = new Point(776, 46);
            size8020.Name = "size8020";
            size8020.Size = new Size(74, 46);
            size8020.TabIndex = 8;
            size8020.Text = "—";
            size8020.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // load8020
            // 
            load8020.Dock = DockStyle.Fill;
            load8020.Location = new Point(856, 49);
            load8020.Name = "load8020";
            load8020.Size = new Size(72, 40);
            load8020.TabIndex = 8;
            load8020.Text = "Load";
            // 
            // unload8020
            // 
            unload8020.Dock = DockStyle.Fill;
            unload8020.Location = new Point(934, 49);
            unload8020.Name = "unload8020";
            unload8020.Size = new Size(73, 40);
            unload8020.TabIndex = 9;
            unload8020.Text = "Unload";
            // 
            // model8040
            // 
            model8040.Dock = DockStyle.Fill;
            model8040.Location = new Point(3, 95);
            model8040.Name = "model8040";
            model8040.PlaceholderText = "Model folder";
            model8040.Size = new Size(365, 25);
            model8040.TabIndex = 10;
            // 
            // address8040
            // 
            address8040.Dock = DockStyle.Fill;
            address8040.Location = new Point(374, 95);
            address8040.Name = "address8040";
            address8040.PlaceholderText = "http://host:port";
            address8040.Size = new Size(213, 25);
            address8040.TabIndex = 11;
            address8040.Text = "http://localhost:8040";
            // 
            // status8040
            // 
            status8040.AutoEllipsis = true;
            status8040.Dock = DockStyle.Fill;
            status8040.Location = new Point(593, 92);
            status8040.Name = "status8040";
            status8040.Size = new Size(101, 46);
            status8040.TabIndex = 12;
            status8040.Text = "Stopped";
            status8040.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // select8040
            // 
            select8040.Dock = DockStyle.Fill;
            select8040.Location = new Point(700, 95);
            select8040.Name = "select8040";
            select8040.Size = new Size(70, 40);
            select8040.TabIndex = 12;
            select8040.Text = "Select";
            // 
            // size8040
            // 
            size8040.AutoEllipsis = true;
            size8040.Dock = DockStyle.Fill;
            size8040.Location = new Point(776, 92);
            size8040.Name = "size8040";
            size8040.Size = new Size(74, 46);
            size8040.TabIndex = 13;
            size8040.Text = "—";
            size8040.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // load8040
            // 
            load8040.Dock = DockStyle.Fill;
            load8040.Location = new Point(856, 95);
            load8040.Name = "load8040";
            load8040.Size = new Size(72, 40);
            load8040.TabIndex = 13;
            load8040.Text = "Load";
            // 
            // unload8040
            // 
            unload8040.Dock = DockStyle.Fill;
            unload8040.Location = new Point(934, 95);
            unload8040.Name = "unload8040";
            unload8040.Size = new Size(73, 40);
            unload8040.TabIndex = 14;
            unload8040.Text = "Unload";
            // 
            // model8060
            // 
            model8060.Dock = DockStyle.Fill;
            model8060.Location = new Point(3, 141);
            model8060.Name = "model8060";
            model8060.PlaceholderText = "Model folder";
            model8060.Size = new Size(365, 25);
            model8060.TabIndex = 15;
            // 
            // address8060
            // 
            address8060.Dock = DockStyle.Fill;
            address8060.Location = new Point(374, 141);
            address8060.Name = "address8060";
            address8060.PlaceholderText = "http://host:port";
            address8060.Size = new Size(213, 25);
            address8060.TabIndex = 16;
            address8060.Text = "http://localhost:8060";
            // 
            // status8060
            // 
            status8060.AutoEllipsis = true;
            status8060.Dock = DockStyle.Fill;
            status8060.Location = new Point(593, 138);
            status8060.Name = "status8060";
            status8060.Size = new Size(101, 46);
            status8060.TabIndex = 17;
            status8060.Text = "Stopped";
            status8060.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // select8060
            // 
            select8060.Dock = DockStyle.Fill;
            select8060.Location = new Point(700, 141);
            select8060.Name = "select8060";
            select8060.Size = new Size(70, 40);
            select8060.TabIndex = 17;
            select8060.Text = "Select";
            // 
            // size8060
            // 
            size8060.AutoEllipsis = true;
            size8060.Dock = DockStyle.Fill;
            size8060.Location = new Point(776, 138);
            size8060.Name = "size8060";
            size8060.Size = new Size(74, 46);
            size8060.TabIndex = 18;
            size8060.Text = "—";
            size8060.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // load8060
            // 
            load8060.Dock = DockStyle.Fill;
            load8060.Location = new Point(856, 141);
            load8060.Name = "load8060";
            load8060.Size = new Size(72, 40);
            load8060.TabIndex = 18;
            load8060.Text = "Load";
            // 
            // unload8060
            // 
            unload8060.Dock = DockStyle.Fill;
            unload8060.Location = new Point(934, 141);
            unload8060.Name = "unload8060";
            unload8060.Size = new Size(73, 40);
            unload8060.TabIndex = 19;
            unload8060.Text = "Unload";
            // 
            // tabDownloads
            // 
            tabDownloads.Controls.Add(modelsScroll);
            tabDownloads.Location = new Point(4, 32);
            tabDownloads.Name = "tabDownloads";
            tabDownloads.Padding = new Padding(3);
            tabDownloads.Size = new Size(1063, 310);
            tabDownloads.TabIndex = 1;
            tabDownloads.Text = "Downloads";
            // 
            // modelsScroll
            // 
            modelsScroll.AutoScroll = true;
            modelsScroll.Controls.Add(modelsLayout);
            modelsScroll.Dock = DockStyle.Fill;
            modelsScroll.Location = new Point(3, 3);
            modelsScroll.Name = "modelsScroll";
            modelsScroll.Size = new Size(1057, 304);
            modelsScroll.TabIndex = 0;
            // 
            // modelsLayout
            // 
            modelsLayout.Controls.Add(lblDownloadUrl);
            modelsLayout.Controls.Add(txtDownloadUrl);
            modelsLayout.Controls.Add(btnFindDownloadAddress);
            modelsLayout.Controls.Add(btnDownload);
            modelsLayout.Controls.Add(btnPullFromDownloads);
            modelsLayout.Controls.Add(progressDownload);
            modelsLayout.Controls.Add(lblDownloadStatus);
            modelsLayout.Location = new Point(0, 3);
            modelsLayout.Name = "modelsLayout";
            modelsLayout.Padding = new Padding(10);
            modelsLayout.Size = new Size(1043, 156);
            modelsLayout.TabIndex = 0;
            // 
            // lblDownloadUrl
            // 
            lblDownloadUrl.Location = new Point(20, 25);
            lblDownloadUrl.Name = "lblDownloadUrl";
            lblDownloadUrl.Size = new Size(100, 25);
            lblDownloadUrl.TabIndex = 18;
            lblDownloadUrl.Text = "Web Address";
            lblDownloadUrl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtDownloadUrl
            // 
            txtDownloadUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDownloadUrl.Location = new Point(125, 25);
            txtDownloadUrl.Name = "txtDownloadUrl";
            txtDownloadUrl.Size = new Size(570, 25);
            txtDownloadUrl.TabIndex = 19;
            txtDownloadUrl.Text = "Qwen/Qwen2.5-VL-7B-Instruct";
            // 
            // btnFindDownloadAddress
            // 
            btnFindDownloadAddress.Location = new Point(705, 21);
            btnFindDownloadAddress.Name = "btnFindDownloadAddress";
            btnFindDownloadAddress.Size = new Size(105, 34);
            btnFindDownloadAddress.TabIndex = 14;
            btnFindDownloadAddress.Text = "Find";
            btnFindDownloadAddress.Click += btnFindDownloadAddress_Click;
            // 
            // btnDownload
            // 
            btnDownload.Location = new Point(820, 21);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(105, 34);
            btnDownload.TabIndex = 13;
            btnDownload.Text = "Download";
            btnDownload.Click += btnDownload_Click;
            // 
            // btnPullFromDownloads
            // 
            btnPullFromDownloads.Location = new Point(705, 66);
            btnPullFromDownloads.Name = "btnPullFromDownloads";
            btnPullFromDownloads.Size = new Size(220, 34);
            btnPullFromDownloads.TabIndex = 15;
            btnPullFromDownloads.Text = "Convert with OVMS Pull";
            btnPullFromDownloads.Click += btnPullFromDownloads_Click;
            // 
            // progressDownload
            // 
            progressDownload.Location = new Point(20, 78);
            progressDownload.Margin = new Padding(0, 7, 10, 0);
            progressDownload.Name = "progressDownload";
            progressDownload.Size = new Size(420, 18);
            progressDownload.TabIndex = 0;
            // 
            // lblDownloadStatus
            // 
            lblDownloadStatus.AutoEllipsis = true;
            lblDownloadStatus.Location = new Point(20, 107);
            lblDownloadStatus.Name = "lblDownloadStatus";
            lblDownloadStatus.Size = new Size(560, 28);
            lblDownloadStatus.TabIndex = 31;
            lblDownloadStatus.Text = "Paste a model or file address to begin.";
            lblDownloadStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabOvmsPull
            // 
            tabOvmsPull.Controls.Add(ovmsPullLayout);
            tabOvmsPull.Location = new Point(4, 32);
            tabOvmsPull.Name = "tabOvmsPull";
            tabOvmsPull.Padding = new Padding(12);
            tabOvmsPull.Size = new Size(1063, 310);
            tabOvmsPull.TabIndex = 2;
            tabOvmsPull.Text = "OVMS Pull";
            // 
            // ovmsPullLayout
            // 
            ovmsPullLayout.AutoScroll = true;
            ovmsPullLayout.Controls.Add(lblOvmsPullHeading);
            ovmsPullLayout.Controls.Add(lblOvmsSourceFormat);
            ovmsPullLayout.Controls.Add(cboOvmsSourceFormat);
            ovmsPullLayout.Controls.Add(lblOvmsTask);
            ovmsPullLayout.Controls.Add(cboOvmsTask);
            ovmsPullLayout.Controls.Add(lblOvmsPipelineType);
            ovmsPullLayout.Controls.Add(cboOvmsPipelineType);
            ovmsPullLayout.Controls.Add(lblOvmsWeightFormat);
            ovmsPullLayout.Controls.Add(cboOvmsWeightFormat);
            ovmsPullLayout.Controls.Add(lblOvmsSourceModel);
            ovmsPullLayout.Controls.Add(cboOvmsSourceModel);
            ovmsPullLayout.Controls.Add(lblOvmsGgufFilename);
            ovmsPullLayout.Controls.Add(txtOvmsGgufFilename);
            ovmsPullLayout.Controls.Add(lblOvmsModelRepository);
            ovmsPullLayout.Controls.Add(txtOvmsModelRepository);
            ovmsPullLayout.Controls.Add(lblOvmsLogPath);
            ovmsPullLayout.Controls.Add(txtOvmsLogPath);
            ovmsPullLayout.Controls.Add(chkOvmsOverwrite);
            ovmsPullLayout.Controls.Add(chkOvmsDebug);
            ovmsPullLayout.Controls.Add(btnCheckOvmsVersions);
            ovmsPullLayout.Controls.Add(btnPreviewOvmsPull);
            ovmsPullLayout.Controls.Add(btnRunOvmsPull);
            ovmsPullLayout.Controls.Add(lblOvmsPullStatus);
            ovmsPullLayout.Dock = DockStyle.Fill;
            ovmsPullLayout.Location = new Point(12, 12);
            ovmsPullLayout.Name = "ovmsPullLayout";
            ovmsPullLayout.Padding = new Padding(10);
            ovmsPullLayout.Size = new Size(1039, 286);
            ovmsPullLayout.TabIndex = 0;
            // 
            // lblOvmsPullHeading
            // 
            lblOvmsPullHeading.AutoSize = true;
            lblOvmsPullHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOvmsPullHeading.Location = new Point(20, 20);
            lblOvmsPullHeading.Name = "lblOvmsPullHeading";
            lblOvmsPullHeading.Size = new Size(126, 19);
            lblOvmsPullHeading.TabIndex = 0;
            lblOvmsPullHeading.Text = "OVMS model pull";
            // 
            // lblOvmsSourceFormat
            // 
            lblOvmsSourceFormat.Location = new Point(20, 57);
            lblOvmsSourceFormat.Name = "lblOvmsSourceFormat";
            lblOvmsSourceFormat.Size = new Size(120, 25);
            lblOvmsSourceFormat.TabIndex = 7;
            lblOvmsSourceFormat.Text = "Source type";
            // 
            // cboOvmsSourceFormat
            // 
            cboOvmsSourceFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOvmsSourceFormat.Location = new Point(150, 55);
            cboOvmsSourceFormat.Name = "cboOvmsSourceFormat";
            cboOvmsSourceFormat.Size = new Size(145, 25);
            cboOvmsSourceFormat.TabIndex = 8;
            // 
            // lblOvmsTask
            // 
            lblOvmsTask.Location = new Point(315, 57);
            lblOvmsTask.Name = "lblOvmsTask";
            lblOvmsTask.Size = new Size(55, 25);
            lblOvmsTask.TabIndex = 9;
            lblOvmsTask.Text = "Task";
            // 
            // cboOvmsTask
            // 
            cboOvmsTask.Location = new Point(370, 55);
            cboOvmsTask.Name = "cboOvmsTask";
            cboOvmsTask.Size = new Size(185, 25);
            cboOvmsTask.TabIndex = 10;
            // 
            // lblOvmsPipelineType
            // 
            lblOvmsPipelineType.Location = new Point(575, 57);
            lblOvmsPipelineType.Name = "lblOvmsPipelineType";
            lblOvmsPipelineType.Size = new Size(70, 25);
            lblOvmsPipelineType.TabIndex = 11;
            lblOvmsPipelineType.Text = "Pipeline";
            // 
            // cboOvmsPipelineType
            // 
            cboOvmsPipelineType.Location = new Point(650, 135);
            cboOvmsPipelineType.Name = "cboOvmsPipelineType";
            cboOvmsPipelineType.Size = new Size(85, 25);
            cboOvmsPipelineType.TabIndex = 12;
            // 
            // lblOvmsWeightFormat
            // 
            lblOvmsWeightFormat.Location = new Point(755, 57);
            lblOvmsWeightFormat.Name = "lblOvmsWeightFormat";
            lblOvmsWeightFormat.Size = new Size(70, 25);
            lblOvmsWeightFormat.TabIndex = 13;
            lblOvmsWeightFormat.Text = "Weights";
            // 
            // cboOvmsWeightFormat
            // 
            cboOvmsWeightFormat.Location = new Point(835, 135);
            cboOvmsWeightFormat.Name = "cboOvmsWeightFormat";
            cboOvmsWeightFormat.Size = new Size(120, 25);
            cboOvmsWeightFormat.TabIndex = 14;
            // 
            // lblOvmsSourceModel
            // 
            lblOvmsSourceModel.Location = new Point(20, 97);
            lblOvmsSourceModel.Name = "lblOvmsSourceModel";
            lblOvmsSourceModel.Size = new Size(120, 25);
            lblOvmsSourceModel.TabIndex = 15;
            lblOvmsSourceModel.Text = "Source model";
            // 
            // cboOvmsSourceModel
            // 
            cboOvmsSourceModel.Location = new Point(150, 95);
            cboOvmsSourceModel.Name = "cboOvmsSourceModel";
            cboOvmsSourceModel.Size = new Size(360, 25);
            cboOvmsSourceModel.TabIndex = 16;
            cboOvmsSourceModel.SelectedIndexChanged += cboOvmsSourceModel_SelectedIndexChanged;
            cboOvmsSourceModel.TextChanged += cboOvmsSourceModel_TextChanged;
            // 
            // lblOvmsGgufFilename
            // 
            lblOvmsGgufFilename.Location = new Point(20, 137);
            lblOvmsGgufFilename.Name = "lblOvmsGgufFilename";
            lblOvmsGgufFilename.Size = new Size(120, 25);
            lblOvmsGgufFilename.TabIndex = 17;
            lblOvmsGgufFilename.Text = "GGUF filename";
            // 
            // txtOvmsGgufFilename
            // 
            txtOvmsGgufFilename.Location = new Point(150, 135);
            txtOvmsGgufFilename.Name = "txtOvmsGgufFilename";
            txtOvmsGgufFilename.PlaceholderText = "Qwen3.6-27B-UD-Q8_K_XL.gguf";
            txtOvmsGgufFilename.Size = new Size(360, 25);
            txtOvmsGgufFilename.TabIndex = 18;
            // 
            // lblOvmsModelRepository
            // 
            lblOvmsModelRepository.Location = new Point(530, 177);
            lblOvmsModelRepository.Name = "lblOvmsModelRepository";
            lblOvmsModelRepository.Size = new Size(120, 25);
            lblOvmsModelRepository.TabIndex = 19;
            lblOvmsModelRepository.Text = "Model folder";
            // 
            // txtOvmsModelRepository
            // 
            txtOvmsModelRepository.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOvmsModelRepository.Location = new Point(660, 175);
            txtOvmsModelRepository.Name = "txtOvmsModelRepository";
            txtOvmsModelRepository.Size = new Size(134, 25);
            txtOvmsModelRepository.TabIndex = 20;
            // 
            // lblOvmsLogPath
            // 
            lblOvmsLogPath.Location = new Point(530, 217);
            lblOvmsLogPath.Name = "lblOvmsLogPath";
            lblOvmsLogPath.Size = new Size(120, 25);
            lblOvmsLogPath.TabIndex = 21;
            lblOvmsLogPath.Text = "Log file";
            // 
            // txtOvmsLogPath
            // 
            txtOvmsLogPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOvmsLogPath.Location = new Point(660, 215);
            txtOvmsLogPath.Name = "txtOvmsLogPath";
            txtOvmsLogPath.Size = new Size(134, 25);
            txtOvmsLogPath.TabIndex = 22;
            // 
            // chkOvmsOverwrite
            // 
            chkOvmsOverwrite.Checked = true;
            chkOvmsOverwrite.CheckState = CheckState.Checked;
            chkOvmsOverwrite.Location = new Point(20, 255);
            chkOvmsOverwrite.Name = "chkOvmsOverwrite";
            chkOvmsOverwrite.Size = new Size(165, 25);
            chkOvmsOverwrite.TabIndex = 23;
            chkOvmsOverwrite.Text = "Replace existing files";
            // 
            // chkOvmsDebug
            // 
            chkOvmsDebug.Checked = true;
            chkOvmsDebug.CheckState = CheckState.Checked;
            chkOvmsDebug.Location = new Point(195, 255);
            chkOvmsDebug.Name = "chkOvmsDebug";
            chkOvmsDebug.Size = new Size(110, 25);
            chkOvmsDebug.TabIndex = 24;
            chkOvmsDebug.Text = "Debug log";
            // 
            // btnCheckOvmsVersions
            // 
            btnCheckOvmsVersions.Location = new Point(320, 252);
            btnCheckOvmsVersions.Name = "btnCheckOvmsVersions";
            btnCheckOvmsVersions.Size = new Size(120, 34);
            btnCheckOvmsVersions.TabIndex = 25;
            btnCheckOvmsVersions.Text = "Check Stack";
            btnCheckOvmsVersions.Click += btnCheckOvmsVersions_Click;
            // 
            // btnPreviewOvmsPull
            // 
            btnPreviewOvmsPull.Location = new Point(450, 252);
            btnPreviewOvmsPull.Name = "btnPreviewOvmsPull";
            btnPreviewOvmsPull.Size = new Size(120, 34);
            btnPreviewOvmsPull.TabIndex = 26;
            btnPreviewOvmsPull.Text = "Preview";
            btnPreviewOvmsPull.Click += btnPreviewOvmsPull_Click;
            // 
            // btnRunOvmsPull
            // 
            btnRunOvmsPull.Location = new Point(580, 252);
            btnRunOvmsPull.Name = "btnRunOvmsPull";
            btnRunOvmsPull.Size = new Size(120, 34);
            btnRunOvmsPull.TabIndex = 27;
            btnRunOvmsPull.Text = "Start Pull";
            btnRunOvmsPull.Click += btnRunOvmsPull_Click;
            // 
            // lblOvmsPullStatus
            // 
            lblOvmsPullStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblOvmsPullStatus.AutoEllipsis = true;
            lblOvmsPullStatus.ForeColor = SystemColors.GrayText;
            lblOvmsPullStatus.Location = new Point(720, 253);
            lblOvmsPullStatus.Name = "lblOvmsPullStatus";
            lblOvmsPullStatus.Size = new Size(74, 34);
            lblOvmsPullStatus.TabIndex = 28;
            lblOvmsPullStatus.Text = "Ready";
            lblOvmsPullStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabSetting
            // 
            tabSetting.Controls.Add(settingLayout);
            tabSetting.Location = new Point(4, 32);
            tabSetting.Name = "tabSetting";
            tabSetting.Padding = new Padding(12);
            tabSetting.Size = new Size(1063, 310);
            tabSetting.TabIndex = 3;
            tabSetting.Text = "Setting";
            // 
            // settingLayout
            // 
            settingLayout.AutoScroll = true;
            settingLayout.Controls.Add(lblSettingHeading);
            settingLayout.Controls.Add(lblOvmsExecutable);
            settingLayout.Controls.Add(txtOvmsExecutable);
            settingLayout.Controls.Add(btnBrowseOvmsExecutable);
            settingLayout.Controls.Add(lblOvmsPythonPath);
            settingLayout.Controls.Add(txtOvmsPythonPath);
            settingLayout.Controls.Add(btnBrowseOvmsPythonPath);
            settingLayout.Controls.Add(lblOvmsExportToolsPath);
            settingLayout.Controls.Add(txtOvmsExportToolsPath);
            settingLayout.Controls.Add(btnBrowseOvmsExportToolsPath);
            settingLayout.Controls.Add(lblWebSearchKey);
            settingLayout.Controls.Add(txtWebSearchKey);
            settingLayout.Controls.Add(btnBrowseWebSearchKey);
            settingLayout.Controls.Add(btnCreateWebSearchKey);
            settingLayout.Dock = DockStyle.Fill;
            settingLayout.Location = new Point(12, 12);
            settingLayout.Name = "settingLayout";
            settingLayout.Padding = new Padding(10);
            settingLayout.Size = new Size(1039, 286);
            settingLayout.TabIndex = 0;
            // 
            // lblSettingHeading
            // 
            lblSettingHeading.AutoSize = true;
            lblSettingHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSettingHeading.Location = new Point(20, 20);
            lblSettingHeading.Name = "lblSettingHeading";
            lblSettingHeading.Size = new Size(184, 19);
            lblSettingHeading.TabIndex = 0;
            lblSettingHeading.Text = "OVMS application settings";
            // 
            // lblOvmsExecutable
            // 
            lblOvmsExecutable.Location = new Point(20, 62);
            lblOvmsExecutable.Name = "lblOvmsExecutable";
            lblOvmsExecutable.Size = new Size(120, 25);
            lblOvmsExecutable.TabIndex = 1;
            lblOvmsExecutable.Text = "OVMS program";
            // 
            // txtOvmsExecutable
            // 
            txtOvmsExecutable.Location = new Point(150, 60);
            txtOvmsExecutable.Name = "txtOvmsExecutable";
            txtOvmsExecutable.Size = new Size(610, 25);
            txtOvmsExecutable.TabIndex = 2;
            // 
            // btnBrowseOvmsExecutable
            // 
            btnBrowseOvmsExecutable.Location = new Point(770, 58);
            btnBrowseOvmsExecutable.Name = "btnBrowseOvmsExecutable";
            btnBrowseOvmsExecutable.Size = new Size(90, 29);
            btnBrowseOvmsExecutable.TabIndex = 3;
            btnBrowseOvmsExecutable.Text = "Browse...";
            btnBrowseOvmsExecutable.Click += btnBrowseOvmsExecutable_Click;
            // 
            // lblOvmsPythonPath
            // 
            lblOvmsPythonPath.Location = new Point(20, 102);
            lblOvmsPythonPath.Name = "lblOvmsPythonPath";
            lblOvmsPythonPath.Size = new Size(120, 25);
            lblOvmsPythonPath.TabIndex = 3;
            lblOvmsPythonPath.Text = "Python DLL folder";
            // 
            // txtOvmsPythonPath
            // 
            txtOvmsPythonPath.Location = new Point(150, 100);
            txtOvmsPythonPath.Name = "txtOvmsPythonPath";
            txtOvmsPythonPath.Size = new Size(610, 25);
            txtOvmsPythonPath.TabIndex = 4;
            // 
            // btnBrowseOvmsPythonPath
            // 
            btnBrowseOvmsPythonPath.Location = new Point(770, 98);
            btnBrowseOvmsPythonPath.Name = "btnBrowseOvmsPythonPath";
            btnBrowseOvmsPythonPath.Size = new Size(90, 29);
            btnBrowseOvmsPythonPath.TabIndex = 5;
            btnBrowseOvmsPythonPath.Text = "Browse...";
            btnBrowseOvmsPythonPath.Click += btnBrowseOvmsPythonPath_Click;
            // 
            // lblOvmsExportToolsPath
            // 
            lblOvmsExportToolsPath.Location = new Point(20, 142);
            lblOvmsExportToolsPath.Name = "lblOvmsExportToolsPath";
            lblOvmsExportToolsPath.Size = new Size(120, 25);
            lblOvmsExportToolsPath.TabIndex = 5;
            lblOvmsExportToolsPath.Text = "Optimum CLI";
            // 
            // txtOvmsExportToolsPath
            // 
            txtOvmsExportToolsPath.Location = new Point(150, 140);
            txtOvmsExportToolsPath.Name = "txtOvmsExportToolsPath";
            txtOvmsExportToolsPath.Size = new Size(610, 25);
            txtOvmsExportToolsPath.TabIndex = 6;
            // 
            // btnBrowseOvmsExportToolsPath
            // 
            btnBrowseOvmsExportToolsPath.Location = new Point(770, 138);
            btnBrowseOvmsExportToolsPath.Name = "btnBrowseOvmsExportToolsPath";
            btnBrowseOvmsExportToolsPath.Size = new Size(90, 29);
            btnBrowseOvmsExportToolsPath.TabIndex = 7;
            btnBrowseOvmsExportToolsPath.Text = "Browse...";
            btnBrowseOvmsExportToolsPath.Click += btnBrowseOvmsExportToolsPath_Click;
            // 
            // lblWebSearchKey
            // 
            lblWebSearchKey.Location = new Point(20, 182);
            lblWebSearchKey.Name = "lblWebSearchKey";
            lblWebSearchKey.Size = new Size(120, 25);
            lblWebSearchKey.TabIndex = 7;
            lblWebSearchKey.Text = "Web search keys";
            // 
            // txtWebSearchKey
            // 
            txtWebSearchKey.Location = new Point(150, 180);
            txtWebSearchKey.Name = "txtWebSearchKey";
            txtWebSearchKey.ReadOnly = true;
            txtWebSearchKey.Size = new Size(610, 25);
            txtWebSearchKey.TabIndex = 8;
            // 
            // btnBrowseWebSearchKey
            // 
            btnBrowseWebSearchKey.Location = new Point(770, 178);
            btnBrowseWebSearchKey.Name = "btnBrowseWebSearchKey";
            btnBrowseWebSearchKey.Size = new Size(90, 29);
            btnBrowseWebSearchKey.TabIndex = 9;
            btnBrowseWebSearchKey.Text = "Select...";
            btnBrowseWebSearchKey.Click += btnBrowseWebSearchKey_Click;
            // 
            // btnCreateWebSearchKey
            // 
            btnCreateWebSearchKey.Location = new Point(150, 218);
            btnCreateWebSearchKey.Name = "btnCreateWebSearchKey";
            btnCreateWebSearchKey.Size = new Size(220, 29);
            btnCreateWebSearchKey.TabIndex = 10;
            btnCreateWebSearchKey.Text = "Create blank WebSearchKey.txt";
            btnCreateWebSearchKey.Click += btnCreateWebSearchKey_Click;
            // 
            // tabChat
            // 
            tabChat.BackColor = Color.FromArgb(30, 30, 30);
            tabChat.Controls.Add(chatLayout);
            tabChat.ForeColor = Color.Gainsboro;
            tabChat.Location = new Point(4, 32);
            tabChat.Name = "tabChat";
            tabChat.Padding = new Padding(8);
            tabChat.Size = new Size(1063, 310);
            tabChat.TabIndex = 4;
            tabChat.Text = "Chat";
            // 
            // chatLayout
            // 
            chatLayout.BackColor = Color.FromArgb(30, 30, 30);
            chatLayout.ColumnCount = 4;
            chatLayout.ColumnStyles.Add(new ColumnStyle());
            chatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            chatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            chatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            chatLayout.Controls.Add(lblChatModel, 0, 0);
            chatLayout.Controls.Add(cboChatModel, 1, 0);
            chatLayout.Controls.Add(btnChatRefresh, 2, 0);
            chatLayout.Controls.Add(btnChatNew, 3, 0);
            chatLayout.Controls.Add(txtChatTranscript, 0, 1);
            chatLayout.Controls.Add(lblChatImages, 0, 2);
            chatLayout.Controls.Add(chkChatTools, 2, 2);
            chatLayout.Controls.Add(lblChatFolder, 0, 3);
            chatLayout.Controls.Add(btnChatFolder, 2, 3);
            chatLayout.Controls.Add(btnChatFolderClear, 3, 3);
            chatLayout.Controls.Add(chkChatRunCommands, 0, 4);
            chatLayout.Controls.Add(chkChatImageGeneration, 2, 4);
            chatLayout.Controls.Add(txtChatInput, 0, 5);
            chatLayout.Controls.Add(btnChatAttach, 2, 5);
            chatLayout.Controls.Add(btnChatSend, 3, 5);
            chatLayout.Controls.Add(lblChatSpeed, 0, 6);
            chatLayout.Dock = DockStyle.Fill;
            chatLayout.Location = new Point(8, 8);
            chatLayout.Name = "chatLayout";
            chatLayout.RowCount = 7;
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            chatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            chatLayout.Size = new Size(1047, 294);
            chatLayout.TabIndex = 0;
            // 
            // lblChatModel
            // 
            lblChatModel.AutoSize = true;
            lblChatModel.BackColor = Color.FromArgb(30, 30, 30);
            lblChatModel.Dock = DockStyle.Fill;
            lblChatModel.ForeColor = Color.Gainsboro;
            lblChatModel.Location = new Point(3, 0);
            lblChatModel.Name = "lblChatModel";
            lblChatModel.Size = new Size(51, 38);
            lblChatModel.TabIndex = 0;
            lblChatModel.Text = "Model:";
            lblChatModel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboChatModel
            // 
            cboChatModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboChatModel.BackColor = Color.FromArgb(45, 45, 45);
            cboChatModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChatModel.ForeColor = Color.Gainsboro;
            cboChatModel.Location = new Point(60, 6);
            cboChatModel.Name = "cboChatModel";
            cboChatModel.Size = new Size(744, 25);
            cboChatModel.TabIndex = 1;
            // 
            // btnChatRefresh
            // 
            btnChatRefresh.BackColor = Color.FromArgb(55, 55, 55);
            btnChatRefresh.Dock = DockStyle.Fill;
            btnChatRefresh.FlatStyle = FlatStyle.Flat;
            btnChatRefresh.ForeColor = Color.Gainsboro;
            btnChatRefresh.Location = new Point(810, 3);
            btnChatRefresh.Name = "btnChatRefresh";
            btnChatRefresh.Size = new Size(114, 32);
            btnChatRefresh.TabIndex = 2;
            btnChatRefresh.Text = "Refresh";
            btnChatRefresh.UseVisualStyleBackColor = false;
            btnChatRefresh.Click += btnChatRefresh_Click;
            // 
            // btnChatNew
            // 
            btnChatNew.BackColor = Color.FromArgb(55, 55, 55);
            btnChatNew.Dock = DockStyle.Fill;
            btnChatNew.FlatStyle = FlatStyle.Flat;
            btnChatNew.ForeColor = Color.Gainsboro;
            btnChatNew.Location = new Point(930, 3);
            btnChatNew.Name = "btnChatNew";
            btnChatNew.Size = new Size(114, 32);
            btnChatNew.TabIndex = 3;
            btnChatNew.Text = "New Chat";
            btnChatNew.UseVisualStyleBackColor = false;
            btnChatNew.Click += btnChatNew_Click;
            // 
            // txtChatTranscript
            // 
            txtChatTranscript.BackColor = Color.FromArgb(24, 24, 24);
            txtChatTranscript.BorderStyle = BorderStyle.FixedSingle;
            chatLayout.SetColumnSpan(txtChatTranscript, 4);
            txtChatTranscript.Dock = DockStyle.Fill;
            txtChatTranscript.Font = new Font("Segoe UI", 10F);
            txtChatTranscript.ForeColor = Color.Gainsboro;
            txtChatTranscript.Location = new Point(3, 41);
            txtChatTranscript.Name = "txtChatTranscript";
            txtChatTranscript.ReadOnly = true;
            txtChatTranscript.Size = new Size(1041, 54);
            txtChatTranscript.TabIndex = 4;
            txtChatTranscript.Text = "";
            // 
            // lblChatImages
            // 
            lblChatImages.AutoEllipsis = true;
            lblChatImages.BackColor = Color.FromArgb(30, 30, 30);
            chatLayout.SetColumnSpan(lblChatImages, 2);
            lblChatImages.Dock = DockStyle.Fill;
            lblChatImages.ForeColor = Color.Silver;
            lblChatImages.Location = new Point(3, 98);
            lblChatImages.Name = "lblChatImages";
            lblChatImages.Size = new Size(801, 32);
            lblChatImages.TabIndex = 8;
            lblChatImages.Text = "No images attached.";
            // 
            // chkChatTools
            // 
            chkChatTools.AutoSize = true;
            chkChatTools.BackColor = Color.FromArgb(30, 30, 30);
            chkChatTools.Checked = true;
            chkChatTools.CheckState = CheckState.Checked;
            chatLayout.SetColumnSpan(chkChatTools, 2);
            chkChatTools.Dock = DockStyle.Fill;
            chkChatTools.ForeColor = Color.Gainsboro;
            chkChatTools.Location = new Point(810, 101);
            chkChatTools.Name = "chkChatTools";
            chkChatTools.Size = new Size(234, 26);
            chkChatTools.TabIndex = 9;
            chkChatTools.Text = "Let the model use tools";
            chkChatTools.UseVisualStyleBackColor = false;
            // 
            // lblChatFolder
            // 
            lblChatFolder.AutoEllipsis = true;
            lblChatFolder.BackColor = Color.FromArgb(30, 30, 30);
            chatLayout.SetColumnSpan(lblChatFolder, 2);
            lblChatFolder.Dock = DockStyle.Fill;
            lblChatFolder.ForeColor = Color.Gainsboro;
            lblChatFolder.Location = new Point(3, 130);
            lblChatFolder.Name = "lblChatFolder";
            lblChatFolder.Size = new Size(801, 36);
            lblChatFolder.TabIndex = 10;
            lblChatFolder.Text = "Working folder: none (the model cannot use your files)";
            lblChatFolder.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnChatFolder
            // 
            btnChatFolder.BackColor = Color.FromArgb(55, 55, 55);
            btnChatFolder.Dock = DockStyle.Fill;
            btnChatFolder.FlatStyle = FlatStyle.Flat;
            btnChatFolder.ForeColor = Color.Gainsboro;
            btnChatFolder.Location = new Point(810, 133);
            btnChatFolder.Name = "btnChatFolder";
            btnChatFolder.Size = new Size(114, 30);
            btnChatFolder.TabIndex = 11;
            btnChatFolder.Text = "Working Folder...";
            btnChatFolder.UseVisualStyleBackColor = false;
            btnChatFolder.Click += btnChatFolder_Click;
            // 
            // btnChatFolderClear
            // 
            btnChatFolderClear.BackColor = Color.FromArgb(55, 55, 55);
            btnChatFolderClear.Dock = DockStyle.Fill;
            btnChatFolderClear.FlatStyle = FlatStyle.Flat;
            btnChatFolderClear.ForeColor = Color.Gainsboro;
            btnChatFolderClear.Location = new Point(930, 133);
            btnChatFolderClear.Name = "btnChatFolderClear";
            btnChatFolderClear.Size = new Size(114, 30);
            btnChatFolderClear.TabIndex = 12;
            btnChatFolderClear.Text = "No Folder";
            btnChatFolderClear.UseVisualStyleBackColor = false;
            btnChatFolderClear.Click += btnChatFolderClear_Click;
            // 
            // chkChatRunCommands
            // 
            chkChatRunCommands.AutoSize = true;
            chkChatRunCommands.BackColor = Color.FromArgb(30, 30, 30);
            chatLayout.SetColumnSpan(chkChatRunCommands, 2);
            chkChatRunCommands.Dock = DockStyle.Fill;
            chkChatRunCommands.ForeColor = Color.Gainsboro;
            chkChatRunCommands.Location = new Point(3, 169);
            chkChatRunCommands.Name = "chkChatRunCommands";
            chkChatRunCommands.Size = new Size(801, 26);
            chkChatRunCommands.TabIndex = 13;
            chkChatRunCommands.Text = "Run commands without asking (commands can change anything on this PC, not only the working folder)";
            chkChatRunCommands.UseVisualStyleBackColor = false;
            // 
            // chkChatImageGeneration
            // 
            chkChatImageGeneration.AutoSize = true;
            chkChatImageGeneration.BackColor = Color.FromArgb(30, 30, 30);
            chatLayout.SetColumnSpan(chkChatImageGeneration, 2);
            chkChatImageGeneration.Dock = DockStyle.Fill;
            chkChatImageGeneration.ForeColor = Color.Gainsboro;
            chkChatImageGeneration.Location = new Point(810, 169);
            chkChatImageGeneration.Name = "chkChatImageGeneration";
            chkChatImageGeneration.Size = new Size(234, 26);
            chkChatImageGeneration.TabIndex = 14;
            chkChatImageGeneration.Text = "Generate images (512 x 512)";
            chkChatImageGeneration.UseVisualStyleBackColor = false;
            // 
            // txtChatInput
            // 
            txtChatInput.AcceptsReturn = true;
            txtChatInput.BackColor = Color.FromArgb(45, 45, 45);
            chatLayout.SetColumnSpan(txtChatInput, 2);
            txtChatInput.Dock = DockStyle.Fill;
            txtChatInput.ForeColor = Color.Gainsboro;
            txtChatInput.Location = new Point(3, 201);
            txtChatInput.Multiline = true;
            txtChatInput.Name = "txtChatInput";
            txtChatInput.PlaceholderText = "Type a message. Enter sends; Shift+Enter starts a new line.";
            txtChatInput.ScrollBars = ScrollBars.Vertical;
            txtChatInput.Size = new Size(801, 70);
            txtChatInput.TabIndex = 5;
            txtChatInput.KeyDown += txtChatInput_KeyDown;
            // 
            // btnChatAttach
            // 
            btnChatAttach.BackColor = Color.FromArgb(55, 55, 55);
            btnChatAttach.Dock = DockStyle.Fill;
            btnChatAttach.FlatStyle = FlatStyle.Flat;
            btnChatAttach.ForeColor = Color.Gainsboro;
            btnChatAttach.Location = new Point(810, 201);
            btnChatAttach.Name = "btnChatAttach";
            btnChatAttach.Size = new Size(114, 70);
            btnChatAttach.TabIndex = 6;
            btnChatAttach.Text = "Add Images";
            btnChatAttach.UseVisualStyleBackColor = false;
            btnChatAttach.Click += btnChatAttach_Click;
            // 
            // btnChatSend
            // 
            btnChatSend.BackColor = Color.FromArgb(38, 105, 78);
            btnChatSend.Dock = DockStyle.Fill;
            btnChatSend.FlatStyle = FlatStyle.Flat;
            btnChatSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnChatSend.ForeColor = Color.White;
            btnChatSend.Location = new Point(930, 201);
            btnChatSend.Name = "btnChatSend";
            btnChatSend.Size = new Size(114, 70);
            btnChatSend.TabIndex = 7;
            btnChatSend.Text = "Send";
            btnChatSend.UseVisualStyleBackColor = false;
            btnChatSend.Click += btnChatSend_Click;
            // 
            // lblChatSpeed
            // 
            chatLayout.SetColumnSpan(lblChatSpeed, 4);
            lblChatSpeed.Dock = DockStyle.Fill;
            lblChatSpeed.ForeColor = Color.Silver;
            lblChatSpeed.Location = new Point(3, 274);
            lblChatSpeed.Name = "lblChatSpeed";
            lblChatSpeed.Size = new Size(1041, 20);
            lblChatSpeed.TabIndex = 14;
            lblChatSpeed.Text = "Tokens/sec: unavailable";
            lblChatSpeed.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // outputLayout
            // 
            outputLayout.ColumnCount = 1;
            outputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            outputLayout.Controls.Add(grpOutput, 0, 0);
            outputLayout.Controls.Add(outputButtons, 0, 1);
            outputLayout.Dock = DockStyle.Fill;
            outputLayout.Location = new Point(0, 0);
            outputLayout.Name = "outputLayout";
            outputLayout.RowCount = 2;
            outputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            outputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            outputLayout.Size = new Size(1071, 409);
            outputLayout.TabIndex = 0;
            // 
            // grpOutput
            // 
            grpOutput.Controls.Add(outputContentLayout);
            grpOutput.Dock = DockStyle.Fill;
            grpOutput.Location = new Point(3, 3);
            grpOutput.Name = "grpOutput";
            grpOutput.Size = new Size(1065, 345);
            grpOutput.TabIndex = 0;
            grpOutput.TabStop = false;
            grpOutput.Text = "Output";
            // 
            // outputContentLayout
            // 
            outputContentLayout.ColumnCount = 1;
            outputContentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            outputContentLayout.Controls.Add(lblOutputInfo, 0, 0);
            outputContentLayout.Controls.Add(txtOutput, 0, 1);
            outputContentLayout.Dock = DockStyle.Fill;
            outputContentLayout.Location = new Point(3, 19);
            outputContentLayout.Name = "outputContentLayout";
            outputContentLayout.RowCount = 2;
            outputContentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            outputContentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            outputContentLayout.Size = new Size(1059, 323);
            outputContentLayout.TabIndex = 0;
            // 
            // lblOutputInfo
            // 
            lblOutputInfo.AutoSize = true;
            lblOutputInfo.Dock = DockStyle.Fill;
            lblOutputInfo.Location = new Point(3, 0);
            lblOutputInfo.Name = "lblOutputInfo";
            lblOutputInfo.Size = new Size(1053, 24);
            lblOutputInfo.TabIndex = 0;
            lblOutputInfo.Text = "Messages, help, errors, download status, and model details appear here.";
            lblOutputInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.FromArgb(20, 20, 20);
            txtOutput.BorderStyle = BorderStyle.None;
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.Font = new Font("Cascadia Mono", 9F);
            txtOutput.ForeColor = Color.Gainsboro;
            txtOutput.Location = new Point(3, 27);
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(1053, 293);
            txtOutput.TabIndex = 1;
            txtOutput.Text = "ModelStation initialized.\n";
            // 
            // outputButtons
            // 
            outputButtons.ColumnCount = 3;
            outputButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 156F));
            outputButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            outputButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
            outputButtons.Controls.Add(btnClearOutput, 0, 0);
            outputButtons.Controls.Add(activityLayout, 1, 0);
            outputButtons.Controls.Add(btnHelp, 2, 0);
            outputButtons.Dock = DockStyle.Fill;
            outputButtons.Location = new Point(3, 354);
            outputButtons.Name = "outputButtons";
            outputButtons.Padding = new Padding(0, 6, 0, 0);
            outputButtons.RowCount = 1;
            outputButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            outputButtons.Size = new Size(1065, 52);
            outputButtons.TabIndex = 1;
            // 
            // btnClearOutput
            // 
            btnClearOutput.Location = new Point(3, 9);
            btnClearOutput.Name = "btnClearOutput";
            btnClearOutput.Size = new Size(150, 36);
            btnClearOutput.TabIndex = 0;
            btnClearOutput.Text = "Clear Output";
            btnClearOutput.Click += btnClearOutput_Click;
            // 
            // activityLayout
            // 
            activityLayout.ColumnCount = 2;
            activityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            activityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            activityLayout.Controls.Add(lblActivityStatus, 0, 0);
            activityLayout.Controls.Add(progressActivity, 0, 1);
            activityLayout.Controls.Add(btnCancelActivity, 1, 0);
            activityLayout.Dock = DockStyle.Fill;
            activityLayout.Location = new Point(159, 9);
            activityLayout.Margin = new Padding(3, 3, 8, 3);
            activityLayout.Name = "activityLayout";
            activityLayout.RowCount = 2;
            activityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            activityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            activityLayout.Size = new Size(792, 40);
            activityLayout.TabIndex = 2;
            // 
            // lblActivityStatus
            // 
            lblActivityStatus.AutoEllipsis = true;
            lblActivityStatus.Dock = DockStyle.Fill;
            lblActivityStatus.Location = new Point(3, 0);
            lblActivityStatus.Name = "lblActivityStatus";
            lblActivityStatus.Size = new Size(690, 20);
            lblActivityStatus.TabIndex = 0;
            lblActivityStatus.Text = "Ready";
            lblActivityStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressActivity
            // 
            progressActivity.Dock = DockStyle.Fill;
            progressActivity.Location = new Point(3, 22);
            progressActivity.Margin = new Padding(3, 2, 3, 0);
            progressActivity.MarqueeAnimationSpeed = 28;
            progressActivity.Name = "progressActivity";
            progressActivity.Size = new Size(690, 18);
            progressActivity.TabIndex = 1;
            // 
            // btnCancelActivity
            // 
            btnCancelActivity.Dock = DockStyle.Fill;
            btnCancelActivity.Enabled = false;
            btnCancelActivity.Location = new Point(699, 0);
            btnCancelActivity.Margin = new Padding(3, 0, 3, 0);
            btnCancelActivity.Name = "btnCancelActivity";
            activityLayout.SetRowSpan(btnCancelActivity, 2);
            btnCancelActivity.Size = new Size(90, 40);
            btnCancelActivity.TabIndex = 2;
            btnCancelActivity.Text = "Cancel";
            btnCancelActivity.Click += btnCancelActivity_Click;
            // 
            // btnHelp
            // 
            btnHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHelp.Location = new Point(962, 9);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(100, 36);
            btnHelp.TabIndex = 2;
            btnHelp.Text = "Help";
            btnHelp.Click += btnHelp_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1103, 853);
            Controls.Add(mainLayout);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ModelStation";
            FormClosing += Form1_FormClosing;
            Shown += Form1_Shown;
            mainLayout.ResumeLayout(false);
            mainLayout.PerformLayout();
            mainSplit.Panel1.ResumeLayout(false);
            mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainSplit).EndInit();
            mainSplit.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabWorkstation.ResumeLayout(false);
            tabWorkstation.PerformLayout();
            workstationLayout.ResumeLayout(false);
            workstationLayout.PerformLayout();
            modelRootLayout.ResumeLayout(false);
            modelRootLayout.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            modelPortLayout.ResumeLayout(false);
            modelPortLayout.PerformLayout();
            tabDownloads.ResumeLayout(false);
            modelsScroll.ResumeLayout(false);
            modelsLayout.ResumeLayout(false);
            modelsLayout.PerformLayout();
            tabOvmsPull.ResumeLayout(false);
            ovmsPullLayout.ResumeLayout(false);
            ovmsPullLayout.PerformLayout();
            tabSetting.ResumeLayout(false);
            settingLayout.ResumeLayout(false);
            settingLayout.PerformLayout();
            tabChat.ResumeLayout(false);
            chatLayout.ResumeLayout(false);
            chatLayout.PerformLayout();
            outputLayout.ResumeLayout(false);
            grpOutput.ResumeLayout(false);
            outputContentLayout.ResumeLayout(false);
            outputContentLayout.PerformLayout();
            outputButtons.ResumeLayout(false);
            activityLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainLayout;
        private Label lblTitle;
        private Label lblSubtitle;
        private SplitContainer mainSplit;
        private TabControl tabMain;
        private TabPage tabWorkstation;
        private TableLayoutPanel workstationLayout;
        private Label lblWorkstationHeading;
        private TableLayoutPanel modelRootLayout;
        private TableLayoutPanel modelPortLayout;
        private TextBox model8000;
        private TextBox address8000;
        private Label status8000;
        private Button select8000;
        private Label size8000;
        private Button load8000;
        private Button unload8000;
        private TextBox model8020;
        private TextBox address8020;
        private Label status8020;
        private Button select8020;
        private Label size8020;
        private Button load8020;
        private Button unload8020;
        private TextBox model8040;
        private TextBox address8040;
        private Label status8040;
        private Button select8040;
        private Label size8040;
        private Button load8040;
        private Button unload8040;
        private TextBox model8060;
        private TextBox address8060;
        private Label status8060;
        private Button select8060;
        private Label size8060;
        private Button load8060;
        private Button unload8060;
        private Label lblModelRoot;
        private TextBox txtModelRoot;
        private Button btnBrowseModelRoot;
        private Button btnCheckWorkstation;
        private Label lblWorkstationTarget;
        private ComboBox cboWorkstationTarget;
        private Label lblWorkstationMultiTarget;
        private ComboBox cboWorkstationMultiTarget;
        private Label lblModelCapabilities;
        private TextBox txtModelCapabilities;
        private TabPage tabChat;
        private TableLayoutPanel chatLayout;
        private Label lblChatModel;
        private ComboBox cboChatModel;
        private Button btnChatRefresh;
        private Button btnChatNew;
        private RichTextBox txtChatTranscript;
        private TextBox txtChatInput;
        private Button btnChatAttach;
        private Button btnChatSend;
        private Label lblChatImages;
        private Label lblChatSpeed;
        private CheckBox chkChatTools;
        private Label lblChatFolder;
        private Button btnChatFolder;
        private Button btnChatFolderClear;
        private CheckBox chkChatRunCommands;
        private CheckBox chkChatImageGeneration;
        private TabPage tabDownloads;
        private Panel modelsScroll;
        private Panel modelsLayout;
        private Button btnDownload;
        private Button btnPullFromDownloads;
        private Button btnFindDownloadAddress;
        private Label lblDownloadUrl;
        private TextBox txtDownloadUrl;
        private ProgressBar progressDownload;
        private Label lblDownloadStatus;
        private TabPage tabOvmsPull;
        private Panel ovmsPullLayout;
        private TabPage tabSetting;
        private Panel settingLayout;
        private Label lblSettingHeading;
        private Label lblOvmsPullHeading;
        private Label lblOvmsExecutable;
        private TextBox txtOvmsExecutable;
        private Button btnBrowseOvmsExecutable;
        private Label lblOvmsPythonPath;
        private TextBox txtOvmsPythonPath;
        private Button btnBrowseOvmsPythonPath;
        private Label lblOvmsExportToolsPath;
        private TextBox txtOvmsExportToolsPath;
        private Button btnBrowseOvmsExportToolsPath;
        private Label lblWebSearchKey;
        private TextBox txtWebSearchKey;
        private Button btnBrowseWebSearchKey;
        private Button btnCreateWebSearchKey;
        private Label lblOvmsSourceFormat;
        private ComboBox cboOvmsSourceFormat;
        private Label lblOvmsTask;
        private ComboBox cboOvmsTask;
        private Label lblOvmsPipelineType;
        private ComboBox cboOvmsPipelineType;
        private Label lblOvmsWeightFormat;
        private ComboBox cboOvmsWeightFormat;
        private Label lblOvmsSourceModel;
        private ComboBox cboOvmsSourceModel;
        private Label lblOvmsGgufFilename;
        private TextBox txtOvmsGgufFilename;
        private Label lblOvmsModelRepository;
        private TextBox txtOvmsModelRepository;
        private Label lblOvmsLogPath;
        private TextBox txtOvmsLogPath;
        private CheckBox chkOvmsOverwrite;
        private CheckBox chkOvmsDebug;
        private Button btnCheckOvmsVersions;
        private Button btnPreviewOvmsPull;
        private Button btnRunOvmsPull;
        private Label lblOvmsPullStatus;
        private Button btnConnectServer;
        private Label lblServerStatus;
        private TextBox txtServerStatus;
        private Label lblKvCacheSize;
        private ComboBox cboKvCacheSize;
        private Label lblKvCachePrecision;
        private ComboBox cboKvCachePrecision;
        private TableLayoutPanel outputLayout;
        private GroupBox grpOutput;
        private TableLayoutPanel outputContentLayout;
        private Label lblOutputInfo;
        private RichTextBox txtOutput;
        private TableLayoutPanel outputButtons;
        private Button btnClearOutput;
        private TableLayoutPanel activityLayout;
        private Label lblActivityStatus;
        private ProgressBar progressActivity;
        private Button btnCancelActivity;
        private Button btnHelp;
        private SplitContainer splitContainer1;
    }
}
