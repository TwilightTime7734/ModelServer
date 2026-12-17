using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using static WorkStationC_.AppFiles;
using static WorkStationC_.ModelFiles;
using static WorkStationC_.WorkstationInfo;

namespace WorkStationC_;

internal sealed class WorkstationTab(TextBox root, TextBox[] models, TextBox[] slotAddresses, Label[] slotStatus, Label[] slotSizes,
    ComboBox target, ComboBox multiTarget, TextBox details, TextBox status, ComboBox kvCacheSize, ComboBox kvCachePrecision,
    TextBox ovmsExecutable, TextBox ovmsPython, Action<string> output) : IAsyncDisposable
{
    internal static readonly int[] Ports = [8000, 8020, 8040, 8060];
    private readonly OvmsServer[] _servers = Ports.Select(port => new OvmsServer(message => output($"[{port}] {message}"))).ToArray();
    private readonly int?[] _serverPorts = new int?[Ports.Length];
    private readonly IPAddress?[] _serverBindAddresses = new IPAddress?[Ports.Length];
    private readonly string?[] _modelPaths = new string?[Ports.Length];
    private readonly string?[] _modelDetails = new string?[Ports.Length];
    public int SelectedSlot { get; private set; }

    public void SelectSlot(int slotIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(slotIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(slotIndex, Ports.Length);
        SelectedSlot = slotIndex;
        ShowStatus();
    }

    // Name and usable memory of each GPU, filled by Check Workstation; used to warn before loading a model that will not fit.
    private readonly Dictionary<string, (string Name, ulong MemoryBytes)> _gpus = new(StringComparer.OrdinalIgnoreCase);

    // OVMS splits one model across several GPUs with HETERO, not MULTI.
    public string Target => target.Text == "MULTI" ? multiTarget.Text.Replace("MULTI:", "HETERO:", StringComparison.OrdinalIgnoreCase) : target.Text;

    public Uri Address => AddressFor(SelectedSlot);

    private Uri AddressFor(int slotIndex)
    {
        string text = slotAddresses[slotIndex].Text.Trim();
        if (!text.Contains("://", StringComparison.Ordinal)) text = "http://" + text;
        string authority = text[(text.IndexOf("://", StringComparison.Ordinal) + 3)..].Split('/', '?', '#')[0];
        bool explicitPort = authority.StartsWith('[')
            ? authority.Contains("]:", StringComparison.Ordinal)
            : authority.Contains(':');
        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttp || uri.Host.Length == 0 ||
            uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0 || uri.UserInfo.Length != 0)
            throw new InvalidOperationException("Enter a server URL such as http://192.168.0.22:8020.");
        int port = explicitPort ? uri.Port : Ports[slotIndex];
        if (port is < 1 or > 65535) throw new InvalidOperationException("Enter a server URL with a valid port from 1 to 65535.");
        return new UriBuilder(uri) { Port = port, Path = "/" }.Uri;
    }

    private string _preferredTarget = string.Empty;
    private string _preferredMultiTarget = string.Empty;

    public void Initialize()
    {
        root.Text = GetModelRoot();
        for (int i = 0; i < Ports.Length; i++)
        {
            int slot = i;
            models[i].Text = GetWorkbenchValue(i == 0 ? "selectedModel" : $"selectedModel{Ports[i]}");
            slotAddresses[i].Text = FirstText(GetWorkbenchValue($"workstationAddress{Ports[i]}"), $"http://localhost:{Ports[i]}");
            slotAddresses[i].Leave += (_, _) => SaveAddress(slot);
            slotAddresses[i].TextChanged += (_, _) => { if (SelectedSlot == slot) ShowStatus(); };
            models[i].Leave += (_, _) => SaveModelSelection(slot);
            models[i].KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                SaveModelSelection(slot);
            };
            UpdateModelSize(slot);
        }
        _preferredTarget = GetWorkbenchValue("workstationTarget");
        _preferredMultiTarget = GetWorkbenchValue("workstationMultiTarget");
        string savedKvSize = GetWorkbenchValue("workstationKvSize");
        int kvSizeIndex = ModelMemory.KvCacheSizes.ToList().FindIndex(option => option.Label.Equals(savedKvSize, StringComparison.OrdinalIgnoreCase));
        if (kvSizeIndex >= 0) kvCacheSize.SelectedIndex = kvSizeIndex;
        kvCacheSize.SelectedIndexChanged += (_, _) =>
        {
            if (kvCacheSize.SelectedItem is string selected) SaveWorkbenchValue("workstationKvSize", selected);
        };
        string savedKvPrecision = GetWorkbenchValue("workstationKvPrecision");
        if (savedKvPrecision.Equals("u16", StringComparison.OrdinalIgnoreCase)) savedKvPrecision = "f16";
        int kvPrecisionIndex = ModelMemory.KvCachePrecisions.ToList().FindIndex(option => option.Label.Equals(savedKvPrecision, StringComparison.OrdinalIgnoreCase));
        if (kvPrecisionIndex >= 0) kvCachePrecision.SelectedIndex = kvPrecisionIndex;
        kvCachePrecision.SelectedIndexChanged += (_, _) =>
        {
            if (kvCachePrecision.SelectedItem is string selected) SaveWorkbenchValue("workstationKvPrecision", selected);
        };
        target.SelectedIndexChanged += (_, _) => SaveSelections();
        multiTarget.SelectedIndexChanged += (_, _) => SaveSelections();
    }

    private void SaveAddress(int slot) => SaveWorkbenchValue($"workstationAddress{Ports[slot]}", slotAddresses[slot].Text);

    private ulong? SaveModelSelection(int slot)
    {
        SaveWorkbenchValue(slot == 0 ? "selectedModel" : $"selectedModel{Ports[slot]}", models[slot].Text);
        return UpdateModelSize(slot);
    }

    private ulong? UpdateModelSize(int slot)
    {
        string modelPath = models[slot].Text.Trim();
        if (!Directory.Exists(modelPath))
        {
            slotSizes[slot].Text = "—";
            return null;
        }
        ulong bytes = GetWeightBytes(modelPath);
        slotSizes[slot].Text = FormatBytes(bytes);
        return bytes;
    }

    private void SaveSelections()
    {
        SaveWorkbenchValue("workstationTarget", target.Text);
        if (target.Text == "MULTI") SaveWorkbenchValue("workstationMultiTarget", multiTarget.Text);
    }

    public void SaveRoot()
    {
        SaveModelRoot(root.Text);
        root.Text = GetConfiguredModelRoot();
    }

    public void BrowseRoot()
    {
        using FolderBrowserDialog dialog = new()
        {
            Description = "Select the main model folder",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true,
            SelectedPath = Directory.Exists(root.Text) ? root.Text : string.Empty,
        };
        if (dialog.ShowDialog(root.FindForm()) != DialogResult.OK) return;
        root.Text = dialog.SelectedPath;
        SaveRoot();
    }

    // Shows the OpenVINO model folders (names ending in -ov) inside the main model folder.
    public void BrowseModel(int slotIndex)
    {
        TextBox model = models[slotIndex];
        string modelRoot = root.Text.Trim();
        if (!Directory.Exists(modelRoot)) throw new DirectoryNotFoundException($"The main model folder does not exist: {modelRoot}");
        string[] names = FindModelFolders(modelRoot);
        if (names.Length == 0)
        {
            output($"No model folders ending in -ov, and no models pulled with OVMS Pull, were found in {modelRoot}.");
            return;
        }
        string selectedPath = Path.TrimEndingDirectorySeparator(model.Text.Trim());
        string current = selectedPath.Length > 0 && IsPathUnder(selectedPath, modelRoot)
            ? Path.GetRelativePath(modelRoot, selectedPath)
            : string.Empty;
        using ModelPickerForm picker = new(modelRoot, names, current);
        if (picker.ShowDialog(model.FindForm()) != DialogResult.OK || picker.SelectedModel.Length == 0) return;
        model.Text = Path.Combine(modelRoot, picker.SelectedModel);
        ulong bytes = SaveModelSelection(slotIndex) ?? 0;
        output($"Selected {picker.SelectedModel} for port {Ports[slotIndex]}: about {FormatBytes(bytes)} of model weights to load.");
    }

    // Model folders for the Select list, relative to the main model folder: folders ending in -ov directly inside it,
    // and models pulled by OVMS Pull, which land one or two levels down (for example Qwen\Qwen3.6-27B) with a graph.pbtxt.
    internal static string[] FindModelFolders(string modelRoot)
    {
        var options = new EnumerationOptions { IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
        List<string> found = [];
        foreach (string top in Directory.EnumerateDirectories(modelRoot, "*", options))
        {
            if (top.EndsWith("-ov", StringComparison.OrdinalIgnoreCase))
            {
                found.Add(Path.GetFileName(top));
                continue;
            }
            foreach (string second in Directory.EnumerateDirectories(top, "*", options))
            {
                if (File.Exists(Path.Combine(second, "graph.pbtxt"))) { found.Add(Path.GetRelativePath(modelRoot, second)); continue; }
                foreach (string third in Directory.EnumerateDirectories(second, "*", options))
                    if (File.Exists(Path.Combine(third, "graph.pbtxt"))) found.Add(Path.GetRelativePath(modelRoot, third));
            }
        }
        return found.Order(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    // OVMS loads a model from the folder that describes the whole model: the one with graph.pbtxt or, for image
    // models, model_index.json. That is often above the main model file (an image model's file is in unet\).
    // Use the highest such folder between the main model file and the selected folder.
    internal static string FindOvmsModelFolder(string selectedFolder, string runtimePath)
    {
        string runtimeFolder = Directory.Exists(runtimePath) ? runtimePath : Path.GetDirectoryName(runtimePath)!;
        string top = Path.TrimEndingDirectorySeparator(Path.GetFullPath(selectedFolder));
        string? found = null;
        for (string? folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(runtimeFolder));
             folder is not null && IsPathUnder(folder, top);
             folder = Path.GetDirectoryName(folder))
        {
            if (File.Exists(Path.Combine(folder, "graph.pbtxt")) || File.Exists(Path.Combine(folder, "model_index.json"))) found = folder;
        }
        return found ?? runtimeFolder;
    }

    // A model larger than the GPU's memory spills into system memory: very slow, then out of memory.
    // Ask before loading one that cannot fit; warn when little room is left for the conversation's working memory.
    private const ulong WorkingMemoryBytes = 4UL << 30;

    private void CheckModelFits(string modelPath)
    {
        if (!_gpus.TryGetValue(Target, out var gpu) || gpu.MemoryBytes == 0) return;
        ulong weights = GetWeightBytes(modelPath);
        if (weights > gpu.MemoryBytes)
        {
            var answer = MessageBox.Show(root.FindForm(),
                $"This model needs about {FormatBytes(weights)} for its weights, but {Target} ({gpu.Name}) has {FormatBytes(gpu.MemoryBytes)}.\n\n" +
                "It will likely be very slow or run out of memory. Load it anyway?",
                "Model is larger than the GPU", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) throw new OperationCanceledException();
            output($"Warning: loading {FormatBytes(weights)} of weights on {Target}, which has {FormatBytes(gpu.MemoryBytes)}.");
        }
        else if (weights + WorkingMemoryBytes > gpu.MemoryBytes)
        {
            output($"Warning: this model uses {FormatBytes(weights)} of {Target}'s {FormatBytes(gpu.MemoryBytes)}, leaving " +
                $"{FormatBytes(gpu.MemoryBytes - weights)} for working memory. Long conversations may become slow or run out of memory.");
        }
    }

    // OVMS chat models need OpenVINO tokenizer files beside the model. A folder with only Hugging Face's
    // tokenizer.json is an incomplete conversion, and OVMS cannot use it.
    private static void CheckTokenizerFiles(string modelPath)
    {
        string[] missing = ["openvino_tokenizer.xml", "openvino_detokenizer.xml"];
        missing = missing.Where(file => !File.Exists(Path.Combine(modelPath, file))).ToArray();
        if (missing.Length == 0) return;
        throw new InvalidOperationException(
            $"This model folder is missing {string.Join(" and ", missing)}, so OVMS cannot load it. " +
            "The download or conversion is incomplete. Convert it again (for example with OVMS Pull) or download a complete OpenVINO version.");
    }

    // Reserve a fixed working memory (KV cache) that fits beside the weights, so a long conversation cannot
    // grow into system memory. Graph files get the settings written in; models without a graph get command-line options.
    private IReadOnlyList<string> SetWorkingMemory(string modelPath, OvmsServer server)
    {
        server.ContextTokens = null;
        if (!_gpus.TryGetValue(Target, out var gpu) || gpu.MemoryBytes == 0)
        {
            output($"Working memory is not limited because the GPU's memory size is unknown. The selected KV size ({kvCacheSize.Text}) and precision ({kvCachePrecision.Text}) cannot be applied; press Check Workstation, then load again.");
            return [];
        }
        var selectedSize = ModelMemory.KvCacheSizes[kvCacheSize.SelectedIndex];
        var selectedPrecision = ModelMemory.KvCachePrecisions[kvCachePrecision.SelectedIndex];
        int? nativeTokens = ModelMemory.NativeContextTokens(modelPath);
        int? requestedTokens = selectedSize.Tokens ?? nativeTokens;
        if (selectedSize.Tokens is int selectedTokens && nativeTokens is int nativeLimit && selectedTokens > nativeLimit)
        {
            output($"The selected {selectedSize.Label} KV size exceeds this model's {nativeLimit:N0}-token native context; limiting it to the native maximum.");
            requestedTokens = nativeLimit;
        }
        else if (selectedSize.Tokens is null && nativeTokens is null)
        {
            output("The model's native context size could not be read; using the maximum KV cache that fits the GPU.");
        }
        int estimatePrecisionBits = selectedPrecision.Bits ?? 16;
        long? bytesPerToken = ModelMemory.BytesPerToken(modelPath, estimatePrecisionBits);
        if (requestedTokens is not null && bytesPerToken is null)
            output("The model's KV-cache size cannot be estimated from config.json; using the maximum KV cache that fits the GPU.");
        if (selectedPrecision.Bits is null)
            output("KV precision is Auto: OpenVINO will choose the precision. Memory estimates conservatively assume f16.");
        ulong weightBytes = GetWeightBytes(modelPath);
        int minimumCacheGigabytes = selectedSize.Tokens is null ? ModelMemory.NativeMaxCacheGigabytes : 1;
        int cacheGigabytes = requestedTokens is int contextTokens && bytesPerToken is long tokenBytes
            ? ModelMemory.CacheGigabytesForContext(gpu.MemoryBytes, weightBytes, tokenBytes, contextTokens, minimumCacheGigabytes)
            : ModelMemory.CacheGigabytes(gpu.MemoryBytes, weightBytes);
        if (selectedSize.Tokens is null && cacheGigabytes < ModelMemory.NativeMaxCacheGigabytes)
            output($"Only {cacheGigabytes} GB can be reserved for Native Max based on the estimated GPU-memory budget; the {ModelMemory.NativeMaxCacheGigabytes} GB target does not fit.");
        string? graphChange = OvmsGraph.SetMemory(modelPath, cacheGigabytes, selectedPrecision.Bits is null ? null : selectedPrecision.Label);
        IReadOnlyList<string> arguments;
        if (graphChange is null)
        {
            List<string> commandLine = ["--cache_size", cacheGigabytes.ToString()];
            if (selectedPrecision.Bits is not null)
                commandLine.AddRange(["--kv_cache_precision", selectedPrecision.Label]);
            arguments = commandLine;
        }
        else
        {
            arguments = [];
        }
        if (graphChange is { Length: > 0 }) output($"Updated {OvmsGraph.GraphPath(modelPath)}: {graphChange}.");
        int? estimatedTokens = ModelMemory.ContextTokens(modelPath, cacheGigabytes, estimatePrecisionBits);
        if (requestedTokens is int requested && estimatedTokens is int availableTokens && availableTokens < requested)
            output($"Only about {availableTokens:N0} KV tokens fit the available GPU memory, below the selected {requested:N0}-token size.");
        server.ContextTokens = requestedTokens is int desired && estimatedTokens is int estimated
            ? Math.Min(desired, estimated)
            : estimatedTokens;
        output($"Working memory: {cacheGigabytes} GB reserved on {Target} at " +
            (selectedPrecision.Bits is int bits ? $"{bits}-bit precision" : "OpenVINO's automatically selected KV precision") +
            (server.ContextTokens is { } tokens ? $", room for about {tokens:N0} tokens of conversation." : "."));
        return arguments;
    }

    // Approximate load size: the OpenVINO weight files (.bin), plus any GGUF file.
    internal static ulong GetWeightBytes(string folder) => Directory
        .EnumerateFiles(folder, "*", SearchOption.AllDirectories)
        .Where(file => Path.GetExtension(file).ToLowerInvariant() is ".bin" or ".gguf")
        .Aggregate(0UL, (total, file) => total + (ulong)new FileInfo(file).Length);

    public async Task CheckAsync(CancellationToken cancellationToken)
    {
        var devices = await Task.Run(() =>
        {
            OpenVinoRuntime.Configure();
            using OpenVinoSharp.Core core = new();
            var available = core.GetAvailableDevices();
            var targets = BuildCompileTargetChoices(core, available);
            var gpus = targets.Where(IsGpuCompileTarget)
                .Select(gpu => (Device: gpu, Info: DescribeGpu(core, gpu)))
                .Where(item => item.Info is not null)
                .ToDictionary(item => item.Device, item => item.Info!.Value, StringComparer.OrdinalIgnoreCase);
            return (Targets: targets, Devices: available.ToArray(), Gpus: gpus);
        }, cancellationToken);
        output($"{System.Runtime.InteropServices.RuntimeInformation.OSDescription}; {Environment.ProcessorCount} CPU threads");
        output($"OpenVINO devices: {string.Join(", ", devices.Devices)}");
        _gpus.Clear();
        foreach (var (device, info) in devices.Gpus)
        {
            _gpus[device] = info;
            output($"{device}: {info.Name}, {FormatBytes(info.MemoryBytes)} usable memory");
        }
        string previous = string.IsNullOrWhiteSpace(target.Text) ? _preferredTarget : target.Text;
        if (string.IsNullOrWhiteSpace(previous)) previous = _preferredTarget;
        string previousMulti = string.IsNullOrWhiteSpace(multiTarget.Text) ? _preferredMultiTarget : multiTarget.Text;
        string[] singles = devices.Targets.Where(value => !IsOpenVinoMultiTarget(value)).ToArray();
        string[] multis = devices.Targets.Where(IsOpenVinoMultiTarget).ToArray();
        target.Items.Clear();
        target.Items.AddRange(singles);
        if (multis.Length > 0) target.Items.Add("MULTI");
        multiTarget.Items.Clear();
        multiTarget.Items.AddRange(multis);
        int targetIndex = target.Items.IndexOf(previous);
        if (target.Items.Count > 0) target.SelectedIndex = targetIndex >= 0 ? targetIndex : 0;
        if (multis.Length > 0)
        {
            int multiIndex = multis.ToList().FindIndex(value => value.Equals(previousMulti, StringComparison.OrdinalIgnoreCase));
            multiTarget.SelectedIndex = multiIndex >= 0 ? multiIndex : 0;
        }
        SaveSelections();
        UpdateTarget();
        await ConnectAsync(cancellationToken);
    }

    public void UpdateTarget()
    {
        multiTarget.Enabled = target.Text == "MULTI";
        SaveSelections();
    }

    public async Task LoadAsync(int slotIndex, CancellationToken cancellationToken)
    {
        if (slotIndex != SelectedSlot) throw new InvalidOperationException("Select the model's port before loading it.");
        Uri selectedAddress = AddressFor(slotIndex);
        IPAddress bindAddress = RequireLocalAddress(selectedAddress);
        OvmsServer server = _servers[slotIndex];
        if (server.IsRunning) throw new InvalidOperationException($"Port {_serverPorts[slotIndex] ?? selectedAddress.Port} already has a running model. Unload it first.");
        int grpcPort = selectedAddress.Port + 1000;
        if (grpcPort > 65535) throw new InvalidOperationException("The selected REST port is too high to assign its gRPC port 1000 ports above it.");
        if (!PortAvailable(bindAddress, selectedAddress.Port) || !PortAvailable(bindAddress, grpcPort))
            throw new InvalidOperationException($"Port {selectedAddress.Port} or gRPC port {grpcPort} is already in use on {bindAddress}.");
        TextBox model = models[slotIndex];
        if (string.IsNullOrWhiteSpace(Target)) throw new InvalidOperationException("Choose a model target first. Press Check Workstation to find devices.");
        if (string.IsNullOrWhiteSpace(model.Text)) throw new InvalidOperationException("Select a model folder first.");
        var source = ModelSession.Resolve(model.Text.Trim(), Target);
        var capabilities = ClassifyModelRunPath(source.SelectedFolder, source.RuntimePath, source.Kind);
        string task = capabilities.RunPath switch
        {
            ModelRunPath.TextGeneration or ModelRunPath.VisionLanguage => "text_generation",
            ModelRunPath.TextToImage or ModelRunPath.ImageToImage => "image_generation",
            ModelRunPath.TextEmbedding => "embeddings",
            _ => throw new InvalidOperationException($"OVMS cannot serve this kind of model from here ({DescribeModelRunPath(capabilities.RunPath)})."),
        };
        string modelPath = FindOvmsModelFolder(source.SelectedFolder, source.RuntimePath);
        string modelName = Path.GetFileName(Path.TrimEndingDirectorySeparator(source.SelectedFolder)).ToLowerInvariant();
        string fullModelPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(modelPath));
        if (_servers.Select((server, index) => (server, index)).Any(slot => slot.server.IsRunning &&
            string.Equals(_modelPaths[slot.index], fullModelPath, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("This model is already running. Unload it before loading it again.");
        Uri serverAddress = new UriBuilder(Uri.UriSchemeHttp, bindAddress.ToString(), selectedAddress.Port).Uri;
        if (task == "text_generation" && source.Kind != ModelFileKind.Gguf) CheckTokenizerFiles(modelPath);
        CheckModelFits(modelPath);
        if (_servers.Any(running => running.IsRunning))
            output("Other models are running. Their memory use is not included in the model fit estimate; ensure enough shared hardware memory is available.");
        var replaced = OvmsGraph.SetDevice(modelPath, Target);
        if (replaced.Count > 0)
            output($"Updated {OvmsGraph.GraphPath(modelPath)}: device {string.Join(", ", replaced)} changed to {Target}.");
        output($"Loading {modelName} on {Target} with OVMS at {serverAddress}...");
        status.Text = $"Loading {modelName} on port {serverAddress.Port}...";
        try
        {
            IReadOnlyList<string> extra = task == "text_generation"
                ? [.. OvmsServer.ChatParserArguments(modelPath, modelName), .. SetWorkingMemory(modelPath, server)]
                : [];
            await server.StartAsync(ovmsExecutable.Text, ovmsPython.Text, modelPath, modelName, task, Target, serverAddress, extra, cancellationToken);
            _serverPorts[slotIndex] = selectedAddress.Port;
            _serverBindAddresses[slotIndex] = bindAddress;
            _modelPaths[slotIndex] = fullModelPath;
            _modelDetails[slotIndex] = $"Loaded: {modelName} on {server.Device}. {DescribeModelRunPath(capabilities.RunPath)}. OVMS task: {task}.";
        }
        finally { ShowStatus(); }
        output($"{modelName} is ready at {serverAddress}v3. Use the Chat tab to talk to it.");
    }

    private static bool PortAvailable(IPAddress address, int port)
    {
        using Socket socket = new(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        socket.ExclusiveAddressUse = true;
        try { socket.Bind(new IPEndPoint(address, port)); return true; }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse || ex.SocketErrorCode == SocketError.AccessDenied) { return false; }
    }

    private static IPAddress RequireLocalAddress(Uri uri) => FindLocalAddress(uri)
        ?? throw new InvalidOperationException("To load a model here, enter localhost or an IP address assigned to this workstation. Use Connect for a server on another machine.");

    private static IPAddress? FindLocalAddress(Uri uri)
    {
        if (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return IPAddress.Loopback;
        if (IPAddress.TryParse(uri.Host, out IPAddress? parsed) && IPAddress.IsLoopback(parsed)) return parsed;
        IPAddress[] localAddresses = NetworkInterface.GetAllNetworkInterfaces()
            .Where(network => network.OperationalStatus == OperationalStatus.Up)
            .SelectMany(network => network.GetIPProperties().UnicastAddresses)
            .Select(unicast => unicast.Address)
            .Append(IPAddress.Loopback)
            .Append(IPAddress.IPv6Loopback)
            .Distinct()
            .ToArray();
        if (IPAddress.TryParse(uri.Host, out parsed))
            return localAddresses.FirstOrDefault(address => address.Equals(parsed));
        try
        {
            return Dns.GetHostAddresses(uri.DnsSafeHost)
                .Select(address => localAddresses.FirstOrDefault(local => local.Equals(address)))
                .FirstOrDefault(address => address is not null);
        }
        catch (SocketException) { return null; }
    }

    private OvmsServer? ServerAt(Uri uri)
    {
        IPAddress? address = FindLocalAddress(uri);
        if (address is null) return null;
        int index = Array.FindIndex(_serverPorts, port => port == uri.Port);
        return index >= 0 && _serverBindAddresses[index]?.Equals(address) == true && _servers[index].IsRunning ? _servers[index] : null;
    }

    public int? ContextTokensFor(Uri address) => ServerAt(address)?.ContextTokens;

    public Uri[] GetChatAddresses()
    {
        List<Uri> addresses = [];
        for (int i = 0; i < _servers.Length; i++)
        {
            if (!_servers[i].IsRunning || _serverPorts[i] is not int port || _serverBindAddresses[i] is not IPAddress bindAddress) continue;
            addresses.Add(new UriBuilder(Uri.UriSchemeHttp, bindAddress.ToString(), port).Uri);
        }
        return addresses.ToArray();
    }

    public async Task<bool> UnloadAsync(int slotIndex)
    {
        OvmsServer server = _servers[slotIndex];
        if (!server.IsRunning)
        {
            output($"No model started by this app is running in this row. External servers must be stopped separately.");
            return false;
        }
        await server.StopAsync();
        _serverPorts[slotIndex] = null;
        _serverBindAddresses[slotIndex] = null;
        _modelDetails[slotIndex] = null;
        ShowStatus();
        return true;
    }

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        string[] models;
        try { models = await OvmsChat.ListModelsAsync(ChatEndpoint.OpenVino(Address), cancellationToken); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            output($"No OVMS server is answering at {Address}.");
            ShowStatus();
            return;
        }
        OvmsServer? server = ServerAt(Address);
        status.Text = server is not null ? $"Running (started here): {server.ModelName}" : $"Connected to a server started outside this app: {string.Join(", ", models)}";
        output($"OVMS at {Address} is serving: {(models.Length == 0 ? "no models yet" : string.Join(", ", models))}");
    }

    public void UpdateRunningModels()
    {
        for (int i = 0; i < Ports.Length; i++)
        {
            slotStatus[i].Text = _servers[i].IsRunning ? "Running" : "Stopped";
            if (!_servers[i].IsRunning)
            {
                _serverPorts[i] = null;
                _serverBindAddresses[i] = null;
            }
        }
        if (status.Text.StartsWith("Running (started here):", StringComparison.Ordinal) && SelectedServer() is null)
        {
            status.Text = "Not connected to an app-started server";
            details.Text = "No model loaded by this app on the selected port.";
        }
    }

    private OvmsServer? SelectedServer()
    {
        try { return ServerAt(Address); }
        catch (InvalidOperationException) { return null; }
    }

    public void ShowStatus()
    {
        UpdateRunningModels();
        OvmsServer? server = SelectedServer();
        status.Text = server is not null ? $"Running (started here): {server.ModelName}" : "Not connected to an app-started server";
        details.Text = server is not null ? _modelDetails[SelectedSlot] ?? $"Running: {server.ModelName}." : "No model loaded by this app on the selected port.";
    }

    public async ValueTask DisposeAsync()
    {
        List<Exception> errors = [];
        foreach (OvmsServer server in _servers)
        {
            try { await server.DisposeAsync(); }
            catch (Exception ex) { errors.Add(ex); }
        }
        if (errors.Count > 0) throw new AggregateException("Could not stop all OVMS servers.", errors);
    }
}
