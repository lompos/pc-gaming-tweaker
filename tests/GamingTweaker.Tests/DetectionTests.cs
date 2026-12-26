using GamingTweaker.Core.Catalog;
using GamingTweaker.Core.Engine;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using GamingTweaker.Tests.Fakes;
using Microsoft.Win32;

namespace GamingTweaker.Tests;

/// <summary>Erkennt das Programm, was schon eingestellt ist, egal wer es war?</summary>
public sealed class DetectionTests : IDisposable
{
    private const RegistryRoot U = RegistryRoot.User, M = RegistryRoot.Machine;
    private const string Hags = @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", Integrity = @"SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity";
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-test").FullName;
    private readonly FakeSystem _sys = new();
    public void Dispose() => Directory.Delete(_dir, true);

    private Tweak Get(string id, bool? integrity = null) => TweakCatalog.Build(_sys, Info(integrity)).Single(t => t.Id == id);
    private StateKind State(string id, string? option = null, bool? integrity = null) => TweakState.Read(Get(id, integrity), option, _sys).Kind;
    private TweakEngine Engine() => new(_sys, new BackupStore(Path.Combine(_dir, "s.json")), new Yes(), _ => { });

    public static TheoryData<string> Cards() => ["Realtek Gaming 2.5GbE Family Controller", "Intel(R) Ethernet Controller I226-V",
        "Intel(R) Ethernet Connection (7) I219-V", "Killer E3100G 2.5 Gigabit Ethernet Controller", "Marvell AQtion 10Gbit Network Adapter", "Broadcom NetXtreme Gigabit Ethernet"];

    [Theory, MemberData(nameof(Cards))]
    public void NetworkCard_OfAnyVendor_IsFound_Changed_AndRestored(string name)
    {
        var keyword = name.StartsWith("Intel") ? "EEELinkAdvertisement" : "*EEE";
        _sys.AddCard("{1}", name, "0001", (keyword, "1", "1"));
        Assert.Null(Get("B5").WhyNotApplicable(_sys));
        Assert.Equal(StateKind.NotSet, State("B5"));
        var before = _sys.Registry.Dump();
        Assert.Equal(TweakStatus.Success, Engine().Run([new(Get("B5"), true)]).Results.Single().Status);
        Assert.Equal((StateKind.Set, "0"), (State("B5"), _sys.Registry.Get(M, @"SYSTEM\Class\0001", keyword)!.Value));
        Assert.Equal(UndoStatus.Restored, Engine().Undo(["B5"], [Get("B5")]).Single().Status);
        Assert.Equal(before, _sys.Registry.Dump());
    }

    [Fact]
    public void NetworkCard_AlreadySwitchedOff_IsShownAsSet()
    {
        _sys.AddCard("{1}", "Realtek Gaming 2.5GbE Family Controller", "0001", ("*EEE", "0", "1"));
        Assert.Equal(StateKind.Set, State("B5"));
    }

    [Theory]
    [InlineData("1", StateKind.NotSet)]
    [InlineData("0", StateKind.SetByDefault)]
    [InlineData(null, StateKind.Unknown)]
    public void NetworkCard_WithoutStoredValue_UsesTheDriverDefault(string? standard, StateKind expected)
    {
        _sys.AddCard("{1}", "Realtek Gaming 2.5GbE Family Controller", "0001", ("*EEE", null, standard));
        Assert.Equal(expected, State("B5"));
    }

    [Fact]
    public void IntelCard_WithTheDriverFromWindows_NamesOnlyTheDefault()
    {
        // So steht es in net1ic64.inf: nur „default“, keine Auswahl und kein eigener Wert.
        _sys.Network.Adapters.Add(new("{1}", "Intel(R) Ethernet Connection (17) I219-V", @"SYSTEM\Class\0001"));
        _sys.Registry.Seed(M, @"SYSTEM\Class\0001\Ndi\Params\EEELinkAdvertisement", "default", "1", RegistryValueKind.String);
        Assert.Equal(StateKind.NotSet, State("B5"));
        Engine().Run([new(Get("B5"), true)]);
        Assert.Equal(StateKind.Set, State("B5"));
        Engine().Undo(["B5"], [Get("B5")]);
        Assert.Null(_sys.Registry.Get(M, @"SYSTEM\Class\0001", "EEELinkAdvertisement"));
    }

    [Fact]
    public void IntelI226_WithoutTheOption_PointsToTheVendorDriver()
    {
        _sys.AddCard("{1}", "Intel(R) Ethernet Controller I226-V", "0001");
        Assert.Contains("driver from Intel", Get("B5").WhyNotApplicable(_sys));
    }

    [Fact]
    public void NetworkCard_SaysWhetherTheVendorRecommendsItOrItIsOnlyPlausible()
    {
        _sys.AddCard("{1}", "Realtek Gaming 2.5GbE Family Controller", "0001", ("*EEE", "1", "1"));
        Assert.Equal((Rating.Recommended, false), (Get("B5").Rating, Get("B5").PossibleGain is null));
        _sys.AddCard("{2}", "Intel(R) Ethernet Controller (3) I225-V", "0002", ("EEELinkAdvertisement", "1", "1"));
        Assert.Equal((Rating.Recommended, true), (Get("B5").Rating, Get("B5").PossibleGain is null));
    }

    [Fact]
    public void NetworkCard_WithoutTheFeature_IsNamedInTheReason()
    {
        Assert.Contains("No network adapter", Get("B5").WhyNotApplicable(_sys));
        _sys.AddCard("{1}", "Realtek 8812BU Wireless LAN", "0001");
        Assert.Contains("Realtek 8812BU", Get("B5").WhyNotApplicable(_sys));
    }

    [Theory]
    [InlineData(null, true, StateKind.SetByDefault)]
    [InlineData(null, false, StateKind.NotSet)]
    [InlineData(2, true, StateKind.Set)]
    [InlineData(2, false, StateKind.AfterRestart)]
    [InlineData(1, true, StateKind.NotSet)]
    public void Hags_ShowsWhatReallyRuns(int? stored, bool running, StateKind expected)
    {
        _sys.Displays.Scheduling = new(true, running);
        if (stored is { } v) _sys.Registry.Seed(M, Hags, "HwSchMode", v);
        Assert.Equal(expected, State("A4"));
    }

    [Fact]
    public void Hags_UnsupportedOrUnreadable_IsSaidOpenly()
    {
        _sys.Displays.Scheduling = null;
        Assert.Equal(StateKind.Unknown, State("A4"));
        _sys.Displays.Scheduling = new(false, false);
        Assert.Contains("does not support HAGS", Get("A4").WhyNotApplicable(_sys));
    }

    [Theory]
    [InlineData(null, false, StateKind.SetByDefault)]
    [InlineData(null, true, StateKind.NotSet)]
    [InlineData(null, null, StateKind.Unknown)]
    [InlineData(0, false, StateKind.Set)]
    [InlineData(0, true, StateKind.AfterRestart)]
    [InlineData(1, false, StateKind.NotSet)]
    public void MemoryIntegrity_ShowsWhatReallyRuns(int? stored, bool? running, StateKind expected)
    {
        if (stored is { } v) _sys.Registry.Seed(M, Integrity, "Enabled", v);
        Assert.Equal(expected, State("A5", integrity: running));
    }

    [Theory]
    [InlineData(2, StateKind.Set)]
    [InlineData(null, StateKind.SetByDefault)]
    [InlineData(0x26, StateKind.Set)]
    [InlineData(0x18, StateKind.NotSet)]
    [InlineData(0x24, StateKind.NotSet)]
    public void PrioritySeparation_ComparesTheMeaning(int? stored, StateKind expected)
    {
        if (stored is { } v) _sys.Registry.Seed(M, @"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", v);
        Assert.Equal(expected, State("A19"));
    }

    [Fact]
    public void StricterDiagnosticSetting_IsNeverLoosened()
    {
        const string policy = @"SOFTWARE\Policies\Microsoft\Windows\DataCollection";
        _sys.Registry.Seed(M, policy, "AllowTelemetry", 0);
        Engine().Run([new(Get("A14"), true)]);
        Assert.Equal(0, _sys.Registry.Get(M, policy, "AllowTelemetry")!.Value);
    }

    [Fact]
    public void VisualEffects_LeaveOtherChoicesAlone()
    {
        foreach (var effect in Enum.GetValues<UiEffect>()) _sys.Ui.Values[effect] = false;
        Assert.Equal(StateKind.Set, State("A7"));
    }

    [Fact]
    public void MouseAcceleration_OffWithOldThresholds_CountsAsOff()
    {
        _sys.Ui.Mouse = new(6, 10, 0);
        Assert.Equal(StateKind.Set, State("B3"));
    }

    [Fact]
    public void WrongKindOfValue_IsNotShownAsSet()
    {
        _sys.Registry.Seed(U, @"Software\Microsoft\Windows\CurrentVersion\PushNotifications", "ToastEnabled", "0", RegistryValueKind.String);
        Assert.Equal(StateKind.NotSet, State("A9"));
    }

    [Fact]
    public void Recording_ForbiddenByPolicy_CoversTheUserSettings()
    {
        Assert.Equal((StateKind.SetByDefault, StateKind.NotSet), (State("B1"), State("W7")));
        _sys.Registry.Seed(M, @"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", 0);
        Assert.Equal((StateKind.Set, StateKind.Set), (State("B1"), State("W7")));
    }

    [Theory]
    [InlineData(null, 1, true)]
    [InlineData(null, 3, false)]
    [InlineData(0, 3, true)]
    [InlineData(3, 1, false)]
    public void DiagnosticData_CountsThePolicyFirst_ThenTheWindowsSetting(int? policy, int setting, bool expected)
    {
        if (policy is { } p) _sys.Registry.Seed(M, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", p);
        _sys.Registry.Seed(M, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection", "AllowTelemetry", setting);
        Assert.Equal(expected, Get("A14").Actions.Single(a => a.Key.EndsWith(":AllowTelemetry")).IsApplied(_sys));
    }

    /// <summary>Abgelesen auf frisch installiertem Windows 11 24H2: Die Werte fehlen, die Einstellungen zeigen trotzdem einen Zustand.</summary>
    [Theory]
    [InlineData("A2", StateKind.SetByDefault), InlineData("A3", StateKind.SetByDefault), InlineData("A16b", StateKind.SetByDefault)]
    [InlineData("A16c", StateKind.SetByDefault), InlineData("A16d", StateKind.SetByDefault), InlineData("B1", StateKind.SetByDefault)]
    [InlineData("A8", StateKind.NotSet), InlineData("A9", StateKind.NotSet), InlineData("A11", StateKind.NotSet), InlineData("A12", StateKind.NotSet), InlineData("A14", StateKind.NotSet)]
    [InlineData("A15a", StateKind.NotSet), InlineData("A17", StateKind.NotSet), InlineData("A18", StateKind.NotSet), InlineData("W7", StateKind.NotSet)]
    public void FreshWindows_ShowsTheRealDefault(string id, StateKind expected)
    {
        _sys.WindowsUpdate.SetMicrosoftUpdate(false);
        _sys.Registry.Seed(U, @"Software\Microsoft\Lighting", "AmbientLightingEnabled", 1);
        foreach (var effect in Enum.GetValues<UiEffect>()) _sys.Ui.Values[effect] = true;
        Assert.Equal(expected, State(id));
    }

    [Fact]
    public void OtherMicrosoftUpdates_NotRegistered_CountAsOff()
    {
        Assert.False(TweakState.Read(Get("A16a"), null, _sys).IsApplied);
        _sys.WindowsUpdate.SetMicrosoftUpdate(false);
        Assert.Equal(StateKind.Set, State("A16a"));
    }

    [Fact]
    public void WindowedOptimizations_DefaultIsOnlyKnownSince24H2()
    {
        var older = TweakCatalog.Build(_sys, Info() with { Build = 22631 }).Single(t => t.Id == "A3");
        Assert.Equal(StateKind.Unknown, TweakState.Read(older, null, _sys).Kind);
    }

    [Theory]
    [InlineData(null, 0, StateKind.Set)]
    [InlineData(null, 1, StateKind.NotSet)]
    [InlineData(null, 3, StateKind.NotSet)]
    [InlineData(3, 0, StateKind.NotSet)]
    [InlineData(0, 3, StateKind.Set)]
    public void UpdateSharing_CountsThePolicyFirst_ThenTheWindowsSetting(int? policy, int setting, StateKind expected)
    {
        if (policy is { } p) _sys.Registry.Seed(M, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", p);
        _sys.Registry.Seed(RegistryRoot.NetworkService, @"Software\Microsoft\Windows\CurrentVersion\DeliveryOptimization\Settings", "DownloadMode", setting);
        Assert.Equal(expected, State("A17"));
    }

    [Fact]
    public void UpdateSharing_WithoutAdminRights_IsNotGuessed()
    {
        _sys.Registry.Denied = RegistryRoot.NetworkService;
        Assert.Equal(StateKind.Unknown, State("A17"));
    }

    [Fact]
    public void Feedback_SwitchedOffInWindows_CountsAsSet()
    {
        // „Nie“ setzt die Zahl auf 0 und löscht den Zeitraum.
        _sys.Registry.Seed(U, @"Software\Microsoft\Siuf\Rules", "NumberOfSIUFInPeriod", 0);
        Assert.All(Get("A14").Actions.Where(a => a.Key.Contains("Siuf")), a => Assert.True(a.IsApplied(_sys)));
    }

    [Fact]
    public void Notifications_ForbiddenByPolicy_CountAsOff()
    {
        _sys.Registry.Seed(U, @"Software\Policies\Microsoft\Windows\CurrentVersion\PushNotifications", "NoToastApplicationNotification", 1);
        Assert.Equal(StateKind.Set, State("A9"));
    }

    [Fact]
    public void BackupFromVersion01_CanStillBeUndone()
    {
        var store = new BackupStore(Path.Combine(_dir, "s.json"));
        const string hotspots = @"SOFTWARE\Microsoft\wcmsvc\wifinetworkmanager\config";
        _sys.Ui.Values[UiEffect.DragFullWindows] = true;
        _sys.Registry.Seed(M, hotspots, "AutoConnectAllowedOEM", 0);
        BackupEntry Entry(string id, string key, Snapshot before, Snapshot after) => new(id, id, key, _sys.User.Sid, before, after, DateTimeOffset.Now);
        var drag = TweakCatalog.ForUndo(_sys, Info(), []).SelectMany(t => t.Actions).First(a => a.Key.Contains("DragFullWindows"));
        var on = drag.Read(_sys);
        _sys.Ui.Values[UiEffect.DragFullWindows] = false;
        var off = drag.Read(_sys);
        _sys.Ui.Values[UiEffect.DragFullWindows] = true;
        store.Record([Entry("A7", drag.Key, off, on), Entry("W11", $"reg:Machine:{hotspots}:AutoConnectAllowedOEM", new(false, null, null), new(true, "DWord", "0"))]);

        var results = Engine().Undo(["A7", "W11"], TweakCatalog.ForUndo(_sys, Info(), []));

        Assert.All(results, r => Assert.Equal(UndoStatus.Restored, r.Status));
        Assert.False(_sys.Ui.Values[UiEffect.DragFullWindows]);
        Assert.Null(_sys.Registry.Get(M, hotspots, "AutoConnectAllowedOEM"));
    }

    private static SystemInfo Info(bool? integrity = null) => new(false, "CPU", 8, 16, 26100, 1, "Windows 11", [], integrity);

    private sealed class Yes : IInteraction
    {
        public bool ContinueWithoutRestorePoint(string reason) => true;
        public bool KeepChange(Tweak tweak, string question) => true;
        public bool OverwriteUserChange(string title) => false;
    }
}
