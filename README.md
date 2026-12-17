# ModelStation

ModelStation is an all-in-one Windows desktop workbench for finding, downloading, pulling, serving, and chatting with OpenVINO models. It brings the model workflow and chat tools together in one interface, from getting a model to using it through OpenVINO Model Server (OVMS).

## What you can do

- **Downloads:** Find Hugging Face model files or a direct file URL, download them, and get a recommendation for when to use OVMS Pull. **Convert with OVMS Pull** copies a Hugging Face model name to the OVMS Pull tab and looks up recommended settings; review them before starting.
- **OVMS Pull:** Configure and preview pulls for Hugging Face exports or GGUF files, check the required tools, and start the pull. Downloads can prefill the pull settings.
- **Workstation:** Select a model and device, start or stop OVMS, or connect to a server that is already running.
- **Chat:** Stream replies from OVMS servers, attach images for compatible vision models, and use tools for web page reading, web search, files, and commands when enabled.

The chat's tokens/sec readout uses the server's completion-token count divided by the last model request's elapsed time, including prompt processing and communication. It updates after each completed request, excludes time spent running tools, and shows unavailable if token usage was not reported or the request did not complete.

Chat tools are optional: enable **Let the model use tools**. Search requires a nonempty Brave or Serper key. File and command tools require a selected working folder; the model can list, read, and write files in that folder and its subfolders without asking. Clear file, command, and current-information requests require a tool call; if the model only claims to act without calling one, Chat reports an error instead of treating the action as successful. The Output panel reports which tools are available. Results from every tool are shown in the transcript as well as returned to the model, so search results, command output, and file listings remain visible even if the model doesn't add a follow-up. Access outside the working folder asks for permission. Commands ask for approval unless **Run commands without asking** is enabled. Use these capabilities only with models and working folders you trust.

## Requirements and setup

- Windows with the .NET 10 SDK for building; the app uses Windows Desktop and ASP.NET Core 10 runtimes. OVMS also requires the [Microsoft Visual C++ Redistributable (x64)](https://aka.ms/vs/17/release/VC_redist.x64.exe).
- With OVMS program and Python DLL folder blank on the Setting tab, the app downloads OVMS 2026.4.1 from Intel on first use (about 140 MB), verifies its SHA-256 hash, and installs it under `%LOCALAPPDATA%\OpenVINO WorkStation\2026.4.1\ovms`. An internet connection and disk space are required for first use. The Output panel shows status and errors; Cancel stops the operation. Later uses work without downloading it again.
- Hugging Face model conversion still needs a separate working `optimum-cli.exe` in the export tools folder. Check Stack verifies the configured tools start; it cannot guarantee model-specific compatibility. Models and hardware requirements vary.
- The build restores OpenVINO runtime packages through NuGet. Git LFS is not needed for the current source tree or for people downloading a published app.

The included `ovms-settings.json` supplies model presets. Path changes on the Setting tab are saved to the Git-ignored `ovms-settings.local.json`; existing explicit paths take precedence over the automatically installed runtime. For a published app, the local settings file is beside the executable and is not included in publish output. Downloaded models and external export tools are not included.

ModelStation retains the previous default model folder (`OpenVINO Workbench Models`) and OVMS installation path so existing downloads remain available. When replacing an older published app, keep its `workbench.cfg` and `ovms-settings.local.json` beside the new executable to preserve settings.

### Updating OVMS

The automatic install uses a fixed tested version and does not update itself. To use a newer version, download a complete Windows release from [OpenVINO Model Server releases](https://github.com/openvinotoolkit/model_server/releases) and extract it to a separate folder. Stop the running model, then select that folder's `ovms.exe` on the Setting tab. Leave the Python DLL folder blank to use its `python` subfolder, or select the matching Python folder explicitly. Clear both fields to return to the automatic version. Do not mix DLLs or Python files from different releases. Check Stack shows the selected OVMS version; newer releases may change model or export compatibility.

Published app releases do not need to include OVMS: each user downloads it automatically on first use. The app does not download OVMS when connecting to an already-running server.

Build from the project directory:

```powershell
dotnet build 'ModelStation.csproj'
```

Run the built application, choose a target in **Workstation**, then select and load a model in the desired row. Focus a row's URL to select it, then use **Connect** to connect to an existing server. Use **Downloads** and **OVMS Pull** to obtain or prepare models, and **Chat** to interact with the served model.

Load up to four different models independently using the **Select**, **Load**, and **Unload** buttons. Each row shows its selected model first, an editable server URL (default `http://localhost:8000`, `:8020`, `:8040`, or `:8060`), and the model currently running there. Enter a complete URL such as `http://192.168.0.22:8020` to connect to any OVMS host and port; each row can use a different address. The default local REST ports are 8000, 8020, 8040, and 8060 (with gRPC ports 9000, 9020, 9040, and 9060). If a port is occupied, free it or choose another; running models are never replaced automatically. **Connect** checks the selected row's URL and switches Chat to that server. Switching servers starts a new chat. **Unload** stops only the app-started model in that row. External servers must be stopped separately. To load a model here, use `localhost` or an IP address assigned to this workstation; OVMS binds REST and gRPC to that address. Windows Firewall may need to allow the selected ports for other devices to connect. A server on another machine can be accessed with **Connect**, but this app cannot start or stop its process. Closing ModelStation stops all servers it started. Multiple models share available hardware memory; ensure sufficient capacity before loading them.

When loading a Phi-3 chat export whose template uses `<|end|>`, ModelStation adds the tokenizer's end-of-turn and end-of-text token IDs to the model's `generation_config.json`, retaining existing EOS IDs. OVMS must be restarted to pick up the change; connecting to an independently started server does not modify its configuration.

## Optional web search keys

On the Setting tab, select a private `WebSearchKey.txt` file or use **Create blank WebSearchKey.txt** to create a template. Provide either or both keys using these exact labels and a colon before each key:

```text
Serper Search API-Key: YOUR_SERPER_API_KEY
Brave Search API-Key: YOUR_BRAVE_API_KEY
```

Get your own keys from [Brave Search API](https://brave.com/search/api/) and/or [Serper](https://serper.dev/). Omit or leave blank any provider you do not use. Brave is tried first, with Serper as a fallback if configured. Without a key, web search is unavailable, but page reading remains available. The selected file is saved in `workbench.cfg` and takes effect immediately. Existing `SearchApiKeys.txt` files are still read when no file has been selected.

Key files are Git-ignored and excluded from publish output. Never commit, force-add, or distribute them; check older publish folders for leftover copies before sharing them.

For implementation details, see [CODE_MAP.md](CODE_MAP.md).
