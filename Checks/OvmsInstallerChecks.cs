using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using WorkStationC_;

internal static class OvmsInstallerChecks
{
    internal static async Task RunAsync(string root, Action<bool, string> check)
    {
        using MemoryStream data = new();
        using (ZipArchive archive = new(data, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (StreamWriter writer = new(archive.CreateEntry("ovms/ovms.exe").Open())) writer.Write("server");
            using (StreamWriter writer = new(archive.CreateEntry("ovms/python/python312.dll").Open())) writer.Write("python");
        }
        byte[] bytes = data.ToArray();
        string hash = Convert.ToHexString(SHA256.HashData(bytes));
        using FixtureHandler handler = new(bytes);
        using HttpClient client = new(handler);
        Uri url = new("https://fixture/ovms.zip");
        string destination = Path.Combine(root, "ovms-installer");
        await OvmsInstaller.InstallAsync(client, url, hash, destination, _ => { }, CancellationToken.None);
        check(File.ReadAllText(Path.Combine(destination, "ovms", "ovms.exe")) == "server"
            && File.Exists(Path.Combine(destination, "ovms", "python", "python312.dll")), "OVMS installer extracts verified package");
        await OvmsInstaller.InstallAsync(client, url, hash, destination, _ => { }, CancellationToken.None);
        check(handler.Requests == 1, "Installed OVMS is reused without downloading again");

        string badDestination = Path.Combine(root, "ovms-bad-hash");
        try
        {
            await OvmsInstaller.InstallAsync(client, url, new string('0', 64), badDestination, _ => { }, CancellationToken.None);
            throw new Exception("A download with an invalid hash was accepted.");
        }
        catch (InvalidDataException) { }
        check(!Directory.Exists(Path.Combine(badDestination, "ovms"))
            && !Directory.EnumerateFileSystemEntries(badDestination).Any(), "Failed OVMS verification leaves no installation or temporary files");

        using CancellationTokenSource cancelled = new();
        cancelled.Cancel();
        try
        {
            await OvmsInstaller.InstallAsync(client, url, hash, Path.Combine(root, "ovms-cancelled"), _ => { }, cancelled.Token);
            throw new Exception("A cancelled OVMS install was accepted.");
        }
        catch (OperationCanceledException) { }
        check(!Directory.Exists(Path.Combine(root, "ovms-cancelled")), "Cancelled OVMS installation leaves no files");
    }

    private sealed class FixtureHandler(byte[] data) : HttpMessageHandler
    {
        internal int Requests { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(data) });
        }
    }
}
