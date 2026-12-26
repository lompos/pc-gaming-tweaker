using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using GamingTweaker.Core;
using GamingTweaker.Core.Drivers;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Platform.Real;

namespace GamingTweaker.Services;

public sealed class RealAppServices(bool dryRun) : IAppServices
{
    private const string TechTool = "https://christitus.com/win";
    private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "PC Gaming Tweaker");

    private static readonly string LanguageFile = Path.Combine(Folder, "language.txt");

    /// <summary>Englisch, solange nichts anderes gewählt wurde.</summary>
    public static Language LoadLanguage()
    {
        try { return File.Exists(LanguageFile) && File.ReadAllText(LanguageFile).Trim() == "de" ? Language.German : Language.English; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return Language.English; }
    }

    public void SaveLanguage(Language language)
    {
        if (dryRun) return;
        try
        {
            ProtectedFolder.Prepare(Folder);
            File.WriteAllText(LanguageFile, language == Language.German ? "de" : "en");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException) { }
    }

    public bool DryRun => dryRun;
    public DateTimeOffset WindowsStarted => DateTimeOffset.Now.AddMilliseconds(-Environment.TickCount64);
    public string BackupPath => Path.Combine(Folder, "sicherung.json");

    public PcState Probe()
    {
        string? problem = null;
        IReadOnlyList<GpuInfo> gpus;
        try { gpus = HardwareProbe.Gpus(); }
        catch (Exception ex)
        {
            gpus = [];
            problem = Tr("The graphics card could not be detected: ", "Die Grafikkarte ließ sich nicht erkennen: ") + ex.Message;
        }

        // Die Schnittstellen nur ansprechen, wenn Karte und Treiber da sind. Sonst würde unnötig geladen und geweckt.
        var nvidia = gpus.Any(g => g is { Vendor: GpuVendor.Nvidia, DriverUsable: true }) ? new NvApi(dryRun) : null;
        var amd = gpus.Any(g => g is { Vendor: GpuVendor.Amd, DriverUsable: true }) ? new Adlx(dryRun) : null;
        gpus = gpus.Select(g => g switch
        {
            { Vendor: GpuVendor.Nvidia, DriverUsable: true } when nvidia?.Unavailable is not null => g with { State = DriverState.InterfaceSilent },
            _ => g,
        }).ToList();
        return new PcState(new RealSystem(dryRun, nvidia, amd), HardwareProbe.ReadSystem(), gpus, problem);
    }

    public bool? ResizableBar(GpuInfo gpu) => HardwareProbe.ResizableBar(gpu);

    public IRunLog OpenLog(PcState state, string mode)
    {
        if (dryRun) return new NoLog();
        ProtectedFolder.Prepare(Folder);
        var path = Path.Combine(Folder, "Logs", $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var log = new FileLog(path);
        log.Write($"PC Gaming Tweaker {typeof(RealAppServices).Assembly.GetName().Version?.ToString(3)}");
        log.Write($"Windows: {state.Info.BuildText} | {(state.Info.IsLaptop ? "Laptop" : "Desktop")} | {state.Info.CpuName}");
        foreach (var gpu in state.Gpus) log.Write(Tr("Graphics", "Grafik") + $": {gpu.Name} | {gpu.StateText}");
        log.Write(Tr("Mode", "Modus") + $": {mode}");
        return log;
    }

    /// <summary>Über den Explorer geöffnet laufen Browser und Einstellungen mit normalen Rechten statt als Administrator.</summary>
    public void OpenUri(string uri)
    {
        using var process = Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe")) { ArgumentList = { uri } });
    }

    // Mit einer Wartezeit größer 0 würde Windows offene Programme zwangsweise schließen. So fragt es bei ungespeicherter Arbeit nach.
    public void RestartPc()
    {
        if (dryRun) return;
        using var process = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "shutdown.exe")) { ArgumentList = { "/r", "/t", "0" }, CreateNoWindow = true, UseShellExecute = false });
    }

    public async Task RunTechTool()
    {
        if (dryRun) throw new InvalidOperationException(Tr("Not available in test mode.", "Im Testmodus nicht verfügbar."));
        using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
        {
            try
            {
                using var answer = await client.GetAsync(TechTool, HttpCompletionOption.ResponseHeadersRead);
                answer.EnsureSuccessStatusCode();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                throw new InvalidOperationException(Tr("The tool's website can't be reached. Check your internet connection and try again.",
                    "Die Seite des Tools ist nicht erreichbar. Prüfe deine Internetverbindung und versuch es noch einmal."), ex);
            }
        }
        var info = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe")) { UseShellExecute = true };
        foreach (var arg in new[] { "-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", $"irm {TechTool} | iex" }) info.ArgumentList.Add(arg);
        using var process = Process.Start(info) ?? throw new InvalidOperationException(Tr("PowerShell could not be started.", "PowerShell ließ sich nicht starten."));
        await process.WaitForExitAsync();
    }

    private sealed class NoLog : IRunLog
    {
        public string? FilePath => null;
        public void Write(string line) { }
        public void Dispose() { }
    }

    private sealed class FileLog(string path) : IRunLog
    {
        private readonly StreamWriter _writer = new(path, append: false, new UTF8Encoding(true)) { AutoFlush = true };
        public string? FilePath => path;
        public void Write(string line) => _writer.WriteLine($"{DateTime.Now:HH:mm:ss}  {line}");
        public void Dispose() => _writer.Dispose();
    }
}
