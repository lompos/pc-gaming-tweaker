using System.IO;
using GamingTweaker.Core;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Services;

namespace GamingTweaker.Tests.Fakes;

public sealed class FakeAppServices(PcState pc, string folder) : IAppServices
{
    public PcState Pc { get; set; } = pc;
    public bool DryRun { get; init; }
    public string BackupPath => Path.Combine(folder, "sicherung.json");
    public DateTimeOffset WindowsStarted { get; set; } = DateTimeOffset.Now.AddHours(-1);
    public List<string> Opened { get; } = [];
    public List<string> Log { get; } = [];
    public int Restarts { get; private set; }
    public Exception? TechToolProblem { get; set; }

    public PcState Probe() => Pc;
    public bool? ResizableBar(GpuInfo gpu) => true;
    public IRunLog OpenLog(PcState state, string mode) => new MemoryLog(Log);
    public void OpenUri(string uri) => Opened.Add(uri);
    public void RestartPc() => Restarts++;
    public Language? SavedLanguage { get; private set; }
    public void SaveLanguage(Language language) => SavedLanguage = language;
    public Task RunTechTool() => TechToolProblem is null ? Task.CompletedTask : Task.FromException(TechToolProblem);

    private sealed class MemoryLog(List<string> lines) : IRunLog
    {
        public string? FilePath => @"C:\Protokoll.txt";
        public void Write(string line) => lines.Add(line);
        public void Dispose() { }
    }
}
