namespace WorkStationC_
{
    public partial class Form1 : Form
    {
        private readonly WorkstationTab _workstation;
        private readonly System.Windows.Forms.Timer _serverStatusTimer = new() { Interval = 2000 };
        private readonly TextBox[] _slotModels = new TextBox[WorkstationTab.Ports.Length];
        private readonly TextBox[] _slotAddresses = new TextBox[WorkstationTab.Ports.Length];
        private readonly Label[] _slotStatus = new Label[WorkstationTab.Ports.Length];
        private readonly Label[] _slotSizes = new Label[WorkstationTab.Ports.Length];
        private readonly ChatTab _chat;
        private readonly DownloadTab _downloads;
        private readonly OvmsTab _ovms;
        private CancellationTokenSource? _operation;
        private Task _running = Task.CompletedTask;
        private bool _closing;
        private bool _canClose;

        public Form1()
        {
            InitializeComponent();
            cboKvCacheSize.Items.AddRange(ModelMemory.KvCacheSizes.Select(option => option.Label).Cast<object>().ToArray());
            cboKvCacheSize.SelectedIndex = ModelMemory.KvCacheSizes.Count - 1;
            cboKvCachePrecision.Items.AddRange(ModelMemory.KvCachePrecisions.Select(option => option.Label).Cast<object>().ToArray());
            cboKvCachePrecision.SelectedIndex = 0;
            txtWebSearchKey.Text = WebTools.GetConfiguredKeyFilePath();
            UpdateOutputVisibility();
            InitializePortControls();
            _workstation = new(txtModelRoot, _slotModels, _slotAddresses, _slotStatus, _slotSizes, cboWorkstationTarget,
                cboWorkstationMultiTarget, txtModelCapabilities, txtServerStatus, cboKvCacheSize, cboKvCachePrecision,
                txtOvmsExecutable, txtOvmsPythonPath, AppendOutput);
            _serverStatusTimer.Tick += (_, _) => _workstation.UpdateRunningModels();
            _serverStatusTimer.Start();
            _chat = new(new OvmsChat(), WebTools.Load(), GetServerAddress, _workstation.GetChatAddresses,
                cboChatModel, txtChatTranscript, txtChatInput, lblChatImages, lblChatFolder, lblChatSpeed, btnChatSend,
                chkChatTools, chkChatRunCommands, chkChatImageGeneration, _workstation.IsImageModel, AppFiles.GetModelRoot, GetContextTokens, AppendOutput);
            cboChatModel.SelectedIndexChanged += (_, _) => _chat.UpdateModelMode();
            chkChatTools.CheckedChanged += (_, _) => _chat.ShowToolStatus();
            chkChatRunCommands.CheckedChanged += (_, _) => _chat.ShowToolStatus();
            _downloads = new(txtDownloadUrl, progressDownload, lblDownloadStatus, AppendOutput);
            _ovms = new(txtOvmsExecutable, txtOvmsPythonPath, txtOvmsExportToolsPath,
                cboOvmsSourceFormat, cboOvmsTask, cboOvmsPipelineType, cboOvmsSourceModel, cboOvmsWeightFormat,
                txtOvmsGgufFilename, txtOvmsModelRepository, txtOvmsLogPath, chkOvmsOverwrite, chkOvmsDebug,
                lblOvmsPullStatus, AppendOutput);
        }

        private void InitializePortControls()
        {
            TextBox[] models = [model8000, model8020, model8040, model8060];
            TextBox[] addresses = [address8000, address8020, address8040, address8060];
            Label[] statuses = [status8000, status8020, status8040, status8060];
            Label[] sizes = [size8000, size8020, size8040, size8060];
            Button[] selects = [select8000, select8020, select8040, select8060];
            Button[] loads = [load8000, load8020, load8040, load8060];
            Button[] unloads = [unload8000, unload8020, unload8040, unload8060];
            if (!WorkstationTab.Ports.SequenceEqual(new[] { 8000, 8020, 8040, 8060 }))
                throw new InvalidOperationException("The workstation port list must match the designer's model rows.");
            for (int i = 0; i < WorkstationTab.Ports.Length; i++)
            {
                int slot = i;
                _slotModels[i] = models[i];
                _slotAddresses[i] = addresses[i];
                _slotStatus[i] = statuses[i];
                _slotSizes[i] = sizes[i];
                _slotModels[i].Enter += (_, _) => SelectPort(slot);
                _slotAddresses[i].Enter += (_, _) => SelectPort(slot);
                selects[i].Click += async (_, _) => await RunAsync(async token =>
                {
                    bool changed = _workstation.SelectedSlot != slot;
                    SelectPort(slot);
                    if (changed) await ConnectServerAsync(token);
                    _workstation.BrowseModel(slot);
                });
                loads[i].Click += async (_, _) => await RunAsync(async token =>
                {
                    bool changed = _workstation.SelectedSlot != slot;
                    SelectPort(slot);
                    if (changed) await ConnectServerAsync(token);
                    await LoadModelAsync(slot, token);
                });
                unloads[i].Click += async (_, _) => await RunAsync(async token =>
                {
                    bool wasSelected = _workstation.SelectedSlot == slot;
                    if (!await _workstation.UnloadAsync(slot)) return;
                    if (wasSelected) _chat.NewChat();
                    await _chat.RefreshAsync(token);
                });
            }
        }

        private void SelectPort(int slot) => _workstation.SelectSlot(slot);

        internal async Task InitializeAsync(CancellationToken cancellationToken)
        {
            _workstation.Initialize();
            _workstation.ShowStatus();
            _ovms.Initialize();
            _chat.ShowToolStatus();
            await _workstation.CheckAsync(cancellationToken);
            await _chat.RefreshAsync(cancellationToken);
        }

        private async void Form1_Shown(object? sender, EventArgs e) => await RunAsync(InitializeAsync);

        private async void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_canClose) return;
            e.Cancel = true;
            if (_closing) return;
            _closing = true;
            _operation?.Cancel();
            Enabled = false;
            try
            {
                await _running;
                _serverStatusTimer.Stop();
                _serverStatusTimer.Dispose();
                await _workstation.DisposeAsync();
                _downloads.Dispose();
            }
            catch (Exception ex)
            {
                // An exception here would escape this async void handler and crash the app instead of closing it.
                AppendOutput($"Error while closing: {ex.Message}");
            }
            finally
            {
                _canClose = true;
                Close();
            }
        }

        // lockTabs is false for chat so the reply stays readable while it streams in.
        private Task RunAsync(Func<CancellationToken, Task> action, bool lockTabs = true)
        {
            if (_operation is not null || _closing) return Task.CompletedTask;
            return _running = ExecuteAsync(action, lockTabs);
        }

        private async Task ExecuteAsync(Func<CancellationToken, Task> action, bool lockTabs)
        {
            using var cancellation = new CancellationTokenSource();
            _operation = cancellation;
            tabMain.Enabled = !lockTabs;
            btnCancelActivity.Enabled = true;
            lblActivityStatus.Text = "Working...";
            progressActivity.Style = ProgressBarStyle.Marquee;
            try { await action(cancellation.Token); }
            catch (OperationCanceledException) { AppendOutput("Canceled."); }
            catch (Exception ex) { AppendOutput($"Error: {ex.Message}"); }
            finally
            {
                _operation = null;
                tabMain.Enabled = true;
                btnCancelActivity.Enabled = false;
                progressActivity.Style = ProgressBarStyle.Blocks;
                lblActivityStatus.Text = "Ready";
            }
        }

        private void Run(Action action) => _ = RunAsync(_ => { action(); return Task.CompletedTask; });

        private void tabMain_SelectedIndexChanged(object? sender, EventArgs e) => UpdateOutputVisibility();

        private void UpdateOutputVisibility()
        {
            bool isChat = tabMain.SelectedTab == tabChat;
            mainSplit.Panel2Collapsed = isChat;
            lblTitle.Visible = !isChat;
            lblSubtitle.Visible = !isChat;
            mainLayout.RowStyles[0].Height = isChat ? 0 : 34;
            mainLayout.RowStyles[1].Height = isChat ? 0 : 28;
        }

        private void AppendOutput(string message)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired) { BeginInvoke(() => AppendOutput(message)); return; }
            txtOutput.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            txtOutput.SelectionStart = txtOutput.TextLength;
            txtOutput.ScrollToCaret();
        }

        private Uri GetServerAddress() => _workstation.Address;
        private int? GetContextTokens(Uri address) => _workstation.ContextTokensFor(address);

        private async Task LoadModelAsync(int slot, CancellationToken cancellationToken)
        {
            await _workstation.LoadAsync(slot, cancellationToken);
            _chat.NewChat();
            await _chat.RefreshAsync(cancellationToken);
        }

        private async Task ConnectServerAsync(CancellationToken cancellationToken)
        {
            await _workstation.ConnectAsync(cancellationToken);
            await _chat.RefreshAsync(cancellationToken);
        }

        private async void btnConnectServer_Click(object? sender, EventArgs e) => await RunAsync(ConnectServerAsync);

        private void btnBrowseModelRoot_Click(object? sender, EventArgs e) => Run(_workstation.BrowseRoot);
        private void txtModelRoot_Leave(object? sender, EventArgs e) => Run(_workstation.SaveRoot);
        private void txtModelRoot_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Run(_workstation.SaveRoot);
        }
        private void btnBrowseOvmsExecutable_Click(object? sender, EventArgs e)
        {
            string current = txtOvmsExecutable.Text.Trim();
            using OpenFileDialog dialog = new()
            {
                Title = "Select the OVMS program",
                Filter = "OVMS executable|ovms.exe|Executables|*.exe|All files|*.*",
                InitialDirectory = File.Exists(current) ? Path.GetDirectoryName(current) : null,
                FileName = File.Exists(current) ? Path.GetFileName(current) : "ovms.exe",
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            txtOvmsExecutable.Text = dialog.FileName;
            _ovms.SavePathSettingsFromBrowse();
        }

        private void btnBrowseOvmsPythonPath_Click(object? sender, EventArgs e) => BrowseSettingFolder(
            txtOvmsPythonPath, "Select the Python DLL folder");

        private void btnBrowseOvmsExportToolsPath_Click(object? sender, EventArgs e)
        {
            string current = txtOvmsExportToolsPath.Text.Trim();
            using OpenFileDialog dialog = new()
            {
                Title = "Select the installed Optimum CLI",
                Filter = "Optimum CLI|optimum-cli.exe",
                InitialDirectory = File.Exists(current) ? Path.GetDirectoryName(current) : null,
                FileName = "optimum-cli.exe",
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            txtOvmsExportToolsPath.Text = dialog.FileName;
            _ovms.SavePathSettingsFromBrowse();
        }

        private void BrowseSettingFolder(TextBox target, string description)
        {
            using FolderBrowserDialog dialog = new()
            {
                Description = description,
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true,
                SelectedPath = Directory.Exists(target.Text.Trim()) ? target.Text.Trim() : string.Empty,
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            target.Text = dialog.SelectedPath;
            _ovms.SavePathSettingsFromBrowse();
        }

        private void btnBrowseWebSearchKey_Click(object? sender, EventArgs e)
        {
            string current = txtWebSearchKey.Text.Trim();
            string? currentDirectory = Path.GetDirectoryName(current);
            using OpenFileDialog dialog = new()
            {
                Title = "Select the web search key file",
                Filter = "Web search key file|*.txt|Text files|*.txt|All files|*.*",
                InitialDirectory = File.Exists(current) ? currentDirectory :
                    Directory.Exists(currentDirectory) ? currentDirectory : AppFiles.GetProjectDirectory(),
                FileName = File.Exists(current) ? Path.GetFileName(current) : WebTools.KeyFileName,
                CheckFileExists = true,
            };
            if (dialog.ShowDialog(this) == DialogResult.OK) Run(() => SetWebSearchKeyFile(dialog.FileName));
        }

        private void btnCreateWebSearchKey_Click(object? sender, EventArgs e) => Run(CreateWebSearchKeyFile);

        private void CreateWebSearchKeyFile()
        {
            string current = txtWebSearchKey.Text.Trim();
            string? currentDirectory = Path.GetDirectoryName(current);
            using SaveFileDialog dialog = new()
            {
                Title = "Create a web search key file",
                Filter = "Web search key file|*.txt|Text files|*.txt|All files|*.*",
                InitialDirectory = Directory.Exists(currentDirectory) ? currentDirectory : AppFiles.GetProjectDirectory(),
                FileName = WebTools.KeyFileName,
                OverwritePrompt = false,
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (File.Exists(dialog.FileName))
            {
                MessageBox.Show(this, "The selected file already exists and was not overwritten.",
                    "Web search key file", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (StreamWriter writer = new(new FileStream(dialog.FileName, FileMode.CreateNew, FileAccess.Write, FileShare.None)))
            {
                writer.WriteLine("Serper Search API-Key: ");
                writer.WriteLine("Brave Search API-Key: ");
            }
            SetWebSearchKeyFile(dialog.FileName);
            AppendOutput($"Created blank web search key file: {dialog.FileName}");
        }

        private void SetWebSearchKeyFile(string path)
        {
            string fullPath = Path.GetFullPath(path);
            AppFiles.SaveWorkbenchValue("webSearchKeyFile", fullPath);
            txtWebSearchKey.Text = fullPath;
            _chat.UpdateWebTools(WebTools.Load(fullPath));
        }

        private void cboWorkstationTarget_SelectedIndexChanged(object? sender, EventArgs e) => _workstation?.UpdateTarget();
        private async void btnCheckWorkstation_Click(object? sender, EventArgs e) => await RunAsync(_workstation.CheckAsync);
        private async void btnChatRefresh_Click(object? sender, EventArgs e) => await RunAsync(_chat.RefreshAsync);
        private async void btnChatNew_Click(object? sender, EventArgs e)
        {
            // Clearing the history while a reply is still using it would corrupt that reply: stop it first.
            if (_chat.IsReplying)
            {
                _operation?.Cancel();
                await _running;
            }
            _chat.NewChat();
        }
        private void btnChatAttach_Click(object? sender, EventArgs e) => _chat.AttachImages();
        private void btnChatFolder_Click(object? sender, EventArgs e) => _chat.ChooseFolder();
        private void btnChatFolderClear_Click(object? sender, EventArgs e) => _chat.ClearFolder();
        private async void btnChatSend_Click(object? sender, EventArgs e)
        {
            if (_chat.IsReplying) { _operation?.Cancel(); return; }
            await RunAsync(_chat.SendAsync, lockTabs: false);
        }
        private async void txtChatInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && _chat.IsReplying)
            {
                e.SuppressKeyPress = true;
                _operation?.Cancel();
                return;
            }
            if (e.KeyCode != Keys.Enter || e.Shift) return;
            e.SuppressKeyPress = true;
            if (_chat.IsReplying) return;
            await RunAsync(_chat.SendAsync, lockTabs: false);
        }
        private async void btnFindDownloadAddress_Click(object? sender, EventArgs e) => await RunAsync(_downloads.FindAsync);
        private async void btnDownload_Click(object? sender, EventArgs e) => await RunAsync(_downloads.DownloadAsync);
        private async void btnPullFromDownloads_Click(object? sender, EventArgs e) => await RunAsync(SendToOvmsPullAsync);

        private async Task SendToOvmsPullAsync(CancellationToken cancellationToken)
        {
            _ovms.PrefillSource(_downloads.GetSourceModel());
            tabMain.SelectedTab = tabOvmsPull;
            var advice = await _downloads.GetAdviceAsync(cancellationToken);
            if (advice is null || !advice.CanPull)
            {
                AppendOutput(advice?.Message ?? "No OVMS Pull recommendation is available. Check the settings before starting.");
                return;
            }
            _ovms.Prefill(advice);
        }
        private void cboOvmsSourceModel_SelectedIndexChanged(object? sender, EventArgs e) => _ovms?.SelectPreset();
        private void cboOvmsSourceModel_TextChanged(object? sender, EventArgs e) => _ovms?.SelectPreset();
        private void btnPreviewOvmsPull_Click(object? sender, EventArgs e) => Run(_ovms.Preview);
        private async void btnCheckOvmsVersions_Click(object? sender, EventArgs e) => await RunAsync(_ovms.CheckAsync);
        private async void btnRunOvmsPull_Click(object? sender, EventArgs e) => await RunAsync(_ovms.StartAsync);
        private void btnCancelActivity_Click(object? sender, EventArgs e) => _operation?.Cancel();
        private void btnClearOutput_Click(object? sender, EventArgs e) => txtOutput.Clear();

        private void btnHelp_Click(object? sender, EventArgs e) => AppendOutput(tabMain.SelectedTab?.Name switch
        {
            "tabWorkstation" => "Choose a model target and enter a URL in the desired row. Select lists model folders ending in -ov, models pulled with OVMS Pull, and .gguf files under the main model folder; you can also type the full path of a .gguf file. GGUF models need OVMS 2026.5.1 or newer (the automatic install provides it) and are text only. Select a KV size and precision before loading a text-generation model. Auto (default) lets OpenVINO choose the KV precision; explicit choices are f16, u8, and u4. Auto memory estimates conservatively assume f16. The 4k, 8k, 16k, 32k, 64k, and 128k sizes reserve cache for that context; 256k - Native Max uses the model's configured maximum and targets a 5 GB cache when GPU memory allows. Cache size is limited by available GPU memory, and the model's native context remains the maximum for a single conversation. Load starts OVMS bound to localhost or the IP address assigned to this workstation, using the URL's port. Use Connect for an already-running server on another machine. Each Unload button stops only its own app-started model.",
            "tabChat" => "Type a message and press Enter or Send (Shift+Enter adds a new line). Chat discovers models from the Workstation OVMS servers. Add Images sends pictures to vision models. New Chat forgets the conversation. Cancel stops a reply. With 'Let the model use tools' on, the model can search the web and read pages. Working Folder lets it list, read, and write files in that folder and its subfolders without asking; anything outside asks you first. With a Working Folder the model can also run commands there; each command asks you first unless 'Run commands without asking' is checked.",
            "tabDownloads" => "Enter a Hugging Face model name such as Qwen/Qwen2.5-VL-7B-Instruct, or paste a Hugging Face/direct file URL. Find lists files and recommends Download or OVMS Pull; Download saves them under the main model folder. Convert with OVMS Pull fills in the OVMS Pull tab for original (.safetensors) or GGUF models, which creates the files OVMS needs. Cancel stops the current operation.",
            "tabOvmsPull" => "Choose a source and settings. Preview shows the command; Start Pull checks dependencies and opens Command Prompt. Defaults are in ovms-settings.json.",
            "tabSetting" => "Leave OVMS program and Python DLL folder blank to download OVMS automatically when needed. To use a newer installation, select its ovms.exe and matching Python folder. Set the export tools folder separately for Hugging Face exports. Select a WebSearchKey.txt file for Brave or Serper search keys, or create a blank template.",
            _ => "Chat is docked on the right. Type a message and press Enter or Send (Shift+Enter adds a new line). Add Images sends pictures to vision models. New Chat forgets the conversation. Cancel stops a reply. Tools, working-folder access, and command permissions are configured in the chat pane.",
        });
    }
}
