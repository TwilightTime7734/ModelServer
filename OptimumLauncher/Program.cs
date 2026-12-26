using System.Diagnostics;

string python = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "python.exe"));
if (!File.Exists(python))
{
    Console.Error.WriteLine($"Bundled Optimum Python not found: {python}");
    return 1;
}

ProcessStartInfo start = new(python) { UseShellExecute = false };
start.ArgumentList.Add("-c");
start.ArgumentList.Add("from optimum.commands.optimum_cli import main; main()");
foreach (string argument in args) start.ArgumentList.Add(argument);
try
{
    using Process process = Process.Start(start) ?? throw new InvalidOperationException("Python did not start.");
    await process.WaitForExitAsync();
    return process.ExitCode;
}
catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
{
    Console.Error.WriteLine($"Could not start bundled Optimum Python: {ex.Message}");
    return 1;
}
