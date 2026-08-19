using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace E2ETests.Fixtures;

public sealed class AppFixture : IAsyncLifetime
{
    private Process? _process;
    private string? _testSettingsPath;
    private readonly StringBuilder _output = new();
    public string BaseUrl { get; private set; } = "";

    public async Task InitializeAsync()
    {
        var port = GetFreePort();
        BaseUrl = $"http://localhost:{port}";

        var projectDir = FindProjectDir();

        // appsettings.Development.json u source direktoriju — garantuje mock mode.
        // Fajl je u .gitignore pa ne utiče na repo.
        _testSettingsPath = Path.Combine(projectDir, "appsettings.Development.json");
        var testConfig = new Dictionary<string, object>
        {
            ["MockAuth"] = new Dictionary<string, object> { ["Enabled"] = true, ["ActiveUser"] = "qaengineer1" },
            ["MockSifarnik"] = new Dictionary<string, object> { ["Enabled"] = true },
        };
        await File.WriteAllTextAsync(_testSettingsPath, JsonSerializer.Serialize(testConfig));

        _process = new Process
        {
            StartInfo = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = projectDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            },
        };
        // Pokreni RBBH.TestAutomation.Api u istoj konfiguraciji u kojoj je buildan test projekt.
        // CI builda i testira Release; bez ovoga "dotnet run" default-a na Debug i
        // pokreće svjež Debug build/asset set koji workflow nikad nije validirao.
#if DEBUG
        const string configuration = "Debug";
#else
        const string configuration = "Release";
#endif

        _process.StartInfo.ArgumentList.Add("run");
        _process.StartInfo.ArgumentList.Add("--project");
        _process.StartInfo.ArgumentList.Add("RBBH.TestAutomation.Api.csproj");
        _process.StartInfo.ArgumentList.Add("--configuration");
        _process.StartInfo.ArgumentList.Add(configuration);
        _process.StartInfo.ArgumentList.Add("--no-launch-profile");
        _process.StartInfo.Environment["ASPNETCORE_URLS"] = BaseUrl;
        _process.StartInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";

        _process.OutputDataReceived += (_, e) => { if (e.Data is not null) _output.AppendLine(e.Data); };
        _process.ErrorDataReceived += (_, e) => { if (e.Data is not null) _output.AppendLine(e.Data); };

        _process.Start();
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        await WaitForAppReady(TimeSpan.FromSeconds(120));
    }

    public Task DisposeAsync()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill(entireProcessTree: true);
            _process.WaitForExit(5000);
        }
        _process?.Dispose();

        if (_testSettingsPath is not null && File.Exists(_testSettingsPath))
            File.Delete(_testSettingsPath);

        return Task.CompletedTask;
    }

    private async Task WaitForAppReady(TimeSpan timeout)
    {
        using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
        var deadline = DateTime.UtcNow + timeout;
        HttpStatusCode? lastStatus = null;
        while (DateTime.UtcNow < deadline)
        {
            if (_process is { HasExited: true })
                throw new InvalidOperationException(
                    $"App process exited with code {_process.ExitCode}.\nOutput:\n{_output}");
            try
            {
                var resp = await http.GetAsync(BaseUrl);
                lastStatus = resp.StatusCode;
                // Spreman tek kad "/" vrati 2xx. Redirect (npr. na login) ili 5xx znači
                // da mock mode/render nije ispravan — ne želimo da testovi krenu protiv
                // pokvarene stranice pa padnu s nejasnim "locator not visible".
                if (resp.IsSuccessStatusCode)
                    return;
            }
            catch { /* app not ready yet */ }
            await Task.Delay(1000);
        }
        throw new TimeoutException(
            $"App did not become ready within {timeout.TotalSeconds}s at {BaseUrl}. " +
            $"Last HTTP status: {(lastStatus is null ? "no response" : $"{(int)lastStatus} {lastStatus}")}.\n" +
            $"Output:\n{_output}");
    }

    private static int GetFreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static string FindProjectDir()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null)
        {
            var blazorProj = Path.Combine(dir, "src", "RBBH.TestAutomation.Api");
            if (Directory.Exists(blazorProj))
                return blazorProj;
            dir = Path.GetDirectoryName(dir);
        }
        throw new InvalidOperationException(
            $"Cannot find src/RBBH.TestAutomation.Api from {AppContext.BaseDirectory}");
    }
}
