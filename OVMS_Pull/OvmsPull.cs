using static WorkStationC_.AppFiles;

namespace WorkStationC_;

internal static class OvmsPull
{
    internal const string OvmsSourceFormatExport = "HF export";

    internal const string OvmsSourceFormatGguf = "GGUF";

    internal static (string Executable, string PythonFolder) ResolveOvmsPaths(string executable, string pythonFolder, string appDirectory)
    {
        string resolvedExecutable = string.IsNullOrWhiteSpace(executable)
            ? Path.Combine(appDirectory, "ovms", "ovms.exe")
            : ExpandPathText(executable);
        string resolvedPython = string.IsNullOrWhiteSpace(pythonFolder)
            ? Path.Combine(Path.GetDirectoryName(Path.GetFullPath(resolvedExecutable))!, "python")
            : ExpandPathText(pythonFolder);
        return (resolvedExecutable, resolvedPython);
    }

    internal sealed class OvmsPullDefaults
    {
        public string OvmsExecutable { get; set; } = string.Empty;
        public string PythonRuntimePath { get; set; } = string.Empty;
        public string ExportToolsPath { get; set; } = string.Empty;
        public string SourceFormat { get; set; } = string.Empty;
        public string Task { get; set; } = "text_generation";
        public string PipelineType { get; set; } = "VLM";
        public string SourceModel { get; set; } = string.Empty;
        public string GgufFilename { get; set; } = string.Empty;
        public string ModelRepositoryPath { get; set; } = string.Empty;
        public string WeightFormat { get; set; } = "int8";
        public string LogPath { get; set; } = string.Empty;
        public bool OverwriteModels { get; set; } = true;
        public bool DebugLogging { get; set; } = true;
        public List<string> SourceFormats { get; set; } = new();
        public List<string> Tasks { get; set; } = new();
        public List<string> PipelineTypes { get; set; } = new();
        public List<string> SourceModels { get; set; } = new();
        public List<string> WeightFormats { get; set; } = new();
        public List<OvmsPullCommandBlock> Commands { get; set; } = new();

        public List<OvmsVersionExpectation> Versions { get; set; } = new();
    }

    internal sealed class OvmsPullCommandBlock
    {
        public string OvmsExecutable { get; set; } = string.Empty;
        public string SourceFormat { get; set; } = string.Empty;
        public string Task { get; set; } = string.Empty;
        public string PipelineType { get; set; } = string.Empty;
        public string SourceModel { get; set; } = string.Empty;
        public string GgufFilename { get; set; } = string.Empty;
        public string ModelRepositoryPath { get; set; } = string.Empty;
        public string WeightFormat { get; set; } = string.Empty;
        public string LogLevel { get; set; } = string.Empty;
        public string LogPath { get; set; } = string.Empty;
        public bool OverwriteModels { get; set; }
        public bool HasArguments =>
            !string.IsNullOrWhiteSpace(Task)
            || !string.IsNullOrWhiteSpace(PipelineType)
            || !string.IsNullOrWhiteSpace(SourceModel)
            || !string.IsNullOrWhiteSpace(GgufFilename)
            || !string.IsNullOrWhiteSpace(ModelRepositoryPath)
            || !string.IsNullOrWhiteSpace(WeightFormat)
            || !string.IsNullOrWhiteSpace(LogPath)
            || OverwriteModels;
    }

    internal sealed class OvmsPullPlan
    {
        public required string OvmsExecutable { get; init; }
        public required string PythonRuntimePath { get; init; }
        public required string ExportToolsPath { get; init; }
        public required string ModelRepositoryPath { get; init; }
        public required string SourceModel { get; init; }
        public string GgufFilename { get; init; } = string.Empty;
        public bool IsGgufPull { get; init; }
        public required string ExpectedModelFolder { get; init; }
        public string LogPath { get; init; } = string.Empty;
        public required IReadOnlyList<string> Arguments { get; init; }
    }

    internal sealed record OvmsVersionExpectation(
        string Name,
        string ExpectedVersion,
        bool Required,
        bool Strict);

    internal sealed class OvmsStackCheckResult
    {
        public bool CanRunPull { get; set; } = true;
        public List<string> Lines { get; } = new();
    }

    internal sealed class OvmsCommandResult
    {
        public int ExitCode { get; init; }
        public bool TimedOut { get; init; }
        public string StandardOutput { get; init; } = string.Empty;
        public string StandardError { get; init; } = string.Empty;
        public string StartError { get; init; } = string.Empty;
        public bool Started => string.IsNullOrWhiteSpace(StartError);
        public bool Succeeded => Started && !TimedOut && ExitCode == 0;
    }

    internal static OvmsPullDefaults LoadSettings()
    {
        string directory = GetProjectDirectory();
        string localPath = Path.Combine(directory, "ovms-settings.local.json");
        string defaultsPath = Path.Combine(directory, "ovms-settings.json");
        string path = File.Exists(localPath) ? localPath : defaultsPath;
        OvmsPullDefaults settings = System.Text.Json.JsonSerializer.Deserialize<OvmsPullDefaults>(File.ReadAllText(path))
            ?? throw new InvalidDataException("OVMS settings are empty.");

        if (File.Exists(localPath))
        {
            OvmsPullDefaults defaults = System.Text.Json.JsonSerializer.Deserialize<OvmsPullDefaults>(File.ReadAllText(defaultsPath))
                ?? throw new InvalidDataException("OVMS default settings are empty.");
            MergeMissingPresets(settings, defaults);
        }

        return settings;
    }

    internal static void MergeMissingPresets(OvmsPullDefaults settings, OvmsPullDefaults defaults)
    {
        foreach (string sourceModel in defaults.SourceModels)
        {
            if (!settings.SourceModels.Contains(sourceModel, StringComparer.OrdinalIgnoreCase))
            {
                settings.SourceModels.Add(sourceModel);
            }
        }

        foreach (OvmsPullCommandBlock preset in defaults.Commands)
        {
            if (!settings.Commands.Any(existing => existing.SourceModel.Equals(preset.SourceModel, StringComparison.OrdinalIgnoreCase)))
            {
                settings.Commands.Add(preset);
            }
        }
    }

    internal static void SaveSettings(OvmsPullDefaults settings)
    {
        string localPath = Path.Combine(GetProjectDirectory(), "ovms-settings.local.json");
        string json = System.Text.Json.JsonSerializer.Serialize(settings, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true,
        });
        WriteTextAtomically(localPath, json + Environment.NewLine);
    }

    internal static async Task<OvmsStackCheckResult> CheckOvmsPullVersionStackAsync(
        OvmsPullPlan plan,
        Func<string, string, string, IEnumerable<string>, int, Task<OvmsCommandResult>>? runCommand = null)
    {
        runCommand ??= RunOvmsCommandAsync;
        OvmsStackCheckResult result = new();
        IReadOnlyList<string> pathEntries = BuildOvmsPathPrefixEntries(plan);

        result.Lines.Add(string.Empty);
        result.Lines.Add("OVMS export stack check");
        result.Lines.Add("------------------------------------------------------------");
        result.Lines.Add($"OVMS program: {plan.OvmsExecutable}");
        result.Lines.Add($"Bundled Python DLL folder: {plan.PythonRuntimePath}");
        result.Lines.Add(plan.IsGgufPull
            ? "Source type: GGUF direct pull; Optimum/Transformers export packages are not used."
            : "Source type: Hugging Face export through OVMS/Optimum.");

        if (!File.Exists(plan.OvmsExecutable))
        {
            AddStackFailure(result, $"OVMS program not found: {plan.OvmsExecutable}");
        }

        if (!Directory.Exists(plan.PythonRuntimePath))
        {
            AddStackFailure(result, $"Bundled Python DLL folder not found: {plan.PythonRuntimePath}");
        }
        else
        {
            string? pythonDll = Directory.EnumerateFiles(plan.PythonRuntimePath, "python3*.dll")
                .FirstOrDefault(path => System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(path), @"^python3\d+\.dll$", System.Text.RegularExpressions.RegexOptions.IgnoreCase));
            if (pythonDll is not null)
            {
                result.Lines.Add($"OK: OVMS Python DLL found: {pythonDll}");
            }
            else
            {
                AddStackFailure(result, $"A versioned Python 3 DLL was not found in: {plan.PythonRuntimePath}");
            }
        }

        if (File.Exists(plan.OvmsExecutable) && Directory.Exists(plan.PythonRuntimePath))
        {
            OvmsCommandResult ovmsVersion = await runCommand(
                plan.OvmsExecutable,
                "--version",
                Path.GetDirectoryName(plan.OvmsExecutable) ?? GetProjectDirectory(),
                new[] { plan.PythonRuntimePath },
                15000);
            AppendCommandCheckOutput(result, "ovms --version", ovmsVersion);
        }

        if (plan.IsGgufPull)
        {
            result.Lines.Add("Skipped: GGUF pull does not need global optimum-cli, Transformers, or Optimum Intel.");
            FinishOvmsStackCheck(result);
            return result;
        }

        result.Lines.Add(string.IsNullOrWhiteSpace(plan.ExportToolsPath) ? "Optimum source: bundled exporter" : $"Optimum override: {plan.ExportToolsPath}");
        string? optimumCli = FindExecutableOnPath("optimum-cli.exe", GetOptimumDirectories(plan));
        if (string.IsNullOrWhiteSpace(optimumCli))
        {
            AddStackFailure(result, "optimum-cli.exe was not found in the selected exporter. Check the Optimum CLI setting or restore the bundled exporter.");
        }
        else
        {
            result.Lines.Add($"Optimum CLI: {optimumCli}");
            OvmsCommandResult exportHelp = await runCommand(
                optimumCli,
                "export openvino --help",
                Path.GetDirectoryName(plan.OvmsExecutable) ?? GetProjectDirectory(),
                pathEntries,
                60000);
            AppendCommandCheckOutput(result, "optimum-cli export openvino --help", exportHelp);
        }

        FinishOvmsStackCheck(result);
        return result;
    }

    internal static void AddStackFailure(OvmsStackCheckResult result, string message)
    {
        result.CanRunPull = false;
        result.Lines.Add($"FAIL: {message}");
    }

    internal static void AppendCommandCheckOutput(OvmsStackCheckResult result, string label, OvmsCommandResult commandResult)
    {
        if (!commandResult.Started)
        {
            AddStackFailure(result, $"{label} could not start: {commandResult.StartError}");
            return;
        }

        if (commandResult.TimedOut)
        {
            AddStackFailure(result, $"{label} timed out.");
            return;
        }

        if (commandResult.ExitCode != 0)
        {
            AddStackFailure(result, $"{label} exited with code {commandResult.ExitCode}.");
        }
        else
        {
            result.Lines.Add($"OK: {label}");
        }

        string[] lines = SplitTextLines(CombineCommandOutput(commandResult))
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();
        foreach (string line in commandResult.Succeeded ? lines.Take(8) : lines.TakeLast(40))
        {
            result.Lines.Add($"  {line}");
        }
    }

    internal static void FinishOvmsStackCheck(OvmsStackCheckResult result)
    {
        if (!result.CanRunPull)
        {
            result.Lines.Add("Result: stack check failed. Fix the items above before starting the pull.");
            return;
        }

        result.Lines.Add("Result: required commands started successfully. Model-specific export compatibility is checked during the pull.");
    }

    internal static IReadOnlyList<string> BuildOvmsPullArguments(
        string task,
        string pipelineType,
        string sourceModel,
        string ggufFilename,
        string modelRepositoryPath,
        string weightFormat,
        string logPath,
        bool overwriteModels,
        bool debugLogging,
        bool isGgufPull)
    {
        List<string> arguments = new()
        {
            "--pull",
            "--task",
            task,
            "--source_model",
            sourceModel,
            "--model_repository_path",
            modelRepositoryPath,
        };

        if (isGgufPull)
        {
            arguments.Add("--gguf_filename");
            arguments.Add(ggufFilename);
        }
        else
        {
            arguments.Add("--pipeline_type");
            arguments.Add(pipelineType);
            arguments.Add("--weight-format");
            arguments.Add(weightFormat);
        }

        if (overwriteModels)
        {
            arguments.Add("--overwrite_models");
        }

        arguments.Add("--log_level");
        arguments.Add(debugLogging ? "DEBUG" : "INFO");

        if (!string.IsNullOrWhiteSpace(logPath))
        {
            arguments.Add("--log_path");
            arguments.Add(logPath);
        }

        return arguments;
    }

    internal static void ValidateOvmsPullPlan(OvmsPullPlan plan)
    {
        if (!File.Exists(plan.OvmsExecutable))
        {
            throw new FileNotFoundException("OVMS program was not found.", plan.OvmsExecutable);
        }

        if (!Directory.Exists(plan.PythonRuntimePath))
        {
            throw new DirectoryNotFoundException($"Python DLL folder was not found: {plan.PythonRuntimePath}");
        }

        if (plan.IsGgufPull)
        {
            return;
        }

        IReadOnlyList<string> exportToolPaths = GetOptimumDirectories(plan);
        string? selectedCli = FindExecutableOnPath("optimum-cli.exe", exportToolPaths);
        if (selectedCli is null)
        {
            throw new FileNotFoundException($"Optimum CLI was not found in: {string.Join("; ", exportToolPaths)}. Select an installed optimum-cli.exe or restore the bundled exporter.");
        }

        string competingCli = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(plan.OvmsExecutable))!, "optimum-cli.exe");
        if (File.Exists(competingCli) && !Path.GetFullPath(selectedCli).Equals(competingCli, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"The Optimum CLI beside OVMS could override the selected exporter: {competingCli}. Remove or rename it, or select it in Settings.");
        }
    }

    internal static string WriteOvmsPullCommandScript(OvmsPullPlan plan)
    {
        string scriptPath = BuildOvmsPullCommandScriptPath(plan);
        Directory.CreateDirectory(Path.GetDirectoryName(scriptPath)
            ?? throw new InvalidOperationException("No parent folder exists for the OVMS command script."));

        IReadOnlyList<string> pathEntries = BuildOvmsPathPrefixEntries(plan);
        string pathPrefix = string.Join(Path.PathSeparator, pathEntries);
        string commandLine = BuildBatchCommandLine(plan.OvmsExecutable, plan.Arguments);

        System.Text.StringBuilder builder = new();
        builder.AppendLine("@echo off");
        builder.AppendLine($"title OVMS Pull - {plan.SourceModel}");
        builder.AppendLine($"cd /d {QuoteBatchArgument(Path.GetDirectoryName(plan.OvmsExecutable) ?? GetProjectDirectory())}");
        builder.AppendLine($"set \"PATH={pathPrefix};%PATH%\"");
        builder.AppendLine("echo OVMS Pull");
        builder.AppendLine($"echo Source model: {plan.SourceModel}");
        if (plan.IsGgufPull)
        {
            builder.AppendLine($"echo GGUF file: {plan.GgufFilename}");
        }

        builder.AppendLine($"echo Model folder: {plan.ModelRepositoryPath}");
        builder.AppendLine($"echo Expected output: {plan.ExpectedModelFolder}");
        if (!string.IsNullOrWhiteSpace(plan.LogPath))
        {
            builder.AppendLine($"echo Log file: {plan.LogPath}");
        }

        builder.AppendLine("echo.");
        builder.AppendLine("echo PATH check: Python on PATH may differ from the Optimum launcher interpreter.");
        builder.AppendLine("where python.exe");
        if (!plan.IsGgufPull)
        {
            builder.AppendLine("where optimum-cli.exe");
        }

        builder.AppendLine("echo.");
        builder.AppendLine("echo Running:");
        builder.AppendLine($"echo {commandLine}");
        builder.AppendLine("echo.");
        builder.AppendLine(commandLine);
        builder.AppendLine("set \"OVMS_EXIT=%ERRORLEVEL%\"");
        builder.AppendLine("echo.");
        builder.AppendLine("echo OVMS exited with code %OVMS_EXIT%.");
        builder.AppendLine($"if exist {QuoteBatchArgument(Path.Combine(plan.ExpectedModelFolder, "graph.pbtxt"))} echo Graph found: {Path.Combine(plan.ExpectedModelFolder, "graph.pbtxt")}");
        builder.AppendLine("echo.");
        builder.AppendLine("echo Close this Command Prompt when you are done.");
        builder.AppendLine("exit /b %OVMS_EXIT%");

        WriteTextAtomically(scriptPath, NormalizeTextFileLineEndings(builder.ToString()));
        return scriptPath;
    }

    internal static string BuildOvmsPullCommandScriptPath(OvmsPullPlan plan)
    {
        string folder = Path.Combine(Path.GetTempPath(), "OpenVINO-Workbench");
        string sourceName = SanitizePathSegment(plan.SourceModel.Replace('/', '-').Replace('\\', '-'));
        return Path.Combine(folder, $"ovms-pull-{sourceName}.cmd");
    }

    internal static IReadOnlyList<string> BuildOvmsPathPrefixEntries(OvmsPullPlan plan)
    {
        List<string> entries = new();

        if (!plan.IsGgufPull)
        {
            foreach (string exportPath in GetOptimumDirectories(plan))
            {
                entries.Add(exportPath);
                if (Path.GetFileName(exportPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
                    .Equals("Scripts", StringComparison.OrdinalIgnoreCase)
                    && Directory.GetParent(exportPath) is DirectoryInfo parent)
                {
                    entries.Add(parent.FullName);
                }
            }
        }

        entries.Add(plan.PythonRuntimePath);
        return entries
            .Where(entry => !string.IsNullOrWhiteSpace(entry))
            .Select(entry => Path.GetFullPath(entry))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    internal static IReadOnlyList<string> GetOptimumDirectories(OvmsPullPlan plan)
    {
        if (string.IsNullOrWhiteSpace(plan.ExportToolsPath))
            return [Path.Combine(AppContext.BaseDirectory, "optimum-exporter", "Scripts")];

        return SplitPathList(plan.ExportToolsPath).Select(path =>
        {
            if (!Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase)) return path;
            if (!Path.GetFileName(path).Equals("optimum-cli.exe", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Select an executable named optimum-cli.exe.");
            return Path.GetDirectoryName(Path.GetFullPath(path))!;
        }).ToArray();
    }

    internal static string? FindExecutableOnPath(string executableName, IEnumerable<string> pathEntries)
    {
        foreach (string pathEntry in pathEntries)
        {
            string fullEntry = Path.GetFullPath(pathEntry);
            string candidate = Path.Combine(fullEntry, executableName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    internal static async Task<OvmsCommandResult> RunOvmsCommandAsync(
        string fileName,
        string arguments,
        string workingDirectory,
        IEnumerable<string> pathPrefixEntries,
        int timeoutMilliseconds)
    {
        System.Diagnostics.ProcessStartInfo startInfo = new()
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = Directory.Exists(workingDirectory) ? workingDirectory : GetProjectDirectory(),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };

        string pathPrefix = string.Join(
            Path.PathSeparator,
            pathPrefixEntries
                .Where(entry => !string.IsNullOrWhiteSpace(entry))
                .Select(entry => Path.GetFullPath(entry))
                .Distinct(StringComparer.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(pathPrefix))
        {
            string existingPath = startInfo.EnvironmentVariables["PATH"] ?? Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            startInfo.EnvironmentVariables["PATH"] = pathPrefix + Path.PathSeparator + existingPath;
        }

        using System.Diagnostics.Process process = new() { StartInfo = startInfo };
        try
        {
            if (!process.Start())
            {
                return new OvmsCommandResult { ExitCode = -1, StartError = "Process.Start returned false." };
            }
        }
        catch (Exception ex)
        {
            return new OvmsCommandResult { ExitCode = -1, StartError = ex.Message };
        }

        Task<string> standardOutputTask = process.StandardOutput.ReadToEndAsync();
        Task<string> standardErrorTask = process.StandardError.ReadToEndAsync();
        Task waitTask = process.WaitForExitAsync();
        Task finishedTask = await Task.WhenAny(waitTask, Task.Delay(timeoutMilliseconds));
        bool timedOut = finishedTask != waitTask;
        if (timedOut)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch
            {
                // The process may have exited between the timeout and the kill attempt.
            }

            await process.WaitForExitAsync();
        }
        else
        {
            await waitTask;
        }

        string standardOutput = await standardOutputTask;
        string standardError = await standardErrorTask;
        return new OvmsCommandResult
        {
            ExitCode = timedOut ? -1 : process.ExitCode,
            TimedOut = timedOut,
            StandardOutput = standardOutput,
            StandardError = standardError,
        };
    }

    internal static string CombineCommandOutput(OvmsCommandResult commandResult)
    {
        return string.Join(
            Environment.NewLine,
            new[] { commandResult.StandardOutput, commandResult.StandardError }.Where(text => !string.IsNullOrWhiteSpace(text)));
    }

    internal static IEnumerable<string> SplitPathList(string pathList)
    {
        return pathList
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(path => Environment.ExpandEnvironmentVariables(path.Trim().Trim('"')))
            .Where(path => !string.IsNullOrWhiteSpace(path));
    }

    internal static string BuildBatchCommandLine(string executable, IEnumerable<string> arguments)
    {
        return QuoteBatchArgument(executable) + " " + string.Join(" ", arguments.Select(QuoteBatchArgument));
    }

    internal static string QuoteBatchArgument(string value)
    {
        return $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
    }

    internal static string BuildExpectedOvmsModelFolder(string modelRepositoryPath, string sourceModel)
    {
        string path = Path.GetFullPath(modelRepositoryPath);
        string[] parts = sourceModel
            .Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(SanitizePathSegment)
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .ToArray();

        if (parts.Length == 0)
        {
            return Path.Combine(path, "model");
        }

        foreach (string part in parts)
        {
            path = Path.Combine(path, part);
        }

        return path;
    }

}
