using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using WorkStationC_;

internal static class Checks
{
    private static int _passed;
    private static bool _render;

    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("--model_path"))
        {
            RunFakeOvmsAsync(args).GetAwaiter().GetResult();
            return;
        }
        _render = args.Contains("--render");
        ApplicationConfiguration.Initialize();
        using ApplicationContext context = new();
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        SynchronizationContext.Current!.Post(async _ =>
        {
            try
            {
                if (args.SequenceEqual(new[] { "--pull-transfer-only" }))
                {
                    await CheckDownloadAddressesAsync();
                    await CheckPullTransferAsync();
                }
                else if (args.SequenceEqual(new[] { "--phi-terminators-only" }))
                {
                    CheckPhiEndTokens();
                }
                else if (args.SequenceEqual(new[] { "--gguf-only" }))
                {
                    CheckGgufFiles();
                }
                else if (args.Length == 2 && args[0] == "--ovms-install-live")
                {
                    // Downloads the real OVMS release into the given folder.
                    await OvmsInstaller.InstallReleaseAsync(args[1], Console.WriteLine, CancellationToken.None);
                    Check(File.Exists(Path.Combine(args[1], "ovms", "ovms.exe")), "The OVMS release downloads, verifies, and installs");
                }
                else if (args.Length == 4 && args[0] == "--gguf-live")
                {
                    await CheckGgufLoadAsync(args[1], args[2], args[3]);
                }
                else if (args.SequenceEqual(new[] { "--ovms-slots-only" }))
                {
                    await CheckOvmsSlotsAsync();
                }
                else if (args.SequenceEqual(new[] { "--file-tool-results-only" }))
                {
                    await ToolCallingChecks.RunFileToolResultChecksAsync();
                }
                else if (args.SequenceEqual(new[] { "--tool-calling-only" }))
                {
                    await ToolCallingChecks.RunAsync();
                }
                else if (args.SequenceEqual(new[] { "--image-generation-only" }))
                {
                    await CheckImageGenerationAsync();
                }
                else
                {
                    await RunAsync();
                    if (args.Length == 2) await CheckChatModelAsync(args[0], args[1]);
                }
                Console.WriteLine($"PASS: {_passed} checks");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                Environment.ExitCode = 1;
            }
            finally { context.ExitThread(); }
        }, null);
        Application.Run(context);
    }

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        _passed++;
        Console.WriteLine("PASS: " + description);
    }

    private static async Task RunFakeOvmsAsync(string[] args)
    {
        string Value(string key) => args[Array.IndexOf(args, key) + 1];
        string modelName = Value("--model_name");
        if (modelName == "fail") throw new InvalidOperationException("Simulated OVMS startup failure");
        int port = int.Parse(Value("--rest_port"));
        string bindAddress = Value("--rest_bind_address");
        using HttpListener listener = new();
        string listenerAddress = bindAddress == "0.0.0.0" ? "127.0.0.1" : bindAddress;
        listener.Prefixes.Add(new UriBuilder(Uri.UriSchemeHttp, listenerAddress, port).Uri.ToString());
        listener.Start();
        while (true)
        {
            HttpListenerContext request = await listener.GetContextAsync();
            string json = request.Request.Url!.AbsolutePath == "/v3/models"
                ? JsonSerializer.Serialize(new { data = new[] { new { id = modelName } } })
                : JsonSerializer.Serialize(new Dictionary<string, object>
                {
                    [modelName] = new { model_version_status = new[] { new { state = "AVAILABLE" } } },
                });
            byte[] data = Encoding.UTF8.GetBytes(json);
            request.Response.ContentType = "application/json";
            await request.Response.OutputStream.WriteAsync(data);
            request.Response.Close();
        }
    }

    // Writes a GGUF file holding only a header. A value is text, a whole number, or a list of numbers or text.
    private static void WriteGguf(string path, params (string Key, object Value)[] values)
    {
        using BinaryWriter writer = new(File.Create(path));
        void Text(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            writer.Write((ulong)bytes.Length);
            writer.Write(bytes);
        }
        writer.Write("GGUF"u8);
        writer.Write(3u);
        writer.Write(0UL);
        writer.Write((ulong)values.Length);
        foreach (var (key, value) in values)
        {
            Text(key);
            if (value is string text) { writer.Write(8u); Text(text); }
            else if (value is int number) { writer.Write(4u); writer.Write(number); }
            else if (value is int[] numbers)
            {
                writer.Write(9u); writer.Write(5u); writer.Write((ulong)numbers.Length);
                foreach (int item in numbers) writer.Write(item);
            }
            else if (value is string[] items)
            {
                writer.Write(9u); writer.Write(8u); writer.Write((ulong)items.Length);
                foreach (string item in items) Text(item);
            }
        }
    }

    private static void CheckGgufFiles()
    {
        string root = Path.Combine(AppFiles.GetProjectDirectory(), "session-state", "gguf-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string llama = Path.Combine(root, "Llama model.gguf");
            // The token list comes first to show that long lists are stepped over correctly.
            WriteGguf(llama, ("tokenizer.ggml.tokens", new[] { "a", "bc", "" }), ("general.architecture", "llama"), ("general.type", "model"),
                ("llama.block_count", 32), ("llama.context_length", 32768), ("llama.embedding_length", 4096),
                ("llama.attention.head_count", 32), ("llama.attention.head_count_kv", 8));
            Check(ModelMemory.NativeContextTokens(llama) == 32768 && ModelMemory.BytesPerToken(llama, 16) == 131072 &&
                ModelMemory.BytesPerToken(llama, 8) == 65536 && ModelMemory.ContextTokens(llama, 1, 16) == 8192,
                "GGUF context length and KV-cache memory come from the file header");
            string hybrid = Path.Combine(root, "hybrid.gguf");
            WriteGguf(hybrid, ("general.architecture", "qwen35moe"), ("qwen35moe.block_count", 41), ("qwen35moe.nextn_predict_layers", 1),
                ("qwen35moe.full_attention_interval", 4), ("qwen35moe.embedding_length", 2048), ("qwen35moe.attention.head_count", 16),
                ("qwen35moe.attention.head_count_kv", 2), ("qwen35moe.attention.key_length", 256), ("qwen35moe.attention.value_length", 256));
            Check(ModelMemory.BytesPerToken(hybrid, 16) == 10 * 2 * 512 * 2, "GGUF KV-cache memory counts only the full-attention layers");
            string perLayer = Path.Combine(root, "per-layer.gguf");
            WriteGguf(perLayer, ("general.architecture", "lfm2"), ("lfm2.block_count", 3), ("lfm2.embedding_length", 64),
                ("lfm2.attention.head_count", 4), ("lfm2.attention.head_count_kv", new[] { 0, 2, 0 }));
            Check(ModelMemory.BytesPerToken(perLayer, 16) == 2 * 32 * 2, "GGUF KV-cache memory accepts a head count for each layer");
            string weights = Path.Combine(root, "weights.gguf");
            WriteGguf(weights, ("general.architecture", "llama"));
            using (BinaryWriter writer = new(File.OpenWrite(weights)))
            {
                writer.Seek(8, SeekOrigin.Begin);
                writer.Write(1UL); // One 256 x 1000 Q6_K tensor named "w".
                writer.Seek(0, SeekOrigin.End);
                writer.Write(1UL); writer.Write((byte)'w'); writer.Write(2u); writer.Write(256UL); writer.Write(1000UL); writer.Write(14u); writer.Write(0UL);
            }
            Check(GgufFile.GetMemoryBytes(weights) == 316800, "GGUF memory use counts unpacked weights plus the 10% OVMS adds");
            string projector = Path.Combine(root, "projector.gguf");
            WriteGguf(projector, ("general.architecture", "clip"), ("general.type", "mmproj"));
            Check(GgufFile.TryRead(projector) is { IsCompanion: true } && GgufFile.TryRead(llama) is { IsCompanion: false },
                "A vision projector is recognized as a companion file");
            string damaged = Path.Combine(root, "damaged.gguf");
            File.WriteAllBytes(damaged, File.ReadAllBytes(llama)[..60]);
            Check(GgufFile.TryRead(damaged) is null && ModelMemory.NativeContextTokens(damaged) is null && ModelMemory.BytesPerToken(damaged, 16) is null,
                "A damaged GGUF header is reported as unknown");

            var arguments = OvmsServer.BuildArguments(llama, "llama model", "text_generation", "GPU.0", new Uri("http://127.0.0.1:8000"));
            Check(arguments.Take(4).SequenceEqual(new[] { "--model_path", root, "--gguf_filename", "Llama model.gguf" }) &&
                OvmsServer.ChatParserArguments(llama, "llama model").Count == 0,
                "OVMS receives a GGUF model as its folder and file name, and chooses the parsers itself");
            Check(!OvmsServer.BuildArguments(root, "folder", "text_generation", "GPU.0", new Uri("http://127.0.0.1:8000")).Contains("--gguf_filename"),
                "Model folders are still passed to OVMS without a GGUF file name");

            string models = Path.Combine(root, "models");
            void Add(string relative, int size = 1)
            {
                string path = Path.Combine(models, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllBytes(path, new byte[size]);
            }
            Add("top.gguf");
            Add(@"repo\main\a-Q4.gguf");
            Add(@"repo\main\a-Q8.gguf");
            Add(@"repo\main\mmproj-a.gguf");
            Add(@"split\big-00001-of-00002.gguf", 3);
            Add(@"split\big-00002-of-00002.gguf", 4);
            Add(@"owner\pulled-gguf\graph.pbtxt");
            Add(@"owner\pulled-gguf\b.gguf");
            Add(@"owner\pulled\graph.pbtxt");
            Add(@"native-ov\graph.pbtxt");
            string[] found = WorkstationTab.FindModels(models);
            Check(found.SequenceEqual(new[] { "native-ov", @"owner\pulled", @"owner\pulled-gguf\b.gguf", @"repo\main\a-Q4.gguf",
                @"repo\main\a-Q8.gguf", @"split\big-00001-of-00002.gguf", "top.gguf" }),
                "Select lists each GGUF model once, without projectors or later split parts: " + string.Join(", ", found));
            Check(WorkstationTab.GetWeightBytes(Path.Combine(models, @"split\big-00001-of-00002.gguf")) == 7 &&
                WorkstationTab.GetWeightBytes(Path.Combine(models, @"repo\main\a-Q4.gguf")) == 1,
                "GGUF size counts all parts of a split model but not other files in the folder");
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    // Loads a real GGUF file with a real OVMS through the Workstation tab, then asks it one question.
    private static async Task CheckGgufLoadAsync(string model, string device, string ovms)
    {
        string configPath = AppFiles.GetWorkbenchConfigPath();
        string? config = File.Exists(configPath) ? File.ReadAllText(configPath) : null;
        using Form1 form = new();
        _ = form.Handle;
        T Control<T>(string name) where T : Control => form.Controls.Find(name, true).OfType<T>().Single();
        var workstation = (WorkstationTab)typeof(Form1).GetField("_workstation", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        async Task ClickAsync(string name)
        {
            typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Control<Button>(name), [EventArgs.Empty]);
            await (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        }
        try
        {
            Control<TextBox>("txtOvmsExecutable").Text = ovms;
            Control<TextBox>("txtOvmsPythonPath").Text = string.Empty;
            await workstation.CheckAsync(CancellationToken.None);
            var target = Control<ComboBox>("cboWorkstationTarget");
            if (!target.Items.Contains(device)) target.Items.Add(device);
            target.SelectedItem = device;
            Control<TextBox>("address8060").Text = "http://localhost:8260";
            Control<TextBox>("model8060").Text = model;
            await ClickAsync("load8060");
            string output = Control<RichTextBox>("txtOutput").Text;
            Console.WriteLine(string.Join(Environment.NewLine, output.Split('\n').Where(line => !line.Contains("OVMS: ")).Select(line => line.TrimEnd())));
            Check(Control<Label>("status8060").Text == "Running", "The GGUF model loads and replies");
            using HttpClient client = new() { Timeout = TimeSpan.FromMinutes(5) };
            using var response = await client.PostAsJsonAsync("http://127.0.0.1:8260/v3/chat/completions", new
            {
                model = Path.GetFileNameWithoutExtension(model).ToLowerInvariant(),
                max_tokens = 40,
                messages = new[] { new { role = "user", content = "What is the capital of France?" } },
            });
            Console.WriteLine(await response.Content.ReadAsStringAsync());
            Check(response.IsSuccessStatusCode, "The GGUF model answers under its file name");
        }
        finally
        {
            await workstation.DisposeAsync();
            if (config is not null) File.WriteAllText(configPath, config);
            else if (File.Exists(configPath)) File.Delete(configPath);
        }
    }

    private static async Task CheckOvmsSlotsAsync()
    {
        string root = Path.Combine(AppFiles.GetProjectDirectory(), "session-state", "ovms-slots-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string configPath = AppFiles.GetWorkbenchConfigPath();
        string? config = File.Exists(configPath) ? File.ReadAllText(configPath) : null;
        using Form1 form = new();
        _ = form.Handle;
        T Control<T>(string name) where T : Control => form.Controls.Find(name, true).OfType<T>().Single();
        var workstation = (WorkstationTab)typeof(Form1).GetField("_workstation", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        Task Running() => (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        async Task ClickAsync(string name)
        {
            typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Control<Button>(name), [EventArgs.Empty]);
            await Running();
        }
        string MakeModel(string name)
        {
            string folder = Path.Combine(root, name);
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "model.gguf"), "fixture");
            return folder;
        }
        static bool IsPortListening(IPAddress address, int port)
        {
            using Socket probe = new(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            try { probe.Connect(new IPEndPoint(address, port)); return true; }
            catch (SocketException) { return false; }
        }
        try
        {
            using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(90));
            Control<TextBox>("txtOvmsExecutable").Text = Environment.ProcessPath!;
            var target = Control<ComboBox>("cboWorkstationTarget");
            target.Items.Add("CPU");
            target.SelectedIndex = 0;
            var kvCacheSize = Control<ComboBox>("cboKvCacheSize");
            Check(kvCacheSize.Items.Cast<object>().Select(item => item.ToString()).SequenceEqual(
                new[] { "4k", "8k", "16k", "32k", "64k", "128k", "256k - Native Max" }) && kvCacheSize.Text == "256k - Native Max",
                "The Workstation KV selector offers the requested sizes and defaults to Native Max");
            var kvCachePrecision = Control<ComboBox>("cboKvCachePrecision");
            Check(kvCachePrecision.Items.Cast<object>().Select(item => item.ToString()).SequenceEqual(
                new[] { "Auto", "f16", "u8", "u4" }) && kvCachePrecision.Text == "Auto",
                "The Workstation KV precision selector offers Auto, f16, u8, and u4 and defaults to Auto");
            Check(ModelMemory.CacheGigabytesForContext(64UL << 30, 8UL << 30, 32_768, 32 * 1024) == 1 &&
                ModelMemory.CacheGigabytesForContext(64UL << 30, 8UL << 30, 32_768, 64 * 1024) == 2 &&
                ModelMemory.CacheGigabytesForContext(8UL << 30, 2UL << 30, 32_768, 256 * 1024) == 4,
                "KV presets size the cache for the selected context and cap it to available GPU memory");
            Check(ModelMemory.CacheGigabytesForContext(32UL << 30, 18UL << 30, 10_240, 256 * 1024,
                    ModelMemory.NativeMaxCacheGigabytes) == 5 &&
                ModelMemory.CacheGigabytesForContext(8UL << 30, 2UL << 30, 10_240, 256 * 1024,
                    ModelMemory.NativeMaxCacheGigabytes) == 4,
                "Native Max targets a 5 GB cache when memory allows and respects the available-memory cap");
            string contextModel = Path.Combine(root, "native-context");
            Directory.CreateDirectory(contextModel);
            File.WriteAllText(Path.Combine(contextModel, "config.json"), JsonSerializer.Serialize(new
            {
                text_config = new
                {
                    max_position_embeddings = 131072,
                    num_hidden_layers = 2,
                    num_attention_heads = 4,
                    num_key_value_heads = 2,
                    head_dim = 8,
                },
            }));
            Check(ModelMemory.NativeContextTokens(contextModel) == 131072,
                "Native Max uses the context length from a nested model config");
            Check(ModelMemory.BytesPerToken(contextModel, 16) == 128 &&
                ModelMemory.BytesPerToken(contextModel, 8) == 64 &&
                ModelMemory.BytesPerToken(contextModel, 4) == 32,
                "KV-cache memory estimates match the selected f16, u8, or u4 precision");
            string graphModel = Path.Combine(root, "memory-graph");
            Directory.CreateDirectory(graphModel);
            string graphPath = Path.Combine(graphModel, "graph.pbtxt");
            File.WriteAllText(graphPath, "cache_size: 0\nplugin_config: '{\"DEVICE_TYPE\":\"GPU\"}'\n");
            string? graphChange = OvmsGraph.SetMemory(graphModel, 4, "u4");
            string graphText = File.ReadAllText(graphPath);
            Check(graphChange is not null && graphText.Contains("cache_size: 4") && graphText.Contains("\"KV_CACHE_PRECISION\":\"u4\""),
                "OVMS graph settings apply the selected cache size and precision");
            graphChange = OvmsGraph.SetMemory(graphModel, 4, "f16");
            graphText = File.ReadAllText(graphPath);
            Check(graphChange is not null && graphText.Contains("\"KV_CACHE_PRECISION\":\"f16\""),
                "OVMS graph settings use the supported f16 precision name");
            graphChange = OvmsGraph.SetMemory(graphModel, 4, null);
            graphText = File.ReadAllText(graphPath);
            Check(graphChange is not null && !graphText.Contains("KV_CACHE_PRECISION"),
                "Auto removes an existing graph precision override");
            string autoGraphText = graphText;
            graphChange = OvmsGraph.SetMemory(graphModel, 4, null);
            Check(graphChange == string.Empty && File.ReadAllText(graphPath) == autoGraphText,
                "Auto leaves graphs unchanged when no precision override exists");
            Check(WorkstationTab.Ports.All(port => Control<TextBox>($"address{port}").Text == $"http://localhost:{port}"),
                "Each model row shows its default full server URL");
            var modelGrid = Control<TableLayoutPanel>("modelPortLayout");
            var modelRoot = Control<TableLayoutPanel>("modelRootLayout");
            Check(modelGrid.ColumnCount == 7 && modelGrid.RowCount == WorkstationTab.Ports.Length &&
                modelRoot.GetColumnSpan(modelGrid) == modelRoot.ColumnCount &&
                WorkstationTab.Ports.Select((port, row) =>
                    modelGrid.GetControlFromPosition(0, row) == Control<TextBox>($"model{port}") &&
                    modelGrid.GetControlFromPosition(1, row) == Control<TextBox>($"address{port}") &&
                    modelGrid.GetControlFromPosition(2, row) == Control<Label>($"status{port}") &&
                    modelGrid.GetControlFromPosition(3, row) == Control<Button>($"select{port}") &&
                    modelGrid.GetControlFromPosition(4, row) == Control<Label>($"size{port}") &&
                    modelGrid.GetControlFromPosition(5, row) == Control<Button>($"load{port}") &&
                    modelGrid.GetControlFromPosition(6, row) == Control<Button>($"unload{port}") &&
                    form.Controls.Find($"port{port}", true).Length == 0).All(matches => matches),
                "The full-width designer grid contains the expected controls in each model row");
            int[] order = [2, 0, 3, 1];
            foreach (int i in order)
            {
                int port = WorkstationTab.Ports[i];
                Check(Control<Button>($"select{port}").Text == "Select" && Control<Button>($"unload{port}").Text == "Unload",
                    $"Port {port} has its own controls");
                TextBox model = Control<TextBox>($"model{port}");
                model.Text = MakeModel("model" + i);
                typeof(WorkstationTab).GetMethod("SaveModelSelection", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(workstation, [i]);
                Check(Control<Label>($"size{port}").Text == "7 B", $"Port {port} shows the selected model's approximate weight size");
                await ClickAsync($"load{port}");
                Check(workstation.Address.Port == port && workstation.SelectedSlot == i &&
                    Control<Label>($"status{port}").Text == "Running", $"Load button starts the selected model on port {port}");
            }
            for (int i = 0; i < 4; i++)
            {
                int port = WorkstationTab.Ports[i];
                string? state = await OvmsServer.GetModelStateAsync(new Uri($"http://127.0.0.1:{port}/"), "model" + i, timeout.Token);
                Check(state == "AVAILABLE" && Control<TextBox>($"model{port}").Text == Path.Combine(root, "model" + i),
                    $"Port {port} retains its running and selected model");
            }
            string[] chatModels = Control<ComboBox>("cboChatModel").Items.Cast<object>().Select(item => item.ToString()!).ToArray();
            Check(chatModels.Length == 4 && Enumerable.Range(0, 4).All(i => chatModels.Contains("model" + i)),
                $"Chat lists every model running in the workstation rows (found: {string.Join(", ", chatModels)})");
            Control<RichTextBox>("txtChatTranscript").Text = "old conversation";
            workstation.SelectSlot(2);
            await ClickAsync("btnConnectServer");
            Check(workstation.Address.Port == 8040 && Control<ComboBox>("cboChatModel").Text == "model2" &&
                Control<RichTextBox>("txtChatTranscript").Text.Length == 0, "Connecting the selected row switches Chat and clears its old conversation");
            await ClickAsync("unload8020");
            Check(Control<Label>("status8020").Text == "Stopped" && Control<Label>("status8000").Text == "Running" &&
                workstation.Address.Port == 8040 && Control<ComboBox>("cboChatModel").Text == "model2",
                "Unloading another row leaves the selected server and other models running");
            Control<TextBox>("model8020").Text = Path.Combine(root, "model0");
            await ClickAsync("load8020");
            string[] remainingChatModels = Control<ComboBox>("cboChatModel").Items.Cast<object>().Select(item => item.ToString()!).ToArray();
            Check(Control<Label>("status8020").Text == "Stopped" && Control<Label>("status8000").Text == "Running" &&
                Control<RichTextBox>("txtOutput").Text.Contains("This model is already running") && remainingChatModels.Length == 3 &&
                !remainingChatModels.Contains("model1"),
                "Duplicate load is rejected while Chat keeps the other running models available");
            Control<TextBox>("model8020").Text = MakeModel("fail");
            await ClickAsync("load8020");
            Check(Control<Label>("status8020").Text == "Stopped" && Control<Label>("status8000").Text == "Running" &&
                Control<RichTextBox>("txtOutput").Text.Contains("OVMS stopped"), "Failed load is reported without stopping other models");
            Control<TextBox>("model8020").Text = MakeModel("replacement");
            await ClickAsync("load8020");
            Check(workstation.Address.Port == 8020 && Control<Label>("status8020").Text == "Running", "A row can be loaded again after unload");
            Control<TextBox>("model8020").Text = Path.Combine(root, "model0");
            await ClickAsync("load8020");
            Check(Control<Label>("status8020").Text == "Running" && Control<RichTextBox>("txtOutput").Text.Contains("already has a running model"),
                "Loading an occupied row never replaces its running model");
            Control<RichTextBox>("txtChatTranscript").Text = "conversation";
            await ClickAsync("unload8020");
            Check(Control<Label>("status8020").Text == "Stopped" && Control<Label>("status8040").Text == "Running" &&
                Control<ComboBox>("cboChatModel").Items.Count == 3 && Control<RichTextBox>("txtChatTranscript").Text.Length == 0,
                "Unloading the selected row clears its chat but retains other running models");
            Control<TextBox>("model8020").Text = Path.Combine(root, "replacement");
            await ClickAsync("load8020");
            Control<TextBox>("address8000").Text = "http://example.com";
            await ClickAsync("unload8000");
            Check(Control<Label>("status8000").Text == "Stopped" && Control<Label>("status8040").Text == "Running",
                "Unload stops this app's model even if the row URL has changed");
            workstation.SelectSlot(0);
            await ClickAsync("load8000");
            Check(Control<Label>("status8000").Text == "Stopped" && Control<RichTextBox>("txtOutput").Text.Contains("IP address assigned to this workstation"),
                "Loading on a remote host is rejected with a local-bind explanation");
            workstation.SelectSlot(1);
            Control<TextBox>("address8020").Text = "http://localhost:8123";
            Check(workstation.Address.Host == "localhost" && workstation.Address.Port == 8123, "A row accepts a custom local port");
            Control<TextBox>("address8020").Text = "http://localhost:80";
            Check(workstation.Address.Port == 80, "A row accepts an explicit default HTTP port");
            Control<TextBox>("address8020").Text = "http://192.168.0.22:8020";
            Check(workstation.Address.Host == "192.168.0.22" && workstation.Address.Port == 8020,
                "A row accepts a complete remote IP and port URL");
            Control<TextBox>("address8020").Text = "http://example.com";
            Check(workstation.Address.Host == "example.com" && workstation.Address.Port == 8020, "A hostname without a port retains its row's default port");
            Control<TextBox>("address8060").Text = "192.168.1.25";
            workstation.SelectSlot(3);
            Check(workstation.Address.Host == "192.168.1.25" && workstation.Address.Port == 8060 &&
                Control<TextBox>("address8020").Text == "http://example.com",
                "Rows accept independent hostnames and IP addresses");
            await ClickAsync("unload8020");
            workstation.SelectSlot(1);
            Control<TextBox>("address8020").Text = "http://127.0.0.2:8123";
            Control<TextBox>("model8020").Text = MakeModel("custom-bind-address");
            await ClickAsync("load8020");
            Check(Control<Label>("status8020").Text == "Running",
                "Load starts OVMS on the selected local IP: " + Control<RichTextBox>("txtOutput").Text);
            string? customState = await OvmsServer.GetModelStateAsync(new Uri("http://127.0.0.2:8123/"), "custom-bind-address", timeout.Token);
            Check(customState == "AVAILABLE", "The model API answers on the selected local IP and custom port: " + Control<RichTextBox>("txtOutput").Text);
            workstation.SelectSlot(1);
            await workstation.DisposeAsync();
            for (int i = 0; i < 4; i++)
                Check(!IsPortListening(IPAddress.Loopback, WorkstationTab.Ports[i]),
                    $"Disposal stops port {WorkstationTab.Ports[i]}");
            Check(!IsPortListening(IPAddress.Parse("127.0.0.2"), 8123), "Disposal stops OVMS bound to the selected local IP");
            workstation.SelectSlot(0);
            Control<TextBox>("address8000").Text = "http://0.0.0.0:8123";
            Control<TextBox>("model8000").Text = MakeModel("wildcard-bind");
            var wildcardArguments = OvmsServer.BuildArguments("model", "model", "text_generation", "CPU", new Uri("http://0.0.0.0:8123"));
            Check(wildcardArguments.SkipWhile(argument => argument != "--rest_bind_address").Skip(1).First() == "0.0.0.0" &&
                wildcardArguments.SkipWhile(argument => argument != "--grpc_bind_address").Skip(1).First() == "0.0.0.0",
                "Wildcard binding is passed to OVMS for REST and gRPC");
            await ClickAsync("load8000");
            Check(Control<Label>("status8000").Text == "Running" && workstation.Address.Host == "127.0.0.1" &&
                workstation.GetChatAddresses().Single().Host == "127.0.0.1" &&
                Control<TextBox>("txtServerStatus").Text.Contains("Running (started here)"),
                "A wildcard-bound server uses loopback for local readiness, status, and chat");
            await ClickAsync("btnConnectServer");
            Check(Control<ComboBox>("cboChatModel").Items.Cast<object>().Any(item => item.ToString() == "wildcard-bind"),
                "Connect finds the wildcard-bound model through loopback");
            await ClickAsync("unload8000");
            Control<TextBox>("address8000").Text = "http://localhost";
            using (TcpListener conflict = new(IPAddress.Loopback, 9000))
            {
                conflict.Start();
                await ClickAsync("load8000");
                Check(Control<Label>("status8000").Text == "Stopped" && Control<RichTextBox>("txtOutput").Text.Contains("gRPC port 9000"),
                    "An occupied gRPC port is reported instead of loading on a different row");
            }
            workstation.Initialize();
            workstation.SelectSlot(0);
            TextBox address = Control<TextBox>("address8000");
            Check(WorkstationTab.Ports.All(port => !Control<TextBox>($"address{port}").ReadOnly && Control<TextBox>($"address{port}").Enabled),
                "Every workstation address field is editable");
            address.Text = "http://example.invalid:8123";
            Check(workstation.Address.Host == "example.invalid" && workstation.Address.Port == 8123 &&
                Control<TextBox>("txtServerStatus").Text == "Address changed; use Connect to check the server.",
                "Editing an address updates the selected URL without resolving the hostname");
            typeof(Control).GetMethod("OnLeave", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(address, [EventArgs.Empty]);
            Check(AppFiles.GetWorkbenchValue("workstationAddress8000") == address.Text &&
                Control<TextBox>("txtServerStatus").Text == "Not connected to an app-started server",
                "Leaving the address saves it and refreshes the status");
        }
        finally
        {
            await workstation.DisposeAsync();
            if (config is not null) File.WriteAllText(configPath, config);
            else if (File.Exists(configPath)) File.Delete(configPath);
            Directory.Delete(root, recursive: true);
        }
    }

    private static async Task RunAsync()
    {
        string modelRoot = AppFiles.GetModelRoot();
        string testRoot = Path.Combine(modelRoot, ".workstation-checks-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(testRoot);
        try
        {
            Check(!AppFiles.IsPathUnder(modelRoot + "-other/file.bin", modelRoot), "Sibling paths are outside the model root");
            Check(File.Exists(Path.Combine(AppFiles.GetProjectDirectory(), "ModelStation.csproj")), "Renamed project directory is discovered");
            Check(typeof(Form1).Assembly.GetName().Name == "ModelStation", "Application assembly is named ModelStation");
            using (Form1 form = new()) Check(form.Text == "ModelStation", "Application window is named ModelStation");
            await OvmsInstallerChecks.RunAsync(testRoot, Check);
            CheckPhiEndTokens();
            CheckGgufFiles();
            var bundledPaths = OvmsPull.ResolveOvmsPaths("", "", testRoot);
            Check(bundledPaths.Executable == Path.Combine(testRoot, "ovms", "ovms.exe")
                && bundledPaths.PythonFolder == Path.Combine(testRoot, "ovms", "python"),
                "Blank OVMS settings resolve to the managed distribution");
            string customExecutable = Path.Combine(testRoot, "updated", "ovms.exe");
            var updatedPaths = OvmsPull.ResolveOvmsPaths(customExecutable, "", testRoot);
            Check(updatedPaths.Executable == customExecutable && updatedPaths.PythonFolder == Path.Combine(testRoot, "updated", "python"),
                "A custom OVMS executable uses its own Python folder by default");
            string customPython = Path.Combine(testRoot, "custom-python");
            Check(OvmsPull.ResolveOvmsPaths(customExecutable, customPython, testRoot).PythonFolder == customPython,
                "An explicit OVMS Python override is preserved");
            var settings = OvmsPull.LoadSettings();
            Check(settings.SourceModels.Contains("Qwen/Qwen3-VL-8B-Instruct")
                && settings.Commands.Any(command => command.SourceModel == "Qwen/Qwen3-VL-8B-Instruct"),
                "Qwen3-VL-8B-Instruct is available as an OVMS preset");
            var qwen3VlPreset = settings.Commands.Single(command => command.SourceModel == "Qwen/Qwen3-VL-8B-Instruct");
            Check(qwen3VlPreset.SourceFormat == "HF export" && qwen3VlPreset.Task == "text_generation"
                && qwen3VlPreset.PipelineType == "VLM" && qwen3VlPreset.WeightFormat == "int8",
                "Qwen3-VL-8B-Instruct uses the VLM int8 export settings");
            var qwen3VlArguments = OvmsPull.BuildOvmsPullArguments(qwen3VlPreset.Task, qwen3VlPreset.PipelineType,
                qwen3VlPreset.SourceModel, qwen3VlPreset.GgufFilename, testRoot, qwen3VlPreset.WeightFormat,
                qwen3VlPreset.LogPath, qwen3VlPreset.OverwriteModels, true, false);
            Check(qwen3VlArguments.Contains("--pipeline_type") && qwen3VlArguments.Contains("VLM")
                && qwen3VlArguments.Contains("--weight-format") && qwen3VlArguments.Contains("int8")
                && !qwen3VlArguments.Contains("--gguf_filename"),
                "Qwen3-VL-8B-Instruct generates an HF VLM int8 export command");
            var localSettings = new OvmsPull.OvmsPullDefaults();
            OvmsPull.MergeMissingPresets(localSettings, settings);
            Check(localSettings.SourceModels.Contains("Qwen/Qwen3-VL-8B-Instruct")
                && localSettings.Commands.Any(command => command.SourceModel == "Qwen/Qwen3-VL-8B-Instruct"),
                "New OVMS presets are included when loading local settings");
            Check(settings.Versions.Count == 7 && settings.PipelineType == "VLM", "OVMS version expectations and selected pipeline survive");
            var gguf = OvmsPull.BuildOvmsPullArguments("text_generation", "LM", "owner/model", "model.gguf", testRoot, "int4", "", false, false, true);
            Check(gguf.Contains("--gguf_filename") && !gguf.Contains("--weight-format"), "GGUF pull uses direct-download arguments");
            var export = OvmsPull.BuildOvmsPullArguments("text_generation", "LM", "owner/model", "", testRoot, "int4", "", false, false, false);
            Check(export.Contains("--pipeline_type") && export.Contains("--weight-format") && !export.Contains("--gguf_filename"), "Model export uses pipeline and weight arguments");
            await CheckOvmsStackAsync(testRoot);

            string diffusion = Path.Combine(testRoot, "diffusion");
            Directory.CreateDirectory(diffusion);
            File.WriteAllText(Path.Combine(diffusion, "model_index.json"), "{\"_class_name\":\"StableDiffusionPipeline\"}");
            Check(ModelFiles.ClassifyModelRunPath(diffusion, diffusion, ModelFileKind.OpenVinoGenAiDirectory).RunPath == ModelRunPath.TextToImage,
                "Image-generation models are not classified as chat models");
            string flux3 = Path.Combine(testRoot, "flux3");
            Directory.CreateDirectory(flux3);
            File.WriteAllText(Path.Combine(flux3, "flux3_ov.json"), "{}");
            string compatibilityError = "";
            try { WorkstationTab.CheckModelServerCompatibility(flux3); }
            catch (InvalidOperationException ex) { compatibilityError = ex.Message; }
            Check(compatibilityError.Contains("FastSDCPU") && compatibilityError.Contains("https://github.com/rupeshs/fastsdcpu"),
                "FastSDCPU FLUX.3 exports report an actionable incompatibility");
            File.WriteAllText(Path.Combine(flux3, "model_index.json"), "{}");
            WorkstationTab.CheckModelServerCompatibility(flux3);
            WorkstationTab.CheckModelServerCompatibility(diffusion);
            string vision = Path.Combine(testRoot, "vision");
            Directory.CreateDirectory(vision);
            File.WriteAllText(Path.Combine(vision, "config.json"), "{\"model_type\":\"qwen2_vl\",\"vision_config\":{}}");
            Check(ModelFiles.ClassifyModelRunPath(vision, vision, ModelFileKind.OpenVinoGenAiDirectory).RunPath == ModelRunPath.VisionLanguage,
                "Vision models retain their own loading path");

            await CheckDownloadsAsync(testRoot);
            await CheckDownloadAddressesAsync();
            await CheckPullTransferAsync();
            await CheckServerAsync();
            await CheckLiveStreamingAsync();
            await CheckChatUsageAsync();
            await ToolCallingChecks.RunAsync();
            await CheckImagesAsync();
            await CheckNativeModelReadAsync(testRoot);
            await CheckFormAsync(Path.Combine(testRoot, "relu.xml"));
        }
        finally
        {
            // Delete only this run's uniquely named test directory, never the user's model root.
            string fullPath = Path.GetFullPath(testRoot);
            if (AppFiles.IsPathUnder(fullPath, modelRoot) && Path.GetFileName(fullPath).StartsWith(".workstation-checks-"))
                Directory.Delete(fullPath, recursive: true);
        }
    }

    private static void CheckPhiEndTokens()
    {
        string root = Path.Combine(AppFiles.GetProjectDirectory(), "session-state", "phi-check-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string model = Path.Combine(root, "config.json");
            string template = Path.Combine(root, "chat_template.jinja");
            string tokenizer = Path.Combine(root, "tokenizer_config.json");
            string generation = Path.Combine(root, "generation_config.json");
            File.WriteAllText(model, "{\"model_type\":\"phi3_v\"}");
            File.WriteAllText(template, "{{ message }}<|end|>");
            File.WriteAllText(tokenizer, "{\"added_tokens_decoder\":{\"32000\":{\"content\":\"<|endoftext|>\"},\"32007\":{\"content\":\"<|end|>\"}}}");
            File.WriteAllText(generation, "{\"eos_token_id\":2,\"temperature\":0.7}");
            Check(PhiEndTokens.Update(root), "Phi chat terminators are added to generation config");
            using (var json = JsonDocument.Parse(File.ReadAllText(generation)))
            {
                Check(json.RootElement.GetProperty("eos_token_id").EnumerateArray().Select(id => id.GetInt64())
                    .SequenceEqual(new long[] { 2, 32007, 32000 }) && json.RootElement.GetProperty("temperature").GetDouble() == 0.7,
                    "Phi end IDs retain the original EOS and generation settings");
            }
            OpenVinoRuntime.Configure();
            using (var config = new OpenVinoSharp.GenAI.GenerationConfig(generation))
            {
                config.SetMaxNewTokens(64);
                config.Validate();
            }
            Check(!PhiEndTokens.Update(root), "Phi termination update is idempotent");
            File.WriteAllText(generation, "{\"eos_token_id\":[2,32000,99]}");
            Check(PhiEndTokens.Update(root), "Phi adds a missing end marker to an EOS array");
            using (var json = JsonDocument.Parse(File.ReadAllText(generation)))
                Check(json.RootElement.GetProperty("eos_token_id").EnumerateArray().Select(id => id.GetInt64())
                    .SequenceEqual(new long[] { 2, 32000, 99, 32007 }), "Existing EOS arrays keep their order and IDs");
            File.WriteAllText(template, "{{ message }}");
            string unchanged = File.ReadAllText(generation);
            Check(!PhiEndTokens.Update(root) && File.ReadAllText(generation) == unchanged,
                "Phi exports without the matching chat template are unchanged");
            File.WriteAllText(template, "{{ message }}<|end|>");
            File.WriteAllText(model, "{\"model_type\":\"qwen2\"}");
            File.WriteAllText(generation, "{\"eos_token_id\":2}");
            Check(!PhiEndTokens.Update(root) && File.ReadAllText(generation) == "{\"eos_token_id\":2}",
                "Other model families are unchanged");
            File.WriteAllText(model, "{\"model_type\":\"phi3_v\"}");
            File.WriteAllText(tokenizer, "{\"added_tokens_decoder\":{}}");
            bool rejected = false;
            try { PhiEndTokens.Update(root); }
            catch (InvalidDataException) { rejected = true; }
            Check(rejected, "Incomplete Phi tokenizer metadata is reported");
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static async Task CheckOvmsStackAsync(string root)
    {
        string runtime = Path.Combine(root, "ovms-python");
        string scripts = Path.Combine(root, "user-python", "Scripts");
        Directory.CreateDirectory(runtime);
        Directory.CreateDirectory(scripts);
        string ovms = Path.Combine(root, "ovms.exe");
        string cli = Path.Combine(scripts, "optimum-cli.exe");
        File.WriteAllText(ovms, "fixture");
        File.WriteAllText(cli, "fixture");
        File.WriteAllText(Path.Combine(runtime, "python312.dll"), "fixture");
        File.WriteAllText(Path.Combine(runtime, "python.exe"), "fixture");

        OvmsPull.OvmsPullPlan Plan(bool gguf) => new()
        {
            OvmsExecutable = ovms, PythonRuntimePath = runtime, ExportToolsPath = scripts,
            ModelRepositoryPath = root, SourceModel = "owner/model", ExpectedModelFolder = root,
            IsGgufPull = gguf, Arguments = [],
        };
        List<(string Executable, string Arguments)> calls = [];
        Task<OvmsPull.OvmsCommandResult> Run(string executable, string arguments, string directory, IEnumerable<string> path, int timeout)
        {
            calls.Add((executable, arguments));
            return Task.FromResult(new OvmsPull.OvmsCommandResult { ExitCode = 0 });
        }

        var result = await OvmsPull.CheckOvmsPullVersionStackAsync(Plan(false), Run);
        Check(result.CanRunPull && calls.SequenceEqual(new[] { (ovms, "--version"), (cli, "export openvino --help") }),
            "Stack check probes the configured Optimum launcher instead of the bundled Python");
        calls.Clear();
        var gguf = await OvmsPull.CheckOvmsPullVersionStackAsync(Plan(true), Run);
        Check(gguf.CanRunPull && calls.SequenceEqual(new[] { (ovms, "--version") }), "GGUF stack check skips Optimum");
        File.Delete(Path.Combine(runtime, "python312.dll"));
        File.WriteAllText(Path.Combine(runtime, "python313.dll"), "fixture");
        var newerPython = await OvmsPull.CheckOvmsPullVersionStackAsync(Plan(true), Run);
        Check(newerPython.CanRunPull, "Stack check accepts a newer OVMS Python runtime");

        Task<OvmsPull.OvmsCommandResult> FailExport(string executable, string arguments, string directory, IEnumerable<string> path, int timeout) =>
            Task.FromResult(arguments == "--version" ? new OvmsPull.OvmsCommandResult { ExitCode = 0 }
                : new OvmsPull.OvmsCommandResult { ExitCode = 1, StandardError = "ImportError: incompatible export packages" });
        var failed = await OvmsPull.CheckOvmsPullVersionStackAsync(Plan(false), FailExport);
        Check(!failed.CanRunPull && failed.Lines.Any(line => line.Contains("ImportError: incompatible export packages")),
            "A broken Optimum launcher blocks the pull and shows its error");
    }

    private static async Task CheckDownloadsAsync(string root)
    {
        using HttpClient client = new(new DownloadResponses());
        string path = Path.Combine(root, "test.gguf");
        var downloaded = await FileDownload.DownloadAsync(client, new("https://fixture/valid"), path, "test", (_, _, _, _) => { }, CancellationToken.None);
        Check(!downloaded.Skipped && File.ReadAllText(path) == "GGUFtest", "Download bytes reach the final file");
        var skipped = await FileDownload.DownloadAsync(client, new("https://fixture/valid"), path, "test", (_, _, _, _) => { }, CancellationToken.None);
        Check(skipped.Skipped, "A complete download is skipped");
        string badPath = Path.Combine(root, "invalid.gguf");
        try
        {
            await FileDownload.DownloadAsync(client, new("https://fixture/invalid"), badPath, "test", (_, _, _, _) => { }, CancellationToken.None);
            throw new Exception("Invalid GGUF was accepted");
        }
        catch (InvalidDataException) { }
        Check(!File.Exists(badPath) && !File.Exists(badPath + ".partial"), "An invalid model leaves no completed or partial file");

        using CancellationTokenSource cancellation = new();
        string cancelPath = Path.Combine(root, "cancel.bin");
        try
        {
            await FileDownload.DownloadAsync(client, new("https://fixture/slow"), cancelPath, "test",
                (_, _, _, _) => cancellation.Cancel(), cancellation.Token);
            throw new Exception("Download cancellation did not propagate");
        }
        catch (OperationCanceledException) { }
        Check(!File.Exists(cancelPath) && !File.Exists(cancelPath + ".partial"), "Cancel removes an interrupted download");
    }

    private static async Task CheckServerAsync()
    {
        using TcpListener portProbe = new(IPAddress.Loopback, 0);
        portProbe.Start();
        int port = ((IPEndPoint)portProbe.LocalEndpoint).Port;
        portProbe.Stop();
        LocalModelApiTextRequest? received = null;
        TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        bool requestCanceled = false;
        using LocalModelApiServer server = new(
            () => new LocalModelApiSnapshot { Models = [new() { Name = "fixture", Source = "test", RuntimePath = "test", SupportsChat = true }] },
            async (request, token) =>
            {
                received = request;
                if (request.Prompt == "wait")
                {
                    started.SetResult();
                    try { await Task.Delay(Timeout.Infinite, token); }
                    catch (OperationCanceledException) { requestCanceled = true; throw; }
                }
                return LocalModelApiTextResult.Ok("hello", "fixture", 0, 1);
            },
            Console.WriteLine);
        server.Start(IPAddress.Loopback, port);
        using HttpClient client = new() { BaseAddress = new Uri(server.BaseUrl), Timeout = TimeSpan.FromSeconds(5) };
        Check((await client.GetAsync("/health")).IsSuccessStatusCode, "Local server health endpoint responds");
        foreach (string route in new[] { "/v2/health/live", "/v2/health/ready" })
        {
            using var health = await client.GetAsync(route);
            Check(health.StatusCode == HttpStatusCode.OK && (await health.Content.ReadAsByteArrayAsync()).Length == 0,
                $"OVMS {route} returns status without a response body");
        }
        using var metadata = JsonDocument.Parse(await client.GetStringAsync("/health"));
        Check(metadata.RootElement.GetProperty("api_base_url").GetString() == server.BaseUrl + "/v3",
            "Server metadata advertises the OVMS API base URL");
        string models = await client.GetStringAsync("/v1/models");
        Check(models.Contains("fixture"), "Local server lists available models");
        var response = await client.PostAsJsonAsync("/v1/chat/completions", new { model = "fixture", messages = new[] { new { role = "user", content = "test question" } }, max_tokens = 23 });
        string chat = await response.Content.ReadAsStringAsync();
        Check(response.IsSuccessStatusCode && chat.Contains("hello") && received?.Prompt == "test question" && received.MaxTokens == 23,
            "Chat request parameters and response survive the server round trip");
        string imageUrl = TestImageUrl();
        var imageResponse = await client.PostAsJsonAsync("/v3/chat/completions", new { messages = new[] { new { role = "user",
            content = new object[] { new { type = "text", text = "Describe this" }, new { type = "image_url", image_url = new { url = imageUrl } } } } } });
        Check(imageResponse.IsSuccessStatusCode && received?.ImageUrls.SequenceEqual(new[] { imageUrl }) == true
            && received.Prompt.Contains("<ov_genai_image_0>"), "Open WebUI image attachments reach generation with ordered image markers");
        var imageOnly = await client.PostAsJsonAsync("/v3/chat/completions", new { messages = new[] { new { role = "user",
            content = new[] { new { type = "image_url", image_url = new { url = imageUrl } } } } } });
        Check(imageOnly.IsSuccessStatusCode && received?.ImageUrls.Count == 1, "Image-only chat messages are accepted");
        var stream = await client.PostAsJsonAsync("/v1/completions", new { model = "fixture", prompt = "hello", stream = true });
        Check((await stream.Content.ReadAsStringAsync()).Contains("[DONE]"), "Streaming responses terminate correctly");
        Check((await client.PostAsync("/v1/chat/completions", new StringContent("{", Encoding.UTF8, "application/json"))).StatusCode == HttpStatusCode.BadRequest,
            "Malformed chat JSON produces an HTTP error");
        Check((await client.PostAsync("/v1/images/generations", new StringContent("{}"))).StatusCode == HttpStatusCode.NotImplemented,
            "Unsupported image generation still returns HTTP 501");
        Check((await client.GetAsync("/missing")).StatusCode == HttpStatusCode.NotFound, "Unknown API routes return HTTP 404");
        var preflight = await client.SendAsync(new HttpRequestMessage(HttpMethod.Options, "/v1/chat/completions"));
        Check(preflight.StatusCode == HttpStatusCode.NoContent && preflight.Headers.Contains("Access-Control-Allow-Origin"), "Browser preflight requests retain CORS support");
        var oversized = await client.PostAsync("/v1/chat/completions", new StringContent(new string(' ', LocalModelApiServer.MaxRequestBodyBytes + 1)));
        Check(oversized.StatusCode == HttpStatusCode.RequestEntityTooLarge, "The HTTP request size limit remains enforced");
        var pending = client.PostAsJsonAsync("/v1/completions", new { model = "fixture", prompt = "wait" });
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await server.StopAsync();
        try { await pending; } catch (HttpRequestException) { }
        Check(requestCanceled, "Stopping the server cancels active model generation");
        Check(!server.IsRunning, "The local server stops");
        server.Start(IPAddress.Loopback, port);
        Check((await client.GetAsync("/health")).IsSuccessStatusCode, "The server can restart on the same port");
        await server.StopAsync();
    }

    private static async Task CheckLiveStreamingAsync()
    {
        using TcpListener probe = new(IPAddress.Loopback, 0);
        probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource canceled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        LocalModelApiTextRequest? received = null;
        using LocalModelApiServer server = new(
            () => new() { ModelLoaded = true, LoadedModelName = "fixture", Models = [new() { Name = "fixture", Source = "test", RuntimePath = "test", SupportsChat = true }] },
            async (request, token) =>
            {
                received = request;
                if (request.Prompt == "reject") return LocalModelApiTextResult.Error(404, "Unknown model", "model_not_found");
                if (request.OnTextChunk is { } write)
                {
                    await write("Hello ");
                    if (request.Prompt == "fail") throw new InvalidOperationException("Generation failed after first token");
                    try { await release.Task.WaitAsync(token); }
                    catch (OperationCanceledException) { canceled.TrySetResult(); throw; }
                    await write("世界🙂\n");
                }
                return LocalModelApiTextResult.Ok("Hello 世界🙂\n", "fixture", 0, 1, 12, 4, "length");
            }, Console.WriteLine);
        server.Start(IPAddress.Loopback, port);
        using HttpClient client = new() { BaseAddress = new(server.BaseUrl), Timeout = TimeSpan.FromSeconds(10) };
        Check((await client.GetStringAsync("/v3/models")).Contains("fixture"), "OVMS /v3 model discovery works");
        Check((await client.GetStringAsync("/v3/models/fixture")).Contains("fixture"), "OVMS model retrieval works");
        Check((await client.GetAsync("/v3/models/missing")).StatusCode == HttpStatusCode.NotFound, "Unknown model retrieval returns 404");
        foreach (string route in new[] { "/v1/chat/completions", "/v3/chat/completions", "/v1/completions", "/v3/completions" })
        {
            release = new(TaskCreationOptions.RunContinuationsAsynchronously);
            bool chat = route.Contains("/chat/");
            using var message = new HttpRequestMessage(HttpMethod.Post, route)
            {
                Content = JsonContent.Create(new { model = "fixture", prompt = "hello", stream = true, max_tokens = 4096,
                    messages = new[] { new { role = "system", content = "Be helpful" }, new { role = "user", content = "hello" } },
                    chat_template_kwargs = new { enable_thinking = true }, stream_options = new { include_usage = true } })
            };
            using var response = await client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead);
            using var reader = new StreamReader(await response.Content.ReadAsStreamAsync());
            Check(response.Content.Headers.ContentType?.MediaType == "text/event-stream" && response.Content.Headers.ContentLength is null,
                route + " uses SSE without a fixed content length");
            async Task<JsonDocument> ReadChunkAsync()
            {
                string? line = await reader.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(5));
                Check(line?.StartsWith("data: {") == true && await reader.ReadLineAsync() == "", "Each SSE event is separated by a blank line");
                return JsonDocument.Parse(line![6..]);
            }
            if (chat)
            {
                using var role = await ReadChunkAsync();
                Check(role.RootElement.GetProperty("choices")[0].GetProperty("delta").GetProperty("role").GetString() == "assistant", "Chat stream starts with the assistant role");
            }
            using var first = await ReadChunkAsync();
            var choice = first.RootElement.GetProperty("choices")[0];
            string? firstText = chat ? choice.GetProperty("delta").GetProperty("content").GetString() : choice.GetProperty("text").GetString();
            Check(firstText == "Hello " && !release.Task.IsCompleted && choice.GetProperty("finish_reason").ValueKind == JsonValueKind.Null,
                route + " delivers actual text before generation is allowed to finish");
            Check(received?.MaxTokens == 4096 && received.EnableThinking, "Token limit and OVMS chat template options reach generation");
            if (chat)
            {
                using var system = JsonDocument.Parse(received!.Messages[0]);
                Check(system.RootElement.GetProperty("role").GetString() == "system", "Chat history preserves system roles");
            }
            release.SetResult();
            string rest = await reader.ReadToEndAsync().WaitAsync(TimeSpan.FromSeconds(5));
            var events = rest.Split('\n').Where(line => line.StartsWith("data: ")).Select(line => line[6..]).ToArray();
            Check(events.Length == 4 && events[^1] == "[DONE]", "Stream sends content, finish, usage, and exactly one DONE");
            using var second = JsonDocument.Parse(events[0]);
            choice = second.RootElement.GetProperty("choices")[0];
            Check((chat ? choice.GetProperty("delta").GetProperty("content").GetString() : choice.GetProperty("text").GetString()) == "世界🙂\n",
                "Unicode and newline content survives SSE framing");
            Check(second.RootElement.GetProperty("id").GetString() == first.RootElement.GetProperty("id").GetString(), "Stream ID remains stable");
            using var finish = JsonDocument.Parse(events[1]);
            Check(finish.RootElement.GetProperty("choices")[0].GetProperty("finish_reason").GetString() == "length", "Token limit finish reason reaches the client");
            using var usage = JsonDocument.Parse(events[2]);
            Check(usage.RootElement.GetProperty("choices").GetArrayLength() == 0 && usage.RootElement.GetProperty("usage").GetProperty("total_tokens").GetInt32() == 16,
                "Requested stream usage is sent in an empty-choices final chunk");
        }
        OvmsChat chatClient = new();
        List<double?> speeds = [];
        StringBuilder chatText = new();
        string reply = await chatClient.SendAsync(ChatEndpoint.OpenVino(new Uri(server.BaseUrl)), "fixture", "hello", [], null,
            text => chatText.Append(text), _ => { }, (_, _) => { }, speeds.Add, CancellationToken.None);
        Check(reply == "Hello 世界🙂\n" && chatText.ToString() == reply && speeds.Count == 2
            && speeds[0] is null && speeds[1] > 0,
            "Chat requests stream usage and reports completion-token throughput without changing the reply");

        release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        speeds.Clear();
        using (CancellationTokenSource stopChat = new())
        {
            try
            {
                await chatClient.SendAsync(ChatEndpoint.OpenVino(new Uri(server.BaseUrl)), "fixture", "cancel", [], null,
                    _ => stopChat.Cancel(), _ => { }, (_, _) => { }, speeds.Add, stopChat.Token);
                throw new Exception("Chat cancellation did not stop the request");
            }
            catch (OperationCanceledException) { }
        }
        Check(speeds.Count == 1 && speeds[0] is null, "Cancelled chat requests do not retain a previous speed");
        await canceled.Task.WaitAsync(TimeSpan.FromSeconds(5));
        canceled = new(TaskCreationOptions.RunContinuationsAsynchronously);

        var rejected = await client.PostAsJsonAsync("/v3/completions", new { prompt = "reject", stream = true });
        Check(rejected.StatusCode == HttpStatusCode.NotFound && rejected.Content.Headers.ContentType?.MediaType == "application/json",
            "Streaming validation errors keep their HTTP status before SSE starts");
        using (var message = new HttpRequestMessage(HttpMethod.Post, "/v3/completions") { Content = JsonContent.Create(new { prompt = "fail", stream = true }) })
        using (var response = await client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead))
        {
            bool aborted = false;
            try { await response.Content.ReadAsStringAsync(); }
            catch (HttpRequestException) { aborted = true; }
            Check(aborted, "A failed generation aborts the stream instead of reporting successful completion");
        }
        release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using (var message = new HttpRequestMessage(HttpMethod.Post, "/v3/completions") { Content = JsonContent.Create(new { prompt = "cancel", stream = true }) })
        {
            using var response = await client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead);
            var body = await response.Content.ReadAsStreamAsync();
            body.Dispose();
        }
        await canceled.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Check(true, "Disconnecting the streaming client cancels generation");
        await server.StopAsync();
    }

    private static async Task CheckImageGenerationAsync()
    {
        using TcpListener probe = new(IPAddress.Loopback, 0);
        probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        using HttpListener listener = new();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();
        byte[] expected = Convert.FromBase64String(TestImageUrl().Split(',')[1]);
        async Task ServeAsync(bool fail)
        {
            var context = await listener.GetContextAsync();
            using var reader = new StreamReader(context.Request.InputStream);
            using var body = JsonDocument.Parse(await reader.ReadToEndAsync());
            Check(context.Request.Url!.AbsolutePath == "/v3/images/generations"
                && body.RootElement.GetProperty("model").GetString() == "fixture"
                && body.RootElement.GetProperty("prompt").GetString() == "draw an apple"
                && body.RootElement.GetProperty("size").GetString() == "512x512"
                && body.RootElement.GetProperty("num_inference_steps").GetInt32() == 4,
                "Image mode sends the prompt and settings to the image endpoint");
            context.Response.StatusCode = fail ? 400 : 200;
            string result = fail ? "bad request" : JsonSerializer.Serialize(new { data = new[] { new { b64_json = Convert.ToBase64String(expected) } } });
            byte[] data = Encoding.UTF8.GetBytes(result);
            await context.Response.OutputStream.WriteAsync(data);
            context.Response.Close();
        }
        var endpoint = ChatEndpoint.OpenVino(new Uri($"http://127.0.0.1:{port}/"));
        Task server = ServeAsync(false);
        byte[] result = await OvmsChat.GenerateImageAsync(endpoint, "fixture", "draw an apple", CancellationToken.None);
        await server;
        Check(result.SequenceEqual(expected), "Image response bytes are decoded without alteration");
        server = ServeAsync(true);
        string error = "";
        try { await OvmsChat.GenerateImageAsync(endpoint, "fixture", "draw an apple", CancellationToken.None); }
        catch (InvalidOperationException ex) { error = ex.Message; }
        await server;
        Check(error.Contains("400") && error.Contains("bad request"), "Image server errors are reported");

        string root = Path.Combine(AppFiles.GetProjectDirectory(), "session-state", "image-check-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            using ComboBox models = new();
            using RichTextBox transcript = new();
            using TextBox input = new() { Text = "draw an apple" };
            using Label images = new();
            using Label folder = new();
            using Label speed = new();
            using Button send = new();
            using CheckBox tools = new();
            using CheckBox commands = new();
            using CheckBox imageMode = new();
            Uri address = endpoint.Address;
            ChatTab tab = new(new OvmsChat(), WebTools.Load(), () => address, () => [address], models, transcript, input,
                images, folder, speed, send, tools, commands, imageMode, (uri, name) => name == "fixture",
                () => root, _ => null, _ => { });
            models.SelectedIndexChanged += (_, _) => tab.UpdateModelMode();
            async Task ListAsync()
            {
                var context = await listener.GetContextAsync();
                byte[] data = Encoding.UTF8.GetBytes("{\"data\":[{\"id\":\"fixture\"}]}");
                await context.Response.OutputStream.WriteAsync(data);
                context.Response.Close();
            }
            server = ListAsync();
            await tab.RefreshAsync(CancellationToken.None);
            await server;
            Check(imageMode.Checked, "App-started image models select image generation mode");
            server = ServeAsync(false);
            await tab.SendAsync(CancellationToken.None);
            await server;
            string[] files = Directory.GetFiles(Path.Combine(root, "Generated Images"), "*.png");
            using var saved = Image.FromFile(files.Single());
            Check(saved.Width == 3 && saved.Height == 2 && transcript.Text.Contains(files[0]),
                "Chat saves the generated PNG and reports its path");
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static async Task CheckChatUsageAsync()
    {
        using TcpListener probe = new(IPAddress.Loopback, 0);
        probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        using HttpListener listener = new();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();

        async Task ServeAsync(string events)
        {
            var context = await listener.GetContextAsync();
            using var request = new StreamReader(context.Request.InputStream);
            using var body = JsonDocument.Parse(await request.ReadToEndAsync());
            Check(body.RootElement.GetProperty("stream_options").GetProperty("include_usage").GetBoolean(),
                "Chat explicitly requests streaming token usage");
            context.Response.ContentType = "text/event-stream";
            using var writer = new StreamWriter(context.Response.OutputStream);
            await writer.WriteAsync(events);
        }

        var chat = new OvmsChat();
        List<double?> speeds = [];
        foreach (string events in new[]
        {
            "data: {\"choices\":[{\"delta\":{\"content\":\"hello\"}}]}\n\ndata: [DONE]\n\n",
            "data: {\"choices\":[],\"usage\":{\"completion_tokens\":4}}\n\n",
        })
        {
            speeds.Clear();
            Task serve = ServeAsync(events);
            await chat.SendAsync(ChatEndpoint.OpenVino(new Uri($"http://127.0.0.1:{port}/")), "fixture", "hello", [], null,
                _ => { }, _ => { }, (_, _) => { }, speeds.Add, CancellationToken.None);
            await serve;
            Check(speeds.Count == 2 && speeds.All(speed => speed is null),
                "Missing usage or an incomplete stream leaves chat throughput unavailable");
        }
    }

    private static string TestImageUrl()
    {
        using var bitmap = new Bitmap(3, 2);
        using (var graphics = Graphics.FromImage(bitmap)) graphics.Clear(Color.Red);
        bitmap.SetPixel(2, 1, Color.Blue);
        using var stream = new MemoryStream();
        bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
        return "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
    }

    private static async Task CheckImagesAsync()
    {
        OpenVinoRuntime.Configure();
        using var images = new ModelImages();
        await images.LoadAsync([TestImageUrl()], CancellationToken.None);
        byte[] rgb = images.Tensors[0].GetData<byte>(18);
        Check(rgb.Take(3).SequenceEqual(new byte[] { 255, 0, 0 }) && rgb.Skip(15).SequenceEqual(new byte[] { 0, 0, 255 }),
            "PNG images decode to RGB with correct row stride and pixel order");
        foreach (string invalid in new[] { "data:image/png;base64,bad!", "file:///C:/test.png", "data:image/png;base64,aGVsbG8=" })
        {
            bool rejected = false;
            try { await images.LoadAsync([invalid], CancellationToken.None); }
            catch (InvalidDataException) { rejected = true; }
            Check(rejected, "Invalid or unsupported image input is rejected");
        }
    }

    private static Task CheckNativeModelReadAsync(string root)
    {
        OpenVinoRuntime.Configure();
        string source = Path.Combine(root, "relu.xml");
        File.WriteAllText(source, """
            <net name="relu" version="11"><layers>
            <layer id="0" name="input" type="Parameter" version="opset1"><data shape="1,4" element_type="f32"/><output><port id="0" precision="FP32"><dim>1</dim><dim>4</dim></port></output></layer>
            <layer id="1" name="relu" type="Relu" version="opset1"><input><port id="0" precision="FP32"><dim>1</dim><dim>4</dim></port></input><output><port id="1" precision="FP32"><dim>1</dim><dim>4</dim></port></output></layer>
            <layer id="2" name="output" type="Result" version="opset1"><input><port id="0" precision="FP32"><dim>1</dim><dim>4</dim></port></input></layer>
            </layers><edges><edge from-layer="0" from-port="0" to-layer="1" to-port="0"/><edge from-layer="1" from-port="1" to-layer="2" to-port="0"/></edges></net>
            """);
        using OpenVinoSharp.Core core = new();
        using OpenVinoSharp.Model model = core.ReadModelUnicode(source);
        Check(model.Inputs.Count == 1 && model.Outputs.Count == 1, "OpenVINO IR models load directly through Core");
        return Task.CompletedTask;
    }

    private static async Task CheckChatModelAsync(string modelPath, string device)
    {
        Console.WriteLine($"Loading real chat model on {device}: {modelPath}");
        await using ModelSession model = new();
        await model.LoadAsync(modelPath, device, CancellationToken.None);
        string name = model.Snapshot().LoadedModelName;
        var first = await model.GenerateAsync(new() { Model = name, Prompt = "Say hello in one short sentence.", MaxTokens = 16 }, CancellationToken.None);
        Check(first.Success && first.LoadMilliseconds == 0 && !string.IsNullOrWhiteSpace(first.Text), "The model session reuses its loaded chat pipeline");
        Console.WriteLine("Chat response: " + first.Text);
        using TcpListener probe = new(IPAddress.Loopback, 0);
        probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        using LocalModelApiServer server = new(model.Snapshot, model.GenerateAsync, Console.WriteLine);
        server.Start(IPAddress.Loopback, port);
        using HttpClient client = new() { BaseAddress = new(server.BaseUrl), Timeout = TimeSpan.FromSeconds(90) };
        var response = await client.PostAsJsonAsync("/v1/chat/completions", new { model = name, messages = new[] { new { role = "user", content = "What is two plus two?" } }, max_tokens = 16 });
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        string answer = json.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()!;
        Check(response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(answer), "HTTP chat generates a real response using the loaded model");
        Console.WriteLine("HTTP chat response: " + answer);
        bool vision = model.Loaded!.ApiModel.SupportsImageInput;
        if (!vision)
        {
            var imageError = await client.PostAsJsonAsync("/v3/chat/completions", new { model = name, messages = new[] { new { role = "user", content = new object[]
                { new { type = "text", text = "Describe this" }, new { type = "image_url", image_url = new { url = TestImageUrl() } } } } } });
            Check(imageError.StatusCode == HttpStatusCode.BadRequest, "Text-only models reject images instead of ignoring them");
        }
        using var streamingRequest = new HttpRequestMessage(HttpMethod.Post, "/v3/chat/completions")
        {
            Content = JsonContent.Create(new { model = name, stream = true, max_tokens = 64, temperature = 0,
                messages = new[] { new { role = "user", content = vision
                    ? new object[] { new { type = "text", text = "Describe the image in one full sentence and name its main color." }, new { type = "image_url", image_url = new { url = SolidImageUrl() } } }
                    : new object[] { new { type = "text", text = "Count from one to ten in words." } } } }, stream_options = new { include_usage = true } })
        };
        using var streaming = await client.SendAsync(streamingRequest, HttpCompletionOption.ResponseHeadersRead);
        using var streamReader = new StreamReader(await streaming.Content.ReadAsStreamAsync());
        int contentChunks = 0;
        bool done = false, usageSeen = false;
        StringBuilder streamed = new();
        while (await streamReader.ReadLineAsync() is { } line)
        {
            if (line == "data: [DONE]") { done = true; break; }
            if (!line.StartsWith("data: ")) continue;
            using var item = JsonDocument.Parse(line[6..]);
            var choices = item.RootElement.GetProperty("choices");
            if (choices.GetArrayLength() == 0)
            {
                usageSeen = item.RootElement.GetProperty("usage").GetProperty("completion_tokens").GetInt32() > 0;
                continue;
            }
            if (choices[0].GetProperty("delta").TryGetProperty("content", out var delta) && delta.GetString()?.Length > 0)
            { contentChunks++; streamed.Append(delta.GetString()); }
        }
        Console.WriteLine($"Real stream (HTTP {(int)streaming.StatusCode}, {contentChunks} content chunks, done={done}, usage={usageSeen}): {streamed}");
        Check(streaming.IsSuccessStatusCode && done && usageSeen && contentChunks > 1,
            "Real model streams multiple text deltas and native token usage over /v3/chat/completions");
        if (vision) Check(streamed.ToString().Contains("red", StringComparison.OrdinalIgnoreCase), "Vision model identifies the attached red image through HTTP");
        await server.StopAsync();
    }

    private static string SolidImageUrl()
    {
        using var bitmap = new Bitmap(224, 224);
        using (var graphics = Graphics.FromImage(bitmap)) graphics.Clear(Color.Red);
        using var stream = new MemoryStream();
        bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
        return "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
    }

    private static async Task CheckFormAsync(string sourceXml)
    {
        string configPath = AppFiles.GetWorkbenchConfigPath();
        string? originalConfig = File.Exists(configPath) ? File.ReadAllText(configPath) : null;
        try
        {
            AppFiles.SaveModelRoot(Path.GetDirectoryName(sourceXml)!);
            Check(AppFiles.GetModelRoot() == Path.GetDirectoryName(sourceXml), "The model root still saves and loads");
            using Form1 form = new();
            _ = form.Handle;
            await form.InitializeAsync(CancellationToken.None);
            T Control<T>(string name) where T : Control => form.Controls.Find(name, true).OfType<T>().Single();
            var tabs = Control<TabControl>("tabMain");
            Check(tabs.TabPages.Cast<TabPage>().Select(tab => tab.Name).SequenceEqual(
                new[] { "tabWorkstation", "tabDownloads", "tabOvmsPull", "tabSetting", "tabChat" }), "Chat is the rightmost tab after the workstation, downloads, OVMS Pull, and Setting tabs");
            Check(Control<TextBox>("txtWebSearchKey").Text == WebTools.GetConfiguredKeyFilePath()
                && Control<Button>("btnBrowseWebSearchKey").Text == "Select..."
                && Control<Button>("btnCreateWebSearchKey").Text == "Create blank WebSearchKey.txt",
                "Setting tab selects a web search key file and has a separate template button");
            Check(form.Controls.Find("lstHfRepos", true).Length == 0 && form.Controls.Find("btnUseSampleModel", true).Length == 0,
                "The obsolete catalog and sample controls are gone");
            var workstation = (WorkstationTab)typeof(Form1).GetField("_workstation", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
            workstation.SelectSlot(0);
            // A port the app does not use by default, so a server that is already running cannot affect these checks.
            Control<TextBox>("address8000").Text = "http://0.0.0.0:8260";
            Check(ChatEndpoint.OpenVino(workstation.Address).ModelsUri.AbsoluteUri == "http://127.0.0.1:8260/v3/models",
                "Chat uses OVMS routes on loopback for a server listening on all interfaces");
            Check(!Control<Button>("btnCancelActivity").Enabled, "Cancel starts disabled");
            var sourcePicker = Control<ComboBox>("cboOvmsSourceModel");
            int qwen3VlIndex = sourcePicker.FindStringExact("Qwen/Qwen3-VL-8B-Instruct");
            Check(qwen3VlIndex >= 0, "WinForms includes the Qwen3-VL-8B-Instruct preset");
            sourcePicker.SelectedIndex = qwen3VlIndex;
            Check(Control<ComboBox>("cboOvmsSourceFormat").Text == "HF export"
                && Control<ComboBox>("cboOvmsTask").Text == "text_generation"
                && Control<ComboBox>("cboOvmsPipelineType").Text == "VLM"
                && Control<ComboBox>("cboOvmsWeightFormat").Text == "int8",
                "Selecting Qwen3-VL-8B-Instruct fills the HF VLM int8 export fields");
            var target = Control<ComboBox>("cboWorkstationTarget");
            target.Items.Clear();
            target.Items.Add("CPU");
            target.SelectedIndex = 0;
            async Task LoadFirstRowAsync(string path)
            {
                Control<TextBox>("model8000").Text = path;
                typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Control<Button>("load8000"), [EventArgs.Empty]);
                await (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
            }
            await LoadFirstRowAsync(sourceXml);
            Check(Control<RichTextBox>("txtOutput").Text.Contains("OVMS cannot serve this kind of model") && Control<Label>("status8000").Text == "Stopped",
                "Load explains that OVMS cannot serve a Core-only model");

            // The form serves models with OVMS; the in-app model session is checked on its own.
            await using ModelSession session = new();
            await session.LoadAsync(sourceXml, "CPU", CancellationToken.None);
            Check(session.Loaded?.Source.Kind == ModelFileKind.OpenVinoIr, "The model session validates and owns a real Core model");
            Check(session.Snapshot().Models.Count == 1, "The server exposes only the loaded model");
            Check((await session.GenerateAsync(new() { Model = "unknown", Prompt = "hello" }, CancellationToken.None)).StatusCode == 404,
                "The server does not switch to an unknown model");
            Check((await session.GenerateAsync(new() { Prompt = "hello" }, CancellationToken.None)).StatusCode == 400,
                "A Core-only model cannot be used as a chat model");
            string brokenFolder = Path.Combine(Path.GetDirectoryName(sourceXml)!, "broken");
            Directory.CreateDirectory(brokenFolder);
            string broken = Path.Combine(brokenFolder, "broken.xml");
            File.WriteAllText(broken, "<invalid>");
            bool rejected = false;
            try { await session.LoadAsync(broken, "CPU", CancellationToken.None); }
            catch (Exception ex) when (ex is not OperationCanceledException) { rejected = true; }
            Check(rejected && session.Loaded is null, "A failed load clears the model session");
            await LoadFirstRowAsync(Path.Combine(brokenFolder, "missing"));
            Check(Control<RichTextBox>("txtOutput").Text.Contains("The model folder does not exist") && Control<Label>("status8000").Text == "Stopped"
                && Control<TextBox>("txtModelCapabilities").Text == "No model loaded by this app on the selected port.",
                "A failed load is reported and leaves the row stopped");
            Check(tabs.Enabled && !Control<Button>("btnCancelActivity").Enabled, "A failed operation restores the controls");
            if (_render)
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-32000, -32000);
                form.ShowInTaskbar = false;
                form.Show();
                await (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
                string directory = Path.Combine(AppFiles.GetProjectDirectory(), "_buildcheck", "ui");
                Directory.CreateDirectory(directory);
                foreach (TabPage tab in tabs.TabPages)
                {
                    tabs.SelectedTab = tab;
                    form.PerformLayout();
                    form.Refresh();
                    using Bitmap picture = new(form.Width, form.Height);
                    form.DrawToBitmap(picture, new Rectangle(Point.Empty, form.Size));
                    picture.Save(Path.Combine(directory, tab.Name + ".png"));
                }
            }
            await session.LoadAsync(sourceXml, "CPU", CancellationToken.None);
            await session.DisposeAsync();
            Check(session.Loaded is null, "Disposing the model session releases its model");
            form.Close();
            for (int attempt = 0; attempt < 100 && !form.IsDisposed; attempt++)
            {
                await Task.Delay(10);
            }
            Check(form.IsDisposed, "Closing the form finishes its shutdown");
        }
        finally
        {
            if (originalConfig is not null) File.WriteAllText(configPath, originalConfig);
            else if (File.Exists(configPath)) File.Delete(configPath);
        }
    }

    private static async Task CheckPullTransferAsync()
    {
        using Form1 form = new();
        _ = form.Handle;
        T Control<T>(string name) where T : Control => form.Controls.Find(name, true).OfType<T>().Single();
        var ovms = (OvmsTab)typeof(Form1).GetField("_ovms", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        ovms.Initialize();
        var downloads = typeof(Form1).GetField("_downloads", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        var address = Control<TextBox>("txtDownloadUrl");
        var source = Control<ComboBox>("cboOvmsSourceModel");
        var tabs = Control<TabControl>("tabMain");
        var adviceField = typeof(DownloadTab).GetField("_advice", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var adviceAddressField = typeof(DownloadTab).GetField("_adviceAddress", BindingFlags.Instance | BindingFlags.NonPublic)!;
        address.Text = "https://huggingface.co/example/model/blob/main/model-Q8_0.gguf";
        adviceField.SetValue(downloads, new PullAdvice(DownloadRoute.Gguf, "GGUF", "example/model",
            OvmsPull.OvmsSourceFormatGguf, "", ["model-Q8_0.gguf"]));
        adviceAddressField.SetValue(downloads, address.Text);
        typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(Control<Button>("btnPullFromDownloads"), [EventArgs.Empty]);
        await (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        Check(tabs.SelectedTab?.Name == "tabOvmsPull" && source.Text == "example/model"
            && Control<ComboBox>("cboOvmsSourceFormat").Text == OvmsPull.OvmsSourceFormatGguf
            && Control<TextBox>("txtOvmsGgufFilename").Text == "model-Q8_0.gguf",
            "Convert transfers a file URL's model and applies the GGUF recommendation");

        address.Text = "https://huggingface.co/example/converted/tree/main";
        adviceField.SetValue(downloads, new PullAdvice(DownloadRoute.MissingTokenizer, "Convert the original", "example/original",
            OvmsPull.OvmsSourceFormatExport, "VLM", []));
        adviceAddressField.SetValue(downloads, address.Text);
        typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(Control<Button>("btnPullFromDownloads"), [EventArgs.Empty]);
        await (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        Check(source.Text == "example/original" && Control<ComboBox>("cboOvmsSourceFormat").Text == OvmsPull.OvmsSourceFormatExport
            && Control<ComboBox>("cboOvmsPipelineType").Text == "VLM" && Control<TextBox>("txtOvmsGgufFilename").Text == "",
            "Original-model advice still replaces the source and clears the previous GGUF filename");

        address.Text = "other/new-model";
        using CancellationTokenSource canceled = new();
        canceled.Cancel();
        var transfer = (Task)typeof(Form1).GetMethod("SendToOvmsPullAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(form, [canceled.Token])!;
        try { await transfer; }
        catch (OperationCanceledException) { }
        Check(transfer.IsCanceled && source.Text == "other/new-model" && tabs.SelectedTab?.Name == "tabOvmsPull"
            && Control<Label>("lblOvmsPullStatus").Text.Contains("Check all settings"),
            "The model is copied even when the recommendation lookup is canceled");

        address.Text = "example/unknown";
        adviceField.SetValue(downloads, new PullAdvice(DownloadRoute.Unknown, "No recognized model files", "", "", "", []));
        adviceAddressField.SetValue(downloads, address.Text);
        typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(Control<Button>("btnPullFromDownloads"), [EventArgs.Empty]);
        await (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        Check(source.Text == "example/unknown" && Control<RichTextBox>("txtOutput").Text.Contains("No recognized model files"),
            "An unsupported recommendation remains visible without discarding the copied model");

        address.Text = "https://example.com/model.gguf";
        typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(Control<Button>("btnPullFromDownloads"), [EventArgs.Empty]);
        await (Task)typeof(Form1).GetField("_running", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        Check(source.Text == "example/unknown" && Control<RichTextBox>("txtOutput").Text.Contains("Enter a Hugging Face model address"),
            "A direct file URL reports an error without replacing the model");
        ((DownloadTab)downloads).Dispose();
    }

    private static async Task CheckDownloadAddressesAsync()
    {
        using HttpClient client = new(new AddressResponses());
        ModelDownload download = new(client);
        var bareRepo = (await download.FindAsync("owner/model", CancellationToken.None)).Files;
        Check(bareRepo.Count == 3 && bareRepo.All(file => file.Address.AbsoluteUri.Contains("huggingface.co/owner/model/")), "Bare Hugging Face repository names resolve on huggingface.co");
        var repo = (await download.FindAsync("https://huggingface.co/owner/model", CancellationToken.None)).Files;
        Check(repo.Count == 3 && repo.All(file => file.Destination.Contains(Path.Combine("model", "main"))), "A model URL resolves its files under the model's main folder");
        var folder = (await download.FindAsync("https://huggingface.co/owner/model/tree/main/subfolder", CancellationToken.None)).Files;
        Check(folder.Count == 1 && folder[0].Address.AbsolutePath.EndsWith("subfolder/weights.bin"), "A Hugging Face folder URL filters the file list");
        var file = (await download.FindAsync("https://huggingface.co/owner/model/blob/main/model.xml", CancellationToken.None)).Files;
        Check(file.Count == 1 && file[0].Address.AbsolutePath.EndsWith("/resolve/main/model.xml"), "A Hugging Face file page resolves to its download URL");
        var direct = (await download.FindAsync("https://fixture/model.onnx", CancellationToken.None)).Files;
        Check(direct.Count == 1 && direct[0].Destination.EndsWith("model.onnx"), "Direct file URLs retain their download path");
    }

    private sealed class AddressResponses : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""
                {"siblings":[{"rfilename":"model.xml"},{"rfilename":"model.bin"},{"rfilename":"subfolder/weights.bin"}]}
                """) });
    }

    private sealed class DownloadResponses : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpContent content = request.RequestUri!.AbsolutePath == "/slow"
                ? new StreamContent(new SlowStream())
                : new ByteArrayContent(Encoding.UTF8.GetBytes(request.RequestUri.AbsolutePath == "/valid" ? "GGUFtest" : "bad"));
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
        }
    }

    private sealed class SlowStream : MemoryStream
    {
        public SlowStream() : base(new byte[200000]) { }
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            await Task.Delay(300, cancellationToken);
            return await base.ReadAsync(buffer, cancellationToken);
        }
    }
}
