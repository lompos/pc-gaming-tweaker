using System.Diagnostics;
using GamingTweaker.Core.Catalog;
using GamingTweaker.Core.Engine;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using GamingTweaker.Core.Platform.Real;
using Xunit.Abstractions;

namespace GamingTweaker.Tests;

/// <summary>
/// Setzt jeden allgemeinen Tweak wirklich, liest ihn zurück, setzt ihn noch einmal und nimmt ihn zurück.
/// Läuft nur auf einem Wegwerf-Windows bei GitHub Actions, nie auf einem echten PC.
/// </summary>
[Collection("Echtes Windows")]
public sealed class IntegrationTests(ITestOutputHelper output) : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-echt").FullName;
    public void Dispose() => Directory.Delete(_dir, true);

    [ThrowawayFact]
    public void EveryGeneralTweak_AppliesTwiceAndUndoes()
    {
        Prepare();
        var sys = new OneRestorePointIsEnough(new RealSystem(readOnly: false));
        var info = HardwareProbe.ReadSystem();
        output.WriteLine($"{info.BuildText} | Nutzer {sys.User.Sid == System.Security.Principal.WindowsIdentity.GetCurrent().User!.Value}");
        var problems = new List<string>();

        foreach (var tweak in TweakCatalog.Build(sys, info).Where(t => t.SettingsUri is null))
        foreach (var option in tweak.Options.Count == 0 ? new string?[] { null } : tweak.Options.Select(o => o.Id).ToArray())
        {
            var name = $"{tweak.Id}{(option is null ? "" : "/" + option)} {tweak.Title}";
            var watch = Stopwatch.StartNew();
            try
            {
                if (tweak.WhyNotApplicable(sys, option) is { } reason) { output.WriteLine($"–  {name}: nicht anwendbar, {reason}"); continue; }
                var actions = tweak.ActionsFor(option);
                var before = actions.Select(a => a.Read(sys)).ToList();
                var log = new List<string>();
                var engine = new TweakEngine(sys, new BackupStore(Path.Combine(_dir, Guid.NewGuid() + ".json")), new Yes(), log.Add);

                var first = engine.Run([new(tweak, true, option)]).Results.Single();
                var second = engine.Run([new(tweak, true, option)]).Results.Single();
                var undo = first.Status == TweakStatus.AlreadySet ? null : engine.Undo([tweak.Id], [tweak]).Single();
                var different = actions.Zip(before).Where(x => !x.First.Matches(sys, x.Second)).Select(x => $"{x.First.Key}: vorher {x.Second}, jetzt {x.First.Read(sys)}").ToList();

                var good = first.Status is TweakStatus.Success or TweakStatus.RestartRequired or TweakStatus.AlreadySet
                           // B6 räumt nur auf. Danach gibt es nichts mehr zu tun.
                           && (second.Status == TweakStatus.AlreadySet || (tweak.Id == "B6" && second.Status == TweakStatus.NotApplicable)) && (undo is null || undo.Status == UndoStatus.Restored) && different.Count == 0;
                var line = $"{(good ? "OK" : "!!")} {name}: {first.Status}, {second.Status}, {undo?.Status} ({watch.ElapsedMilliseconds} ms) {(good ? "" : $"{first.Detail} | {second.Detail} | {undo?.Detail} | {string.Join("; ", different)}")}";
                output.WriteLine(line);
                if (good) continue;
                problems.Add(line);
                log.ForEach(l => output.WriteLine("      " + l));
            }
            catch (Exception ex)
            {
                problems.Add($"{name}: {ex.Message}");
                output.WriteLine($"!! {name}: {ex}");
            }
        }
        Assert.True(problems.Count == 0, string.Join('\n', problems));
    }

    /// <summary>Stellt Fälle her, die es auf einem frischen Windows nicht gibt, damit auch diese Tweaks wirklich laufen.</summary>
    private void Prepare()
    {
        Start("bcdedit.exe", "/set", "{current}", "disabledynamictick", "yes");
        Start("bcdedit.exe", "/set", "{current}", "useplatformtick", "yes");
        Start("sc.exe", "create", "AdobeARMservice", "binPath=", @"C:\Windows\System32\svchost.exe", "start=", "auto");
        var terminal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Packages\Microsoft.WindowsTerminal_8wekyb3d8bbwe\LocalState\settings.json");
        Directory.CreateDirectory(Path.GetDirectoryName(terminal)!);
        File.WriteAllText(terminal, "{\n  // Kommentar\n  \"defaultProfile\": \"{61c54bbd-c2c6-5271-96e7-009a87ff44bf}\"\n}");

        void Start(string exe, params string[] args)
        {
            using var p = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, exe), args) { CreateNoWindow = true })!;
            p.WaitForExit();
            output.WriteLine($"{exe} {string.Join(' ', args)}: {p.ExitCode}");
        }
    }

    [ThrowawayFact]
    public void RestorePoint_WorksOnWindows11()
    {
        var info = HardwareProbe.ReadSystem();
        var watch = Stopwatch.StartNew();
        var problem = Record.Exception(() => new RealSystem(readOnly: false).RestorePoints.Create("PC Gaming Tweaker"));
        output.WriteLine($"{info.BuildText}: {problem?.Message ?? "Wiederherstellungspunkt angelegt"} ({watch.ElapsedMilliseconds} ms)");
        if (info.BuildText.Contains("Windows 11")) Assert.Null(problem);
    }

    /// <summary>Ein Wiederherstellungspunkt je Tweak würde den Lauf um Minuten verlängern. Er hat einen eigenen Test.</summary>
    private sealed class OneRestorePointIsEnough(ISystem real) : ISystem, IRestorePoints
    {
        public IUserContext User => real.User;
        public IRegistry Registry => real.Registry;
        public IServiceManager Services => real.Services;
        public IPowerSettings Power => real.Power;
        public IUiEffects Ui => real.Ui;
        public IDisplays Displays => real.Displays;
        public IBluetooth Bluetooth => real.Bluetooth;
        public INetworkAdapters Network => real.Network;
        public IBootConfig Boot => real.Boot;
        public IFiles Files => real.Files;
        public IWindowsUpdateSource WindowsUpdate => real.WindowsUpdate;
        public IRestorePoints RestorePoints => this;
        public INvidiaSettings Nvidia => real.Nvidia;
        public IAmdSettings Amd => real.Amd;
        public void Create(string description) { }
    }

    private sealed class Yes : IInteraction
    {
        public bool ContinueWithoutRestorePoint(string reason) => true;
        public bool KeepChange(Tweak tweak, string question) => true;
        public bool OverwriteUserChange(string title) => true;
    }
}
