using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using WorkStationC_;

internal static class ToolCallingChecks
{
    private const string ToolsJson = """
        [{"type":"function","function":{"name":"read_file","description":"Read a file","parameters":{"type":"object","properties":{"path":{"type":"string"},"lines":{"type":"integer"},"options":{"type":"object"}}}}},
         {"type":"function","function":{"name":"list_files","parameters":{"type":"object","properties":{}}}}]
        """;
    private const string JsonCall = """<tool_call>{"name":"read_file","arguments":{"path":"D:\\Notes\\世界.txt","lines":10}}</tool_call>""";
    private const string XmlCall = """
        <tool_call>
        <function=read_file>
        <parameter=path>
        123
        </parameter>
        <parameter=lines>
        10
        </parameter>
        <parameter=options>
        {"head":true}
        </parameter>
        </function>
        </tool_call>
        """;

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        Console.WriteLine("PASS: " + description);
    }

    private static ToolCalling Options(string extra = "")
    {
        using var document = JsonDocument.Parse("{\"tools\":" + ToolsJson + extra + "}");
        return ToolCalling.FromRequest(document.RootElement);
    }

    private static bool HasStreamProperty(string eventData, string name)
    {
        if (eventData == "[DONE]") return false;
        using JsonDocument document = JsonDocument.Parse(eventData);
        return ContainsProperty(document.RootElement, name);

        static bool ContainsProperty(JsonElement element, string propertyName)
        {
            if (element.ValueKind == JsonValueKind.Object)
                foreach (JsonProperty property in element.EnumerateObject())
                    if (property.NameEquals(propertyName) && property.Value.ValueKind != JsonValueKind.Null
                        || ContainsProperty(property.Value, propertyName)) return true;
            if (element.ValueKind == JsonValueKind.Array)
                return element.EnumerateArray().Any(item => ContainsProperty(item, propertyName));
            return false;
        }
    }

    private static void Reject(Action action, string description)
    {
        try { action(); }
        catch (Exception ex) when (ex is InvalidDataException or JsonException)
        {
            Check(true, description);
            return;
        }
        throw new Exception(description);
    }

    public static async Task RunAsync()
    {
        var tools = Options();
        var json = tools.Parse(JsonCall);
        using var args = JsonDocument.Parse(json.Calls.Single().Arguments);
        Check(args.RootElement.GetProperty("path").GetString() == "D:\\Notes\\世界.txt", "JSON calls preserve Windows paths and Unicode");
        var xml = tools.Parse(XmlCall);
        using var xmlArgs = JsonDocument.Parse(xml.Calls.Single().Arguments);
        Check(xmlArgs.RootElement.GetProperty("path").GetString() == "123"
            && xmlArgs.RootElement.GetProperty("lines").GetInt32() == 10
            && xmlArgs.RootElement.GetProperty("options").GetProperty("head").GetBoolean(), "XML calls use schema types for string, number and object arguments");
        var multiple = tools.Parse("Reading now.\n" + JsonCall + "\n" + XmlCall);
        Check(multiple.Calls.Count == 2 && multiple.Calls[0].Id != multiple.Calls[1].Id && multiple.Content.Trim() == "Reading now.",
            "Multiple calls receive distinct IDs and are removed from assistant content");
        Check(tools.Parse("<think>Example " + JsonCall + "</think>\nAnswer").Calls.Count == 0, "Calls inside reasoning are not executed");
        Check(tools.Parse("```\n" + JsonCall + "\n```").Calls.Count == 0, "Calls in fenced examples are not executed");
        Check(tools.Parse("Normal answer").Content == "Normal answer", "Automatic tool choice allows a normal answer");
        Check(!Options(",\"tool_choice\":\"none\"").Enabled, "tool_choice none disables tool parsing and prompting");
        Reject(() => Options(",\"tool_choice\":\"required\"").Parse("No call"), "Required calls cannot silently turn into text");
        Reject(() => Options(",\"parallel_tool_calls\":false").Parse(JsonCall + XmlCall), "Parallel calls disabled is enforced");
        Reject(() => tools.Parse(JsonCall.Replace("read_file", "delete_file")), "Unknown tool names are rejected");
        Reject(() => tools.Parse(JsonCall[..^12]), "Truncated tool calls cannot execute");
        Reject(() => tools.Parse("<tool_call>{\"name\":\"read_file\",\"arguments\":[]}</tool_call>"), "Arguments must be a JSON object");
        Reject(() => Options(",\"tool_choice\":{\"type\":\"function\",\"function\":{\"name\":\"missing\"}}"), "Named choices must exist");
        var named = Options(",\"tool_choice\":{\"type\":\"function\",\"function\":{\"name\":\"read_file\"}}");
        Check(named.Tools.Length == 1 && named.Required, "Named choice restricts model tool definitions");
        Check(tools.VisionPrompt("user: read it").Contains("read_file") && tools.VisionPrompt("user: read it").Contains("user: read it"),
            "Vision prompts include definitions and the conversation");
        // Closing-tag text inside JSON arguments must not terminate the surrounding call.
        Check(tools.Parse("<tool_call>{\"name\":\"read_file\",\"arguments\":{\"path\":\"</tool_call>\"}}</tool_call>").Calls.Count == 1,
            "JSON string contents do not break tool-call framing");
        await RunFileToolResultChecksAsync();
        await CheckHttpAsync();
    }

    public static async Task RunFileToolResultChecksAsync()
    {
        string keyDirectory = Path.Combine(AppFiles.GetProjectDirectory(), "session-state");
        Directory.CreateDirectory(keyDirectory);
        string keyPath = Path.Combine(keyDirectory, $"web-search-keys-{Guid.NewGuid():N}.txt");
        try
        {
            File.WriteAllText(keyPath, "Serper Search API-Key: serper-test\nBrave Search API-Key: brave-test\n");
            WebTools selected = WebTools.Load(keyPath);
            Check(selected.CanSearch && selected.Providers == "Brave and Serper"
                && selected.KeyFilePath == Path.GetFullPath(keyPath), "Selected web search key files load Brave and Serper stubs");
        }
        finally
        {
            if (File.Exists(keyPath)) File.Delete(keyPath);
        }
        var files = new FileTools(_ => false) { Root = AppContext.BaseDirectory };
        WebTools web = WebTools.Load();
        var chatTools = new ChatTools(web, files, new CommandTool(files, _ => false, () => false));
        string instructions = chatTools.Instructions();
        Check(chatTools.RequiresToolCall("Please list the files in the working folder"),
            "File-listing requests require the file tools");
        Check(chatTools.RequiresToolCall("Run a system call in the terminal"),
            "System-call requests require the command tool");
        Check(!chatTools.RequiresToolCall("The latest test is ready"),
            "Ordinary text does not spuriously require a tool");
        Check(!web.CanSearch || chatTools.RequiresToolCall("Search the web for the latest weather"),
            "Current-information requests require web search when a provider key is configured");
        Check(instructions.Contains("call the appropriate file tool before answering")
            && instructions.Contains("Never say you listed, read, or changed files until the tool returned a result"),
            "File requests require a tool result before the assistant claims completion");
        await CheckToolResultsVisibleAsync(chatTools);
    }

    private static async Task CheckHttpAsync()
    {
        using TcpListener probe = new(IPAddress.Loopback, 0);
        probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        LocalModelApiTextRequest? received = null;
        string output = JsonCall;
        using var server = new LocalModelApiServer(() => new() { LoadedModelName = "fixture" }, async (request, token) =>
        {
            received = request;
            // Feed fragments as the native engine does, including split delimiters and JSON.
            if (request.OnTextChunk is { } write)
                foreach (char character in output) { token.ThrowIfCancellationRequested(); await write(character.ToString()); }
            return LocalModelApiTextResult.Ok(output, "fixture", 0, 1, 20, 10);
        }, Console.WriteLine);
        server.Start(IPAddress.Loopback, port);
        try
        {
            using HttpClient client = new() { BaseAddress = new(server.BaseUrl), Timeout = TimeSpan.FromSeconds(10) };
            using var definitions = JsonDocument.Parse(ToolsJson);
            foreach (string route in new[] { "/v3/chat/completions", "/v1/chat/completions" })
            {
                foreach (string modelOutput in new[] { JsonCall, XmlCall })
                {
                    output = modelOutput;
                    using var response = await client.PostAsJsonAsync(route, new
                    {
                        messages = new[] { new { role = "user", content = "Read my file" } }, tools = definitions.RootElement,
                    });
                    response.EnsureSuccessStatusCode();
                    using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    var choice = body.RootElement.GetProperty("choices")[0];
                    var message = choice.GetProperty("message");
                    var call = message.GetProperty("tool_calls")[0];
                    Check(choice.GetProperty("finish_reason").GetString() == "tool_calls" && message.GetProperty("content").ValueKind == JsonValueKind.Null
                        && call.GetProperty("function").GetProperty("arguments").ValueKind == JsonValueKind.String, route + " returns a native tool call");
                    Check(received!.ToolCalling.Tools.Length == 2, "Tool definitions reach the generation handler");
                    string callId = call.GetProperty("id").GetString()!;
                    output = "The file contains hello.";
                    using var followup = await client.PostAsJsonAsync(route, new
                    {
                        messages = new object[] { new { role = "user", content = "Read my file" }, message.Clone(),
                            new { role = "tool", tool_call_id = callId, content = "hello" } }, tools = definitions.RootElement,
                    });
                    followup.EnsureSuccessStatusCode();
                    using var history = JsonDocument.Parse(received!.Messages[1]);
                    using var result = JsonDocument.Parse(received.Messages[2]);
                    Check(history.RootElement.GetProperty("tool_calls")[0].GetProperty("id").GetString() == callId
                        && result.RootElement.GetProperty("tool_call_id").GetString() == callId
                        && result.RootElement.GetProperty("content").GetString() == "hello", "Tool result round trip preserves call IDs and content");
                    using var answer = JsonDocument.Parse(await followup.Content.ReadAsStringAsync());
                    Check(answer.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() == output,
                        "Tool result round trip completes with an ordinary answer");

                    output = modelOutput + "\n" + JsonCall;
                    using var stream = await client.PostAsJsonAsync(route, new
                    {
                        messages = new[] { new { role = "user", content = "Read files" } }, tools = definitions.RootElement,
                        stream = true, stream_options = new { include_usage = true },
                    });
                    stream.EnsureSuccessStatusCode();
                    string sse = await stream.Content.ReadAsStringAsync();
                    string[] events = sse.Split('\n').Where(s => s.StartsWith("data: ")).Select(s => s[6..]).ToArray();
                    Check(events[^1] == "[DONE]" && events.Count(e => e == "[DONE]") == 1, "Tool stream terminates once");
                    int callIndex = Array.FindIndex(events, e => HasStreamProperty(e, "tool_calls"));
                    int finishIndex = Array.FindIndex(events, e => HasStreamProperty(e, "finish_reason"));
                    int usageIndex = Array.FindIndex(events, e => HasStreamProperty(e, "usage"));
                    using var callEvent = JsonDocument.Parse(events[callIndex]);
                    var calls = callEvent.RootElement.GetProperty("choices")[0].GetProperty("delta").GetProperty("tool_calls");
                    Check(calls.GetArrayLength() == 2 && calls[0].GetProperty("index").GetInt32() == 0 && calls[1].GetProperty("index").GetInt32() == 1,
                        "Fragmented model output becomes indexed SSE tool calls");
                    using var finish = JsonDocument.Parse(events[finishIndex]);
                    using var usage = JsonDocument.Parse(events[usageIndex]);
                    Check(finish.RootElement.GetProperty("choices")[0].GetProperty("finish_reason").GetString() == "tool_calls"
                        && usage.RootElement.GetProperty("usage").GetProperty("total_tokens").GetInt32() == 30, "Tool stream reports finish reason and token usage");
                }
            }
            output = "<tool_call>{broken";
            using var invalid = await client.PostAsJsonAsync("/v3/chat/completions", new
            {
                messages = new[] { new { role = "user", content = "Read it" } }, tools = definitions.RootElement, stream = true,
            });
            Check(invalid.StatusCode == HttpStatusCode.BadGateway && invalid.Content.Headers.ContentType?.MediaType == "application/json",
                "Malformed model calls return an HTTP error before SSE starts");
            using var invalidRequest = await client.PostAsJsonAsync("/v3/chat/completions", new
            {
                messages = new[] { new { role = "user", content = "Read it" } }, tools = "not an array",
            });
            Check(invalidRequest.StatusCode == HttpStatusCode.BadRequest, "Malformed tool definitions return HTTP 400");
        }
        finally { await server.StopAsync(); }
    }

    private static async Task CheckToolResultsVisibleAsync(ChatTools tools)
    {
        using TcpListener probe = new(IPAddress.Loopback, 0);
        probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        using HttpListener listener = new();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();
        const string toolCall = """
            data: {"choices":[{"delta":{"tool_calls":[{"index":0,"id":"call-list","type":"function","function":{"name":"list_files","arguments":"{\"path\":\".\"}"}}]}}]}

            data: [DONE]

            """;
        const string commandCall = """
            data: {"choices":[{"delta":{"tool_calls":[{"index":0,"id":"call-command","type":"function","function":{"name":"run_command","arguments":"{\"command\":\"echo safe\",\"shell\":\"cmd\"}"}}]}}]}

            data: [DONE]

            """;
        const string answer = """
            data: {"choices":[{"delta":{"content":"The tool returned."}}]}

            data: [DONE]

            """;
        Task serve = Task.Run(async () =>
        {
            for (int i = 0; i < 5; i++)
            {
                var context = await listener.GetContextAsync();
                using (var reader = new StreamReader(context.Request.InputStream))
                using (JsonDocument request = JsonDocument.Parse(await reader.ReadToEndAsync()))
                    Check(request.RootElement.GetProperty("tool_choice").GetString() == (i is 0 or 2 or 4 ? "required" : "auto"),
                        "Explicit tool requests are sent as required; tool follow-ups return to automatic choice");
                context.Response.ContentType = "text/event-stream";
                using (var writer = new StreamWriter(context.Response.OutputStream))
                {
                    await writer.WriteAsync(i switch { 0 => toolCall, 2 => commandCall, _ => answer });
                    await writer.FlushAsync();
                }
                context.Response.Close();
            }
        });
        List<string> results = [];
        var chat = new OvmsChat();
        ChatEndpoint endpoint = ChatEndpoint.OpenVino(new Uri($"http://127.0.0.1:{port}/"));
        Action<string, string> capture = (name, result) => results.Add($"{name}: {result}");
        await chat.SendAsync(endpoint, "fixture", "List the files", [], tools,
            _ => { }, _ => { }, capture, _ => { }, CancellationToken.None);
        await chat.SendAsync(endpoint, "fixture", "Run a command in the terminal", [], tools,
            _ => { }, _ => { }, capture, _ => { }, CancellationToken.None);
        bool missingCallRejected = false;
        try
        {
            await chat.SendAsync(endpoint, "fixture", "List the files again", [], tools,
                _ => { }, _ => { }, capture, _ => { }, CancellationToken.None);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("did not call a tool", StringComparison.Ordinal))
        {
            missingCallRejected = true;
        }
        await serve;
        Check(results.Count == 2 && results[0].StartsWith("list_files: Contents of ", StringComparison.Ordinal)
            && results[1] == "run_command: Error: the user did not allow this command.",
            "File and command tool results are delivered to the transcript during tool round trips");
        Check(missingCallRejected, "A model that only claims to use a requested tool is reported as an error");
    }
}
