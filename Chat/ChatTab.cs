using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace WorkStationC_;

internal sealed class ChatTab(OvmsChat chat, WebTools web, Func<Uri> address, Func<IEnumerable<Uri>> modelAddresses,
    ComboBox model, RichTextBox transcript, TextBox input, Label images, Label folder, Label speed, Button send,
    CheckBox useTools, CheckBox runCommandsWithoutAsking, CheckBox imageGeneration, Func<Uri, string, bool> isImageModel,
    Func<string> imageRoot, Func<Uri, int?> contextTokens, Action<string> output)
{
    private sealed record ChatModelChoice(string Name, ChatEndpoint Endpoint, bool IsDuplicate)
    {
        public override string ToString() => IsDuplicate ? $"{Name} ({Endpoint.Address.Authority})" : Name;
    }

    private sealed record ServerModels(ChatEndpoint Endpoint, string[] Models, bool Answered, string? Error = null);
    // Conversation size kept below 60% of what the model's reserved working memory holds (room for the
    // reply, tool results, and instructions), and at most 32,000 tokens so each message stays quick.
    private const int DefaultBudget = 24_000;
    private const int MaxBudget = 32_000;

    private int TokenBudget(Uri address) => contextTokens(address) is { } tokens
        ? Math.Clamp(tokens / 10 * 6, 4_000, MaxBudget)
        : DefaultBudget;

    private Uri? _modelAddress;
    private ChatModelChoice? _lastLocalChoice;
    private string? _conversationEndpoint;
    private string? _conversationModel;
    private readonly List<string> _images = [];
    private readonly StringBuilder _pendingReply = new();
    private readonly Stopwatch _lastReplyDraw = Stopwatch.StartNew();
    private readonly FileTools _files = new(question => AskPermission(transcript, question));
    private WebTools _web = web;
    private ChatTools Tools => new(_web, _files,
        new CommandTool(_files, question => AskPermission(transcript, question), () => runCommandsWithoutAsking.Checked));

    public bool IsReplying { get; private set; }

    public void UpdateModelMode()
    {
        if (model.SelectedItem is ChatModelChoice choice)
            imageGeneration.Checked = isImageModel(choice.Endpoint.Address, choice.Name);
    }

    public void UpdateWebTools(WebTools web)
    {
        _web = web;
        ShowToolStatus();
    }

    public void ShowToolStatus()
    {
        string search = _web.CanSearch
            ? $"web search with {_web.Providers} (keys from {_web.KeyFilePath})"
            : $"web search unavailable (no keys found in {_web.KeyFilePath})";
        string local = _files.Root is null
            ? "file and command tools are off until you choose a Working Folder"
            : $"file tools are available in {_files.Root}; commands {(runCommandsWithoutAsking.Checked ? "run without asking" : "require approval")}";
        output($"Chat tools {(useTools.Checked ? "enabled" : "disabled")}: {search}; web page reading available; {local}.");
    }

    public void ChooseFolder()
    {
        using FolderBrowserDialog dialog = new()
        {
            Description = "Choose the working folder. The model can read and write files here and in its subfolders without asking.",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true,
            SelectedPath = _files.Root ?? string.Empty,
        };
        if (dialog.ShowDialog(transcript.FindForm()) != DialogResult.OK) return;
        _files.Root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(dialog.SelectedPath));
        // The folder path is only known at runtime.
        folder.Text = $"Working folder: {_files.Root}";
        output($"Chat working folder: {_files.Root}. The model can list, read, and write files there and in its subfolders. Anything else asks you first.");
        ShowToolStatus();
    }

    public void ClearFolder()
    {
        _files.Root = null;
        folder.Text = "Working folder: none (the model cannot use your files)";
        output("Chat working folder cleared.");
        ShowToolStatus();
    }

    // Yes allows this one action, No refuses it, and Cancel stops the whole reply.
    private static bool AskPermission(Control owner, string question)
    {
        if (owner.InvokeRequired) return (bool)owner.Invoke(AskPermission, owner, question);
        var answer = MessageBox.Show(owner.FindForm(),
            $"{question}\n\nYes = allow   No = refuse this one   Cancel = stop the reply",
            "Allow this?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer == DialogResult.Cancel) throw new OperationCanceledException("The user stopped the reply.");
        return answer == DialogResult.Yes;
    }

    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        Uri currentAddress = address();
        if (_modelAddress is not null && _modelAddress != currentAddress) NewChat();
        _modelAddress = currentAddress;
        ChatModelChoice? previous = _lastLocalChoice ?? model.SelectedItem as ChatModelChoice;
        ChatEndpoint[] endpoints = modelAddresses().Append(currentAddress).Select(ChatEndpoint.OpenVino).ToArray();
        endpoints = endpoints.GroupBy(EndpointKey, StringComparer.OrdinalIgnoreCase).Select(group => group.First()).ToArray();
        ServerModels[] servers = await Task.WhenAll(endpoints.Select(ListModelsAsync));
        foreach (var server in servers.Where(server => server.Error is not null))
            output($"Could not list models from {server.Endpoint.Address.Authority} ({server.Endpoint.ApiVersion}): {server.Error}");
        ChatModelChoice[] choices = servers.Where(server => server.Answered)
            .SelectMany(server => server.Models.Select(name => (name, server.Endpoint)))
            .GroupBy(choice => choice.name, StringComparer.OrdinalIgnoreCase)
            .SelectMany(group => group.Select(choice => new ChatModelChoice(choice.name, choice.Endpoint, group.Count() > 1)))
            .ToArray();
        model.Items.Clear();
        model.Items.AddRange(choices);
        if (choices.Length == 0)
        {
            if (servers.Any(server => server.Answered)) output("The selected OVMS server has no models yet.");
            else output($"No local OVMS server is answering at {currentAddress}.");
            return;
        }
        int selected = Array.FindIndex(choices, choice => previous is not null &&
            choice.Name == previous.Name && EndpointKey(choice.Endpoint) == EndpointKey(previous.Endpoint));
        if (previous is not null && selected < 0) NewChat();
        model.SelectedIndex = selected >= 0 ? selected : 0;
        _lastLocalChoice = model.SelectedItem as ChatModelChoice;
        output($"Chat OVMS models: {string.Join(", ", choices.Select(choice => choice.ToString()))}");

        async Task<ServerModels> ListModelsAsync(ChatEndpoint endpoint)
        {
            try
            {
                string[] available = await OvmsChat.ListModelsAsync(endpoint, cancellationToken);
                return new ServerModels(endpoint, available, true);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
            {
                return new ServerModels(endpoint, [], false, ex.Message);
            }
        }
    }

    private static string EndpointKey(ChatEndpoint endpoint)
    {
        string host = endpoint.Address.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ? "127.0.0.1" : endpoint.Address.Host;
        return $"{endpoint.Address.Scheme}://{host}:{endpoint.Address.Port}/{endpoint.ApiVersion}";
    }

    public async Task SendAsync(CancellationToken cancellationToken)
    {
        string text = input.Text.Trim();
        if (text.Length == 0) return;
        if (model.Items.Count == 0 || _modelAddress != address()) await RefreshAsync(cancellationToken);
        if (model.SelectedItem is not ChatModelChoice choice) throw new InvalidOperationException("Choose a model on the Chat tab first.");
        if (imageGeneration.Checked && _images.Count > 0)
            throw new InvalidOperationException("Image generation mode does not support attached images. Remove the attachments or start a new chat.");
        string endpointKey = EndpointKey(choice.Endpoint);
        if (_conversationEndpoint != endpointKey || _conversationModel != choice.Name)
        {
            NewChat();
            _conversationEndpoint = endpointKey;
            _conversationModel = choice.Name;
        }
        string[] attached = [.. _images];
        Append($"You: {text}{(attached.Length > 0 ? $"  [{attached.Length} image(s)]" : string.Empty)}{Environment.NewLine}", Color.LightSkyBlue);
        input.Clear();
        ClearImages();
        Append($"{choice.Name}: ", Color.LightGreen);
        // While a reply is coming in, the Send button stops it. The text changes so that is obvious.
        IsReplying = true;
        send.Text = "Stop";
        UpdateSpeed(null);
        try
        {
            if (imageGeneration.Checked)
            {
                byte[] bytes = await OvmsChat.GenerateImageAsync(choice.Endpoint, choice.Name, text, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                using var stream = new MemoryStream(bytes);
                using var generated = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
                string directory = Path.Combine(imageRoot(), "Generated Images");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, $"image-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.png");
                using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    generated.Save(file, System.Drawing.Imaging.ImageFormat.Png);
                Append($"Image saved: {path}", Color.LightGreen);
                output($"Generated image saved to {path}");
            }
            else
            {
                chat.TokenBudget = TokenBudget(choice.Endpoint.Address);
                await chat.SendAsync(choice.Endpoint, choice.Name, text, attached, useTools.Checked ? Tools : null,
                    AppendReply, AppendToolNote, AppendToolResult, UpdateSpeed, cancellationToken);
                if (chat.LastDroppedExchanges > 0)
                    output($"Removed the {chat.LastDroppedExchanges} oldest exchange(s) to keep the conversation within the model's working memory.");
                int tokens = chat.ConversationCharacters / 4;
                output($"Conversation size: about {tokens:N0} of {chat.TokenBudget:N0} tokens allowed; older exchanges are removed past that.");
            }
        }
        catch (OperationCanceledException)
        {
            FlushReply();
            Append($"{Environment.NewLine}(stopped)", Color.Silver);
            throw;
        }
        catch (RepeatingReplyException ex)
        {
            FlushReply();
            Append($"{Environment.NewLine}({ex.Message})", Color.Gold);
            output(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            FlushReply();
            Append($"{Environment.NewLine}(error: {ex.Message})", Color.Salmon);
            throw;
        }
        finally
        {
            FlushReply();
            Append(Environment.NewLine + Environment.NewLine, transcript.ForeColor);
            send.Text = "Send";
            IsReplying = false;
        }
    }

    public void AttachImages()
    {
        using OpenFileDialog dialog = new()
        {
            Title = "Choose images to send with your next message",
            Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.webp",
            Multiselect = true,
        };
        if (dialog.ShowDialog(transcript.FindForm()) != DialogResult.OK) return;
        _images.AddRange(dialog.FileNames);
        images.Text = $"Images for next message: {string.Join(", ", _images.Select(Path.GetFileName))}";
    }

    public void NewChat()
    {
        chat.Clear();
        transcript.Clear();
        ClearImages();
        UpdateSpeed(null);
    }

    private void UpdateSpeed(double? tokensPerSecond) => speed.Text = tokensPerSecond is double value
        ? $"Tokens/sec: {value:N1} (last request, including prompt processing)"
        : "Tokens/sec: unavailable";

    private void ClearImages()
    {
        _images.Clear();
        images.Text = "No images attached.";
    }

    // Replies arrive a few characters at a time. Collect them and draw about ten times a second
    // so the transcript stays still enough to read.
    private void AppendReply(string text)
    {
        _pendingReply.Append(text);
        if (_lastReplyDraw.ElapsedMilliseconds >= 100) FlushReply();
    }

    private void AppendToolNote(string note)
    {
        FlushReply();
        Append($"{Environment.NewLine}[{note}]{Environment.NewLine}", Color.Silver);
    }

    private void AppendToolResult(string name, string result)
    {
        FlushReply();
        Append($"Tool result ({name}):{Environment.NewLine}{result}{Environment.NewLine}", Color.Silver);
    }

    private void FlushReply()
    {
        _lastReplyDraw.Restart();
        if (_pendingReply.Length == 0) return;
        string text = _pendingReply.ToString();
        _pendingReply.Clear();
        Append(text, transcript.ForeColor);
    }

    // Adds text at the end without moving the reader: follows new text only when already at the bottom,
    // keeps the scroll position and any selection otherwise, and draws once per call.
    private void Append(string text, Color color)
    {
        if (transcript.InvokeRequired) { transcript.BeginInvoke(Append, text, color); return; }
        IntPtr handle = transcript.Handle;
        bool followEnd = IsScrolledToBottom(handle);
        Point scroll = default;
        SendMessage(handle, EM_GETSCROLLPOS, IntPtr.Zero, ref scroll);
        int selectionStart = transcript.SelectionStart;
        int selectionLength = transcript.SelectionLength;
        SendMessage(handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        try
        {
            transcript.Select(transcript.TextLength, 0);
            transcript.SelectionColor = color;
            transcript.SelectedText = text;
            transcript.Select(selectionStart, selectionLength);
            if (followEnd) SendMessage(handle, WM_VSCROLL, (IntPtr)SB_BOTTOM, IntPtr.Zero);
            else SendMessage(handle, EM_SETSCROLLPOS, IntPtr.Zero, ref scroll);
        }
        finally
        {
            SendMessage(handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            transcript.Invalidate();
        }
    }

    private static bool IsScrolledToBottom(IntPtr handle)
    {
        SCROLLINFO info = new() { cbSize = (uint)Marshal.SizeOf<SCROLLINFO>(), fMask = SIF_ALL };
        if (!GetScrollInfo(handle, SB_VERT, ref info)) return true;
        return info.nPage == 0 || info.nPos + (int)info.nPage >= info.nMax - 2;
    }

    private const int WM_SETREDRAW = 0x000B;
    private const int WM_VSCROLL = 0x0115;
    private const int SB_BOTTOM = 7;
    private const int SB_VERT = 1;
    private const uint SIF_ALL = 0x17;
    private const int EM_GETSCROLLPOS = 0x0400 + 221;
    private const int EM_SETSCROLLPOS = 0x0400 + 222;

    [StructLayout(LayoutKind.Sequential)]
    private struct SCROLLINFO
    {
        public uint cbSize;
        public uint fMask;
        public int nMin;
        public int nMax;
        public uint nPage;
        public int nPos;
        public int nTrackPos;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref Point lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetScrollInfo(IntPtr hWnd, int nBar, ref SCROLLINFO info);
}
