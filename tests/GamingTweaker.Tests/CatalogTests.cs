using System.Text.RegularExpressions;
using GamingTweaker.Core;
using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Catalog;
using GamingTweaker.Core.Engine;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using GamingTweaker.Tests.Fakes;
using Microsoft.Win32;

namespace GamingTweaker.Tests;

public sealed class CatalogTests : IDisposable
{
    private const RegistryRoot U = RegistryRoot.User, M = RegistryRoot.Machine;
    private const string Explorer = @"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer";
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-test").FullName;
    private readonly FakeSystem _sys = new();
    public void Dispose()
    {
        Translation.Current = Language.English;
        Directory.Delete(_dir, true);
    }

    private static SystemInfo Info(bool laptop = false, string cpu = "AMD Ryzen 7 7700X", int build = 26200, int ubr = 9999) =>
        new(laptop, cpu, 8, 16, build, ubr, "Windows 11", [new(3200, 3200)], false);

    private IReadOnlyList<Tweak> Catalog(SystemInfo? info = null) => TweakCatalog.Build(_sys, info ?? Info());
    private Tweak Get(string id, SystemInfo? info = null) => Catalog(info).Single(t => t.Id == id);
    private TweakEngine Engine() => new(_sys, new BackupStore(Path.Combine(_dir, "s.json")), new Yes(), _ => { });
    private TweakResult Run(string id, string? option = null, SystemInfo? info = null) => Engine().Run([new PlanItem(Get(id, info), true, option)]).Results.Single();

    [Fact]
    public void AllApprovedGeneralTweaks_ExistExactlyOnce()
    {
        string[] approved = ["A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A9b", "A10", "A11", "A12", "A14", "A15a", "A15b", "A16a", "A16b", "A16c", "A16d", "A17",
            "A18", "A19", "A20", "A21", "B1", "B2", "B3", "B5", "B6", "W7", "W15", "W19", "W20", "W27", "W35"];
        Assert.Equal(approved.Order(StringComparer.Ordinal), Catalog().Select(t => t.Id).Order(StringComparer.Ordinal));
    }

    /// <summary>Vergleicht mit der freigegebenen Liste im Repo, damit Programm und Liste nicht auseinanderlaufen.</summary>
    [Theory]
    [InlineData(Language.English, "docs/tweak-list.md")]
    [InlineData(Language.German, "docs/de/Tweak-Liste.md")]
    public void RatingsAndTexts_MatchTheApprovedList(Language language, string file)
    {
        Translation.Current = language;
        var list = Normalize(RepoFile(file));
        GpuInfo[] cards = [DriverTweakTests.Rtx, DriverTweakTests.Radeon];
        var all = Catalog().Concat(TweakCatalog.Build(_sys, Info(), GpuMode.Nvidia, cards)).Concat(TweakCatalog.Build(_sys, Info(), GpuMode.Amd, cards));
        foreach (var t in all.Where(t => t.Id != "A9b"))
        {
            var text = t.Warning ?? t.Description;
            Assert.False(string.IsNullOrWhiteSpace(text), t.Id);
            // Zusätze wie "Das Netz ist dabei kurz weg." sind erlaubt, deshalb zählt der erste Satz.
            Assert.True(list.Contains(Normalize(Regex.Split(text!, @"(?<=\.) ")[0])), $"{t.Id}: Text steht nicht so in der Liste.");
            if (t.PossibleGain is { } gain) Assert.True(list.Contains(Normalize(gain)), $"{t.Id}: Der Grund für die Empfehlung fehlt in der Liste.");
        }
        static string Normalize(string s) => Regex.Replace(s, "[„“”‚‘\"']", "");
    }

    /// <summary>Die README nennt jeden Tweak mit der Einstufung und den Markierungen aus dem Programm.</summary>
    [Theory]
    [InlineData(Language.English, "README.md")]
    [InlineData(Language.German, "docs/de/README.md")]
    public void Readme_ListsEveryTweak(Language language, string file)
    {
        Translation.Current = language;
        var readme = RepoFile(file);
        GpuInfo[] cards = [DriverTweakTests.Rtx, DriverTweakTests.Radeon];
        string Marks(Tweak t) => (t.Rating switch { Rating.Recommended => "✅", Rating.Optional => "⚠", _ => "⛔" })
            + (t.Flags.HasFlag(TweakFlags.Security) ? "🔒" : "") + (t.Flags.HasFlag(TweakFlags.AntiCheat) ? "🎮" : "")
            + (t.UntestedNote is not null && t.Scope == TweakScope.General ? "🧪" : "");
        var missing = new[] { GpuMode.Nvidia, GpuMode.Amd }.SelectMany(m => TweakCatalog.Build(_sys, Info(), m, cards))
            .Where(t => t.Category != TweakCategory.Startup).Select(t => $"{Marks(t)} {t.Title}").Distinct().Where(x => !readme.Contains(x)).ToList();
        Assert.True(missing.Count == 0, string.Join("\n", missing));
    }

    private static string RepoFile(string name)
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "GamingTweaker.sln"))) dir = Path.GetDirectoryName(dir)!;
        return File.ReadAllText(Path.Combine(dir, name));
    }

    [Fact]
    public void EveryNonRecommended_HasAReason() =>
        Assert.All(Catalog(Info(true)).Where(t => t.Rating != Rating.Recommended), t => Assert.False(string.IsNullOrWhiteSpace(t.Warning), t.Id));

    [Fact]
    public void ActionKeys_AreUniqueInsideATweak() =>
        Assert.All(Catalog(), t => Assert.Equal(t.Actions.Count, t.Actions.Select(a => a.Key).Distinct().Count()));

    public static TheoryData<string, RegistryRoot, string, string, object> Values() => new()
    {
        { "A2", U, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1 },
        { "A4", M, @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2 },
        { "A5", M, @"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled", 0 },
        { "A8", U, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0 },
        { "A9", U, @"Software\Microsoft\Windows\CurrentVersion\PushNotifications", "ToastEnabled", 0 },
        { "A14", U, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-353696Enabled", 0 },
        { "A14", M, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 1 },
        { "A15a", U, @"Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsMSACloudSearchEnabled", 0 },
        { "A16b", M, @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings", "IsExpedited", 0 },
        { "A16c", M, @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings", "AllowAutoWindowsUpdateDownloadOverMeteredNetwork", 0 },
        { "A16d", M, @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings", "RestartNotificationsAllowed2", 0 },
        { "A17", M, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", 0 },
        { "A18", M, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Scheduling Category", "High" },
        { "A20", M, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", -1 },
        { "A21", M, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", 10 },
        { "B1", U, @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "HistoricalCaptureEnabled", 0 },
        { "W7", M, @"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", 0 },
    };

    [Theory, MemberData(nameof(Values))]
    public void Tweak_WritesTheApprovedValue(string id, RegistryRoot root, string path, string name, object expected)
    {
        // Ein Gegenwert als Start, denn wo der Standard schon passt, schreibt das Programm nichts.
        if (expected is int number) _sys.Registry.Seed(root, path, name, id == "A14" && root == M ? 3 : number is 0 or -1 or 10 ? 5 : 0);
        Assert.Contains(Run(id).Status, new[] { TweakStatus.Success, TweakStatus.RestartRequired });
        Assert.Equal(expected, _sys.Registry.Get(root, path, name)?.Value);
    }

    [Fact]
    public void PrioritySeparation_ReplacesOnlyDifferentValues()
    {
        const string path = @"SYSTEM\CurrentControlSet\Control\PriorityControl", name = "Win32PrioritySeparation";
        _sys.Registry.Seed(M, path, name, 2);
        Assert.Equal(TweakStatus.AlreadySet, Run("A19").Status);
        Assert.Equal(2, _sys.Registry.Get(M, path, name)!.Value);
        _sys.Registry.Seed(M, path, name, 0x18);
        Run("A19");
        Assert.Equal(0x26, _sys.Registry.Get(M, path, name)!.Value);
    }

    [Fact]
    public void WindowedOptimizations_KeepForeignParts()
    {
        const string path = @"Software\Microsoft\DirectX\UserGpuPreferences", name = "DirectXUserGlobalSettings";
        _sys.Registry.Seed(U, path, name, "VRROptimizeEnable=0;SwapEffectUpgradeEnable=0;", RegistryValueKind.String);
        Run("A3");
        Assert.Equal("VRROptimizeEnable=0;SwapEffectUpgradeEnable=1;", _sys.Registry.Get(U, path, name)!.Value);
        Engine().Undo(["A3"], Catalog());
        Assert.Equal("VRROptimizeEnable=0;SwapEffectUpgradeEnable=0;", _sys.Registry.Get(U, path, name)!.Value);
    }

    [Fact]
    public void MemoryIntegrity_Locked_IsNotApplicable()
    {
        _sys.Registry.Seed(M, @"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Locked", 1);
        Assert.Equal(TweakStatus.NotApplicable, Run("A5").Status);
        Assert.Equal(TweakFlags.Security | TweakFlags.AntiCheat, Get("A5").Flags);
    }

    [Fact]
    public void PowerPlan_IsDiscouragedOnLaptopAndDualCcdX3D()
    {
        Assert.Equal(Rating.Recommended, Get("A6").Rating);
        Assert.Contains("laptops", Get("A6", Info(laptop: true)).Warning);
        Assert.Equal(Rating.NotRecommended, Get("A6", Info(laptop: true)).Rating);
        Assert.Contains("3D cache", Get("A6", Info(cpu: "AMD Ryzen 9 9950X3D 16-Core Processor")).Warning);
    }

    [Fact]
    public void PowerPlan_FromAnotherTool_CountsAsSet()
    {
        var other = Guid.NewGuid();
        _sys.Power.Schemes[other] = "Ultimate Performance";
        _sys.Power.Activate(other);
        Assert.Equal(TweakStatus.AlreadySet, Run("A6").Status);
    }

    [Fact]
    public void PowerPlanAndTimeouts_UndoInOneGo()
    {
        var laptop = Info(laptop: true);
        Engine().Run([new PlanItem(Get("A6", laptop), true), new PlanItem(Get("W35", laptop), true)]);
        Assert.Equal(UltimatePowerPlanAction.OwnCopy, _sys.Power.ActiveScheme);
        var undo = Engine().Undo(["A6", "W35"], Catalog(laptop));
        Assert.All(undo, u => Assert.Equal(UndoStatus.Restored, u.Status));
        Assert.Equal(FakePower.Balanced, _sys.Power.ActiveScheme);
        Assert.False(_sys.Power.SchemeExists(UltimatePowerPlanAction.OwnCopy));
        Assert.False(_sys.Power.HibernateEnabled);
    }

    [Fact]
    public void EdgeBlock_KeepsExistingEntries()
    {
        _sys.Registry.Seed(U, Explorer + @"\DisallowRun", "1", "spiel.exe", RegistryValueKind.String);
        _sys.Registry.Seed(U, Explorer, "DisallowRun", 1);
        var before = _sys.Registry.Dump();
        Run("W20");
        Assert.Equal("msedge.exe", _sys.Registry.Get(U, Explorer + @"\DisallowRun", "2")!.Value);
        Assert.Equal("spiel.exe", _sys.Registry.Get(U, Explorer + @"\DisallowRun", "1")!.Value);
        Engine().Undo(["W20"], Catalog());
        Assert.Equal(before, _sys.Registry.Dump());
    }

    [Theory]
    [InlineData("{\n    // Kommentar\n    \"defaultProfile\": \"{alt}\",\n    \"profiles\": {}\n}")]
    [InlineData("{\n    \"profiles\": {}\n}")]
    public void Terminal_ChangesOnlyTheDefaultProfile(string original)
    {
        Assert.Equal(TweakStatus.NotApplicable, Run("W19").Status);
        _sys.Files.All[Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"PowerShell\7\pwsh.exe")] = "";
        var path = TerminalDefaultProfileAction.SettingsPath(_sys);
        _sys.Files.All[path] = original;
        Assert.Equal(TweakStatus.Success, Run("W19").Status);
        Assert.Contains(TerminalDefaultProfileAction.PowerShell7, _sys.Files.All[path]);
        Assert.Contains("\"profiles\": {}", _sys.Files.All[path]);
        Engine().Undo(["W19"], Catalog());
        Assert.Equal(original, _sys.Files.All[path]);
    }

    [Fact]
    public void Services_FromIntelOnly_AndRestoredRunning()
    {
        _sys.Services.All["LMS"] = new("LMS", ServiceStart.Automatic, true, "Jemand anderes");
        Assert.Equal(TweakStatus.NotApplicable, Run("W27").Status);
        _sys.Services.All["LMS"] = new("LMS", ServiceStart.Automatic, true, "Intel Corporation");
        Assert.Equal(TweakStatus.Success, Run("W27").Status);
        Assert.Equal((ServiceStart.Disabled, false), (_sys.Services.All["LMS"].Start, _sys.Services.All["LMS"].Running));
        Engine().Undo(["W27"], Catalog());
        Assert.Equal((ServiceStart.Automatic, true), (_sys.Services.All["LMS"].Start, _sys.Services.All["LMS"].Running));
    }

    [Fact]
    public void Timer_And_Ethernet_OnlyWhenPresent()
    {
        Assert.Equal(TweakStatus.NotApplicable, Run("B6").Status);
        Assert.Equal(TweakStatus.NotApplicable, Run("B5").Status);
        _sys.Boot.Values["useplatformclock"] = "yes";
        _sys.AddCard("{1}", "Intel(R) Ethernet Controller I226-V", "0001", ("*EEE", "1", "1"));
        Assert.Equal(TweakStatus.RestartRequired, Run("B6").Status);
        Assert.Empty(_sys.Boot.Values);
        Assert.Equal(TweakStatus.Success, Run("B5").Status);
        Assert.Equal("0", _sys.Registry.Get(M, @"SYSTEM\Class\0001", "*EEE")!.Value);
        Assert.Equal(["{1}"], _sys.Network.Restarted);
        Engine().Undo(["B5", "B6"], Catalog());
        Assert.Equal("yes", _sys.Boot.Values["useplatformclock"]);
        Assert.Equal("1", _sys.Registry.Get(M, @"SYSTEM\Class\0001", "*EEE")!.Value);
    }

    [Fact]
    public void OtherAdminAccount_SkipsWhatWouldHitTheWrongUser()
    {
        _sys.User.IsProcessUser = false;
        foreach (var id in new[] { "A7", "A8", "B3" }) Assert.Equal(TweakStatus.NotApplicable, Run(id).Status);
        Assert.Equal(TweakStatus.Success, Run("A9").Status);
    }

    [Fact]
    public void Startup_IsListedNeverPreselected_AndUndoable()
    {
        _sys.Registry.Seed(U, @"Software\Microsoft\Windows\CurrentVersion\Run", "Discord", "discord.exe", RegistryValueKind.String);
        var before = _sys.Registry.Dump();
        var t = Catalog().Single(x => x.Category == TweakCategory.Startup);
        Assert.False(t.IsPreselected);
        Run(t.Id);
        var state = (byte[])_sys.Registry.Get(U, @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", "Discord")!.Value;
        Assert.Equal((3, 12), (state[0], state.Length));
        Assert.Equal(TweakStatus.AlreadySet, Run(t.Id).Status);
        Engine().Undo([t.Id], Catalog());
        Assert.Equal(before, _sys.Registry.Dump());
    }

    [Fact]
    public void Untested_IsNeverPreselected() =>
        Assert.All(Catalog().Where(t => t.UntestedNote is not null || t.Rating != Rating.Recommended), t => Assert.False(t.IsPreselected, t.Id));

    [Fact]
    public void EveryTweak_ApplyThenUndo_LeavesNoTrace()
    {
        _sys.Services.All["LMS"] = new("LMS", ServiceStart.Automatic, true, "Intel Corporation");
        _sys.Services.All["AdobeARMservice"] = new("AdobeARMservice", ServiceStart.Automatic, true, "Adobe");
        _sys.Boot.Values["disabledynamictick"] = "yes";
        var before = State();
        var catalog = Catalog(Info(laptop: true));
        var report = Engine().Run(catalog.Select(t => new PlanItem(t, t.SettingsUri is null)).ToList());
        Assert.DoesNotContain(report.Results, r => r.Status == TweakStatus.Failed);
        Assert.NotEqual(before, State());

        var again = Engine().Run(catalog.Select(t => new PlanItem(t, t.SettingsUri is null)).ToList());
        Assert.DoesNotContain(again.Results, r => r.Status is TweakStatus.Success or TweakStatus.RestartRequired or TweakStatus.Failed);

        var undo = Engine().Undo(catalog.Select(t => t.Id).ToList(), catalog);
        Assert.DoesNotContain(undo, u => u.Status is UndoStatus.Failed or UndoStatus.KeptUserValue);
        Assert.Equal(before, State());
        Assert.Empty(new BackupStore(Path.Combine(_dir, "s.json")).Entries);

        string State() => string.Join("\n", _sys.Registry.Dump(), _sys.Power.ActiveScheme, _sys.Power.HibernateEnabled, _sys.Ui.Mouse, _sys.Bluetooth.IsOn,
            string.Join(",", _sys.Ui.Values), string.Join(",", _sys.Services.All.Values), string.Join(",", _sys.Boot.Values),
            string.Join(",", _sys.Displays.Modes), _sys.WindowsUpdate.MicrosoftUpdateRegistered);
    }

    [Fact]
    public void Hints_ShowOnlyWhatFits()
    {
        var gpu = GpuInfo.From(new GpuDevice(@"PCI\VEN_10DE&DEV_2786", "RTX", "NVIDIA", "nvlddmkm", 0, null, null, null));
        List<string> Ids(GpuMode mode, int ubr) => Hints.Build(_sys, Info(ubr: ubr), mode, [gpu], _ => true).Select(h => h.Id).ToList();
        Assert.Contains("B7", Ids(GpuMode.Nvidia, 100));
        Assert.DoesNotContain("B7", Ids(GpuMode.Nvidia, 9999));
        Assert.Contains("B8", Ids(GpuMode.Nvidia, 9999));
        Assert.DoesNotContain("B8", Ids(GpuMode.Amd, 9999));
    }

    private sealed class Yes : IInteraction
    {
        public bool ContinueWithoutRestorePoint(string reason) => true;
        public bool KeepChange(Tweak tweak, string question) => true;
        public bool OverwriteUserChange(string title) => false;
    }
}
