using GamingTweaker.Core;
using GamingTweaker.Core.Catalog;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using GamingTweaker.Services;
using GamingTweaker.Tests.Fakes;
using GamingTweaker.ViewModels;
using Microsoft.Win32;

namespace GamingTweaker.Tests;

/// <summary>Die drei Knöpfe „Empfohlen“, „Empfohlen + Optional“ und „Alle“, jeweils mit Nvidia- und AMD-Karte.</summary>
public sealed class PresetTests : IDisposable
{
    private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private readonly string _dir = Directory.CreateTempSubdirectory("gt-preset").FullName;
    private readonly FakeSystem _sys = new();

    public void Dispose()
    {
        Translation.Current = Language.English;
        Directory.Delete(_dir, true);
    }

    /// <summary>Ein PC, auf dem möglichst viel geht: Dienste, Timer-Reste, Netzwerkkarte, PowerShell 7 und Autostart sind da.</summary>
    public PresetTests()
    {
        foreach (var id in new uint[] { 0x00A879CF, 0x007BA09E, 0x00CE2691, 0x107D639D, 0x1057EB71, 0x00E73211, 0x10835000 }) _sys.Nvidia.Available[id] = ["0", "1"];
        _sys.Nvidia.Available[0x20D0F3E6] = ["autoselect", "id,2.0:278610DE"];
        _sys.Registry.Seed(RegistryRoot.User, @"Software\AMD\CN", "x", 1);
        _sys.Registry.Seed(RegistryRoot.User, Run, "Discord", @"C:\Discord\Update.exe", RegistryValueKind.String);
        _sys.Registry.Seed(RegistryRoot.Machine, Run, "Riot Vanguard", @"C:\Program Files\Riot Vanguard\vgtray.exe", RegistryValueKind.String);
        _sys.Services.All["LMS"] = new("LMS", ServiceStart.Automatic, true, "Intel Corporation");
        _sys.Services.All["AdobeARMservice"] = new("AdobeARMservice", ServiceStart.Automatic, true, "Adobe");
        _sys.Boot.Values["useplatformclock"] = "yes";
        _sys.AddCard("{1}", "Realtek Gaming 2.5GbE", "0009", ("*EEE", "1", "1"));
        _sys.Files.All[Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"PowerShell\7\pwsh.exe")] = "";
        _sys.Files.All[Core.Actions.TerminalDefaultProfileAction.SettingsPath(_sys)] = "{}";
    }

    private static SystemInfo Info(bool laptop = false, string cpu = "AMD Ryzen 7 7700X") => new(laptop, cpu, 8, 16, 26200, 9999, "Windows 11 Pro", [], false);
    private static GpuInfo Card(GpuMode mode) => mode == GpuMode.Nvidia ? DriverTweakTests.Rtx : DriverTweakTests.Radeon;
    private FakeAppServices Services(SystemInfo info, params GpuInfo[] gpus) => new(new PcState(_sys, info, gpus, null), _dir);

    private static async Task<MainViewModel> Open(FakeAppServices services)
    {
        var vm = new MainViewModel(services, services.Pc);
        await vm.Ready;
        return vm;
    }

    private static async Task Press(MainViewModel vm, Preset preset)
    {
        vm.Presets.Single(p => p.Preset == preset).Select.Execute(null);
        await UiThread.Until(() => !vm.IsBusy);
    }

    private static List<string> Chosen(MainViewModel vm) => vm.Rows.Where(r => r.IsChecked).Select(r => r.Tweak.Id).Order(StringComparer.Ordinal).ToList();

    private static readonly string[] General = ["A2", "A3", "A4", "A6", "A7", "A8", "A9", "A11", "A14", "A16b", "A16c", "A17", "A18", "A19", "A20", "A21", "B1", "B2", "B3", "B5", "B6", "W7", "W15", "W27"];
    private static readonly string[] GeneralOptional = ["A10", "A12", "A15a", "A16d", "W19", "A13:User:Run:Discord"];
    private static readonly string[] GeneralRest = ["A5", "A16a", "W20", "A13:Machine:Run:Riot Vanguard"];

    /// <summary>Die vollständige Auswahl steht hier von Hand, damit eine geänderte Einstufung auffällt.</summary>
    public static TheoryData<GpuMode, Preset, string[]> Expected() => new()
    {
        { GpuMode.Nvidia, Preset.Recommended, [.. General, "N1", "N3", "N6", "N7", "N8"] },
        { GpuMode.Nvidia, Preset.RecommendedAndOptional, [.. General, .. GeneralOptional, "N1", "N3", "N4", "N6", "N7", "N8"] },
        { GpuMode.Nvidia, Preset.All, [.. General, .. GeneralOptional, .. GeneralRest, "N1", "N3", "N4", "N5", "N6", "N7", "N8"] },
        { GpuMode.Amd, Preset.Recommended, [.. General, "R1", "R3", "R5"] },
        { GpuMode.Amd, Preset.RecommendedAndOptional, [.. General, .. GeneralOptional, "R1", "R2", "R3", "R5"] },
        { GpuMode.Amd, Preset.All, [.. General, .. GeneralOptional, .. GeneralRest, "B9", "R1", "R2", "R3", "R5"] },
    };

    [Theory, MemberData(nameof(Expected))]
    public Task Preset_SelectsExactlyItsTweaks_AndWritesNothing(GpuMode brand, Preset preset, string[] expected) => UiThread.Run(async () =>
    {
        var vm = await Open(Services(Info(), Card(brand)));
        Assert.Equal(brand, vm.Mode);
        await Press(vm, preset);
        Assert.Equal(expected.Order(StringComparer.Ordinal), Chosen(vm));
        Assert.Equal(expected.Length, vm.Presets.Single(p => p.Preset == preset).Count);
        Assert.Equal([preset], vm.Presets.Where(p => p.IsActive).Select(p => p.Preset));
        Assert.Equal((0, false), (_sys.Registry.Writes, vm.HasOverlay));
    });

    [Theory]
    [InlineData(GpuMode.Nvidia)]
    [InlineData(GpuMode.Amd)]
    public Task OnlyAll_SelectsAntiCheatTweaks_AndWarns(GpuMode brand) => UiThread.Run(async () =>
    {
        var vm = await Open(Services(Info(), Card(brand)));
        foreach (var preset in new[] { Preset.Recommended, Preset.RecommendedAndOptional })
        {
            await Press(vm, preset);
            Assert.DoesNotContain(vm.Rows, r => r.IsChecked && (r.IsAntiCheat || r.IsSecurity));
            Assert.Null(vm.AntiCheatNotice);
        }
        await Press(vm, Preset.All);
        var risky = vm.Rows.Where(r => r.IsAntiCheat).ToList();
        Assert.All(risky, r => Assert.True(r.IsChecked));
        Assert.All(risky, r => Assert.Contains(r.Title, vm.AntiCheatNotice));

        vm.Start.Execute(null);
        await UiThread.Until(() => vm.Overlay is QuestionOverlay);
        var question = (QuestionOverlay)vm.Overlay!;
        Assert.StartsWith("Anti-cheat: ", question.Warnings[0]);
        Assert.Contains(question.Warnings, w => w.StartsWith("No longer start with Windows: ") && w.Contains("Discord"));
        Assert.Contains("untested", question.Text);
        question.NoCommand.Execute(null);
        await UiThread.Until(() => !vm.HasOverlay);

        foreach (var row in risky) row.IsChecked = false;
        Assert.False(vm.HasAntiCheatNotice);
    });

    [Fact]
    public Task EachClick_ReplacesTheWholeSelection_OnEveryPageAndWithASearch() => UiThread.Run(async () =>
    {
        var vm = await Open(Services(Info(), DriverTweakTests.Rtx));
        await Press(vm, Preset.Recommended);
        var recommended = Chosen(vm);
        await Press(vm, Preset.All);
        vm.SelectedNav = vm.Nav.Single(n => n.Category == TweakCategory.Privacy);
        vm.Search = "gibtesnicht";
        await Press(vm, Preset.Recommended);
        Assert.Equal(recommended, Chosen(vm));

        vm.Rows.Single(r => r.Tweak.Id == "A2").IsChecked = false;
        vm.Rows.Single(r => r.Tweak.Id == "W20").IsChecked = true;
        Assert.DoesNotContain(vm.Presets, p => p.IsActive);
        Assert.Equal(recommended.Except(["A2"]).Append("W20").Order(StringComparer.Ordinal), Chosen(vm));
        await Press(vm, Preset.Recommended);
        Assert.Equal(recommended, Chosen(vm));
    });

    [Theory]
    [InlineData(Preset.Recommended)]
    [InlineData(Preset.RecommendedAndOptional)]
    [InlineData(Preset.All)]
    public Task WorseVariant_GoesBackToTheRecommendedOne(Preset preset) => UiThread.Run(async () =>
    {
        // Diese Karte lässt „Ultra“ nicht zu. „Alle“ muss den Tweak trotzdem auswählen.
        _sys.Nvidia.Available.Remove(0x10835000);
        var vm = await Open(Services(Info(), DriverTweakTests.Rtx));
        var row = vm.Rows.Single(r => r.Tweak.Id == "N5");
        row.Option = row.Options.Single(o => o.Id == "ultra");
        await UiThread.Until(() => !row.IsAvailable);
        await Press(vm, preset);
        Assert.Equal(("on", preset == Preset.All), (row.Option!.Id, row.IsChecked));
        Assert.True(vm.Presets.Single(p => p.Preset == preset).IsActive);
    });

    [Fact]
    public Task SwitchingBrand_KeepsThePreset_ButNotAChangedSelection() => UiThread.Run(async () =>
    {
        // Mit zwei Karten fragt das Programm nach. Bis dahin gibt es keine Treiber-Tweaks.
        var vm = await Open(Services(Info(), DriverTweakTests.Rtx, DriverTweakTests.Radeon));
        Assert.Null(vm.Mode);
        await Press(vm, Preset.All);
        Assert.DoesNotContain(vm.Rows, r => r.Tweak.Scope != TweakScope.General);

        vm.Mode = GpuMode.Nvidia;
        await vm.Ready;
        Assert.All(vm.Rows.Where(r => r.IsAvailable), r => Assert.True(r.IsChecked, r.Title));
        Assert.Contains("N3", Chosen(vm));
        vm.Mode = GpuMode.Amd;
        await vm.Ready;
        Assert.Contains("R5", Chosen(vm));
        Assert.DoesNotContain(vm.Rows, r => r.Tweak.Scope == TweakScope.Nvidia);
        Assert.Contains(vm.Presets, p => p is { Preset: Preset.All, IsActive: true });

        vm.Rows.Single(r => r.Tweak.Id == "A5").IsChecked = false;
        vm.Mode = GpuMode.Nvidia;
        await vm.Ready;
        Assert.DoesNotContain("A5", Chosen(vm));
        Assert.DoesNotContain("N3", Chosen(vm));
    });

    [Fact]
    public Task WrongOrDriverlessCard_NeverSelectsDriverTweaks() => UiThread.Run(async () =>
    {
        var bare = GpuInfo.From(new(@"PCI\VEN_1002&DEV_7550", "Microsoft Basic Display Adapter", "Microsoft", "BasicDisplay", 0, null, null, null));
        foreach (var (mode, card) in new[] { (GpuMode.Amd, DriverTweakTests.Rtx), (GpuMode.Nvidia, DriverTweakTests.Radeon), (GpuMode.Amd, bare) })
        {
            var vm = await Open(Services(Info(), card));
            vm.Mode = mode;
            await vm.Ready;
            await Press(vm, Preset.All);
            Assert.DoesNotContain(vm.Rows, r => r.IsChecked && r.Tweak.Scope != TweakScope.General);
            Assert.Contains("A2", Chosen(vm));
        }
    });

    /// <summary>Nvidia-Karte und Ryzen mit Grafik: Wer trotzdem auf AMD stellt, bekommt keine Tweaks für die ungenutzte Prozessorgrafik.</summary>
    [Fact]
    public Task ProcessorGraphicsBesideACard_IsLeftOut() => UiThread.Run(async () =>
    {
        var ryzen = GpuInfo.From(new(@"PCI\VEN_1002&DEV_164E", "AMD Radeon(TM) Graphics", "Advanced Micro Devices, Inc.", "amdkmdag", 0, null, null, @"SYSTEM\Class\0001"));
        var vm = await Open(Services(Info(), DriverTweakTests.Rtx, ryzen));
        Assert.Equal(GpuMode.Nvidia, vm.Mode);
        await Press(vm, Preset.All);
        Assert.Contains("N3", Chosen(vm));
        vm.Mode = GpuMode.Amd;
        await vm.Ready;
        await Press(vm, Preset.All);
        Assert.DoesNotContain(vm.Rows, r => r.IsChecked && r.Tweak.Scope != TweakScope.General);
        Assert.True(vm.Presets[2].IsActive);
        Assert.Contains("leave out the AMD tweaks", vm.Notice);
        var byHand = vm.Rows.Single(r => r.Tweak.Id == "R5");
        byHand.IsChecked = true;
        Assert.True(byHand.IsChecked);

        // Ohne eigene Karte ist die Prozessorgrafik die, auf der gespielt wird.
        var handheld = await Open(Services(Info(), ryzen));
        Assert.Equal(GpuMode.GeneralOnly, handheld.Mode);
        handheld.Mode = GpuMode.Amd;
        await handheld.Ready;
        await Press(handheld, Preset.Recommended);
        Assert.Contains("R5", Chosen(handheld));
    });

    [Fact]
    public Task LanguageSwitch_KeepsThePreset() => UiThread.Run(async () =>
    {
        var vm = await Open(Services(Info(), DriverTweakTests.Rtx));
        await Press(vm, Preset.RecommendedAndOptional);
        var before = Chosen(vm);
        vm.Language = Language.German;
        await vm.Ready;
        Assert.Equal(before, Chosen(vm));
        Assert.Equal(["Empfohlen", "Empfohlen + Optional", "Alle"], vm.Presets.Select(p => p.Title));
        Assert.True(vm.Presets[1].IsActive);
    });

    /// <summary>Laptops und Ryzen X3D mit zwei Chiplets haben eigene Einstufungen. Die Knöpfe müssen ihnen folgen.</summary>
    [Fact]
    public Task Recommended_RespectsLaptopAndX3D() => UiThread.Run(async () =>
    {
        var laptop = await Open(Services(Info(laptop: true), DriverTweakTests.Rtx));
        foreach (var preset in new[] { Preset.Recommended, Preset.RecommendedAndOptional })
        {
            await Press(laptop, preset);
            Assert.DoesNotContain(laptop.Rows, r => r.IsChecked && r.Tweak.Id is "A6" or "N6");
        }
        Assert.Contains("W35", Chosen(laptop));

        var x3d = await Open(Services(Info(cpu: "AMD Ryzen 9 9950X3D 16-Core Processor"), DriverTweakTests.Radeon));
        await Press(x3d, Preset.RecommendedAndOptional);
        Assert.DoesNotContain(x3d.Rows, r => r.IsChecked && r.Tweak.Id is "A6" or "W7");
    });

    [Fact]
    public Task SeveralNvidiaCards_LeaveTheOpenGlChoiceToTheUser() => UiThread.Run(async () =>
    {
        _sys.Nvidia.Available[0x20D0F3E6] = ["autoselect", "id,2.0:278610DE", "id,2.0:220610DE"];
        var vm = await Open(Services(Info(), DriverTweakTests.Rtx));
        await Press(vm, Preset.Recommended);
        Assert.DoesNotContain("N1", Chosen(vm));
    });

    /// <summary>
    /// Jeder Tweak wurde auf Anti-Cheat geprüft. Kommt einer dazu, muss er hier bewusst eingetragen werden, sonst schlägt der Test fehl.
    /// </summary>
    [Fact]
    public void EveryTweak_HasBeenCheckedForAntiCheat()
    {
        string[] affected = ["A5", "B9", "N5"];
        string[] harmless = ["A2", "A3", "A4", "A6", "A7", "A8", "A9", "A9b", "A10", "A11", "A12", "A14", "A15a", "A15b", "A16a", "A16b", "A16c", "A16d", "A17", "A18", "A19", "A20", "A21",
            "B1", "B2", "B3", "B5", "B6", "N1", "N3", "N4", "N6", "N7", "N8", "R1", "R2", "R3", "R5", "W7", "W15", "W19", "W20", "W27", "W35"];
        GpuInfo[] cards = [DriverTweakTests.Rtx, DriverTweakTests.Radeon];
        var all = new[] { GpuMode.Nvidia, GpuMode.Amd }.SelectMany(m => TweakCatalog.Build(_sys, Info(), m, cards)).Where(t => t.Category != TweakCategory.Startup).DistinctBy(t => t.Id).ToList();
        Assert.Equal(affected.Order(StringComparer.Ordinal), all.Where(t => t.Flags.HasFlag(TweakFlags.AntiCheat)).Select(t => t.Id).Order(StringComparer.Ordinal));
        Assert.Equal(affected.Concat(harmless).Order(StringComparer.Ordinal), all.Select(t => t.Id).Order(StringComparer.Ordinal));
        // Was die Sicherheit senkt, darf nur „Alle“ auswählen.
        Assert.All(all.Where(t => t.Flags.HasFlag(TweakFlags.Security)), t => Assert.Equal(Rating.NotRecommended, t.Rating));
    }

    [Theory]
    [InlineData(@"C:\Program Files\Riot Vanguard\vgtray.exe", true)]
    [InlineData(@"C:\Program Files (x86)\EasyAntiCheat_EOS\EasyAntiCheat_EOS.exe", true)]
    [InlineData("Easy Anti-Cheat", true)]
    [InlineData(@"C:\Program Files\FACEIT AC\faceitclient.exe", true)]
    [InlineData(@"C:\Program Files\Common Files\BattlEye\BEService.exe", true)]
    [InlineData(@"C:\Program Files\AntiCheatExpert\ACE-Service64.exe", true)]
    [InlineData(@"C:\Windows\SysWOW64\PnkBstrA.exe", true)]
    [InlineData(@"C:\Research\tool.exe", false)]
    [InlineData(@"C:\Tools\SpaceService.exe", false)]
    [InlineData(@"C:\Steam\steam.exe -silent", false)]
    [InlineData(@"C:\Windows\system32\SecurityHealthSystray.exe", false)]
    public void Startup_RecognisesAntiCheatPrograms(string text, bool expected) => Assert.Equal(expected, StartupTweaks.IsAntiCheat(text));

    /// <summary>Wer nur wegen einer Vermutung empfohlen wird, muss das in der App auch sagen.</summary>
    [Fact]
    public void PlausibleGain_IsExplained()
    {
        GpuInfo[] cards = [DriverTweakTests.Rtx, DriverTweakTests.Radeon];
        var gains = new[] { GpuMode.Nvidia, GpuMode.Amd }.SelectMany(m => TweakCatalog.Build(_sys, Info(), m, cards)).DistinctBy(t => t.Id).Where(t => t.PossibleGain is not null).ToList();
        Assert.Equal(["A11", "A18", "A19", "A20", "A21", "A6", "A7", "A8", "B5", "N1", "N6", "N8", "R1", "R3", "R5", "W15", "W27", "W7"], gains.Select(t => t.Id).Order(StringComparer.Ordinal));
        Assert.All(gains, t => Assert.Equal(Rating.Recommended, t.Rating));
        Assert.All(gains, t => Assert.Contains("not proven", new TweakRow(t).Reason));
        // Wo die Einstufung vom PC abhängt, darf der Grund nicht stehen bleiben.
        foreach (var info in new[] { Info(laptop: true), Info(cpu: "AMD Ryzen 9 9950X3D") })
            Assert.All(TweakCatalog.Build(_sys, info, GpuMode.Nvidia, cards).Where(t => t.PossibleGain is not null), t => Assert.Equal(Rating.Recommended, t.Rating));
    }
}
