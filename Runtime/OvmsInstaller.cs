using System.IO.Compression;
using System.Security.Cryptography;

namespace WorkStationC_;

internal static class OvmsInstaller
{
    private const string Version = "2026.5.1";
    private const string ArchiveUrl = "https://github.com/openvinotoolkit/model_server/releases/download/v2026.5.1/ovms_windows.zip";
    private const string ArchiveSha256 = "c78aea96296e15919b18c57c53cfdfde2e521844a56471df140930f46e7a680a";
    private static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };
    private static readonly SemaphoreSlim InstallLock = new(1, 1);

    internal static string DefaultDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OpenVINO WorkStation", Version);

    internal static async Task EnsureAvailableAsync(string configuredExecutable, Action<string> output, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(configuredExecutable)) return;
        await InstallReleaseAsync(DefaultDirectory, output, cancellationToken);
    }

    internal static Task InstallReleaseAsync(string directory, Action<string> output, CancellationToken cancellationToken) =>
        InstallAsync(Http, new Uri(ArchiveUrl), ArchiveSha256, directory, output, cancellationToken);

    internal static async Task InstallAsync(HttpClient client, Uri address, string expectedHash, string directory,
        Action<string> output, CancellationToken cancellationToken)
    {
        string destination = Path.Combine(directory, "ovms");
        if (File.Exists(Path.Combine(destination, "ovms.exe"))) return;
        await InstallLock.WaitAsync(cancellationToken);
        try
        {
            if (File.Exists(Path.Combine(destination, "ovms.exe"))) return;
            if (Directory.Exists(destination))
                throw new IOException($"OVMS installation is incomplete at {destination}. Remove or rename that folder before retrying.");
            Directory.CreateDirectory(directory);
            string staging = Path.Combine(directory, ".ovms-install-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(staging);
            try
            {
                string archivePath = Path.Combine(staging, "download.zip");
                output($"Downloading OVMS {Version} from Intel (approximately 150 MB). Use Cancel to stop.");
                using HttpResponseMessage response = await client.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                response.EnsureSuccessStatusCode();
                await using (Stream input = await response.Content.ReadAsStreamAsync(cancellationToken))
                await using (FileStream file = new(archivePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true))
                {
                    byte[] buffer = new byte[81920];
                    long downloaded = 0;
                    long nextReport = 16 * 1024 * 1024;
                    int count;
                    while ((count = await input.ReadAsync(buffer, cancellationToken)) > 0)
                    {
                        await file.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
                        downloaded += count;
                        if (downloaded >= nextReport)
                        {
                            output($"OVMS download: {downloaded / (1024 * 1024)} MB received.");
                            nextReport = downloaded + 16 * 1024 * 1024;
                        }
                    }
                }
                await using (FileStream file = File.OpenRead(archivePath))
                {
                    string hash = Convert.ToHexString(await SHA256.HashDataAsync(file, cancellationToken));
                    if (!hash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("OVMS download failed SHA-256 verification. No files were installed.");
                }
                output("Verified OVMS download; extracting files...");
                string extracted = Path.Combine(staging, "extracted");
                await Task.Run(() => ZipFile.ExtractToDirectory(archivePath, extracted), cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                string package = Path.Combine(extracted, "ovms");
                if (!File.Exists(Path.Combine(package, "ovms.exe")) || !Directory.Exists(Path.Combine(package, "python")))
                    throw new InvalidDataException("The OVMS package is missing its executable or Python folder.");
                Directory.Move(package, destination);
                output($"OVMS installed at {destination}.");
            }
            finally
            {
                Directory.Delete(staging, recursive: true);
            }
        }
        finally
        {
            InstallLock.Release();
        }
    }
}
