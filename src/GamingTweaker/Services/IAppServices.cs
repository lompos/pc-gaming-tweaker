using GamingTweaker.Core;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.Services;

/// <param name="Problem">Warum die Erkennung nicht vollständig war, sonst null.</param>
public sealed record PcState(ISystem System, SystemInfo Info, IReadOnlyList<GpuInfo> Gpus, string? Problem);

/// <summary>Alles, was die Oberfläche außerhalb des Kerns braucht. Tests und Vorschaubilder setzen hier Schein-Daten ein.</summary>
public interface IAppServices
{
    bool DryRun { get; }
    string BackupPath { get; }
    DateTimeOffset WindowsStarted { get; }

    /// <summary>Liest Hardware und Treiber neu ein. Dauert, deshalb nie im Oberflächen-Thread aufrufen.</summary>
    PcState Probe();

    bool? ResizableBar(GpuInfo gpu);
    IRunLog OpenLog(PcState state, string mode);
    void OpenUri(string uri);
    void RestartPc();

    /// <summary>Merkt sich die Sprache für den nächsten Start. Klappt das nicht, gilt sie nur bis zum Schließen.</summary>
    void SaveLanguage(Language language);

    /// <summary>Öffnet die neueste Version des Chris Titus Tools und wartet, bis es geschlossen wird. Wirft mit verständlichem Grund.</summary>
    Task RunTechTool();
}

public interface IRunLog : IDisposable
{
    string? FilePath { get; }
    void Write(string line);
}
