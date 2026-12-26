using GamingTweaker.Core.Catalog;
using GamingTweaker.Core.Drivers;
using GamingTweaker.Core.Engine;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using GamingTweaker.Tests.Fakes;
using Microsoft.Win32;
using Xunit.Abstractions;

namespace GamingTweaker.Tests;

public sealed class DriverTweakTests(ITestOutputHelper output) : IDisposable
{
    internal static readonly GpuInfo Rtx = GpuInfo.From(new(@"PCI\VEN_10DE&DEV_2786", "NVIDIA GeForce RTX 4070", "NVIDIA", "nvlddmkm", 0, "32.0.15.6094", null, @"SYSTEM\Class\0000"));
    internal static readonly GpuInfo Radeon = GpuInfo.From(new(@"PCI\VEN_1002&DEV_7550", "AMD Radeon RX 9070 XT", "Advanced Micro Devices, Inc.", "amdkmdag", 0, null, "26.12.1", @"SYSTEM\Class\0001"));
    private static readonly uint[] NvidiaIds = [0x00A879CF, 0x007BA09E, 0x00CE2691, 0x107D639D, 0x1057EB71, 0x00E73211];

    private readonly string _dir = Directory.CreateTempSubdirectory("gt-test").FullName;
    private readonly FakeSystem _sys = Prepared();
    public void Dispose() => Directory.Delete(_dir, true);

    private static FakeSystem Prepared()
    {
        var sys = new FakeSystem();
        foreach (var id in NvidiaIds) sys.Nvidia.Available[id] = ["0", "1"];
        sys.Nvidia.Available[0x20D0F3E6] = ["autoselect", "id,2.0:278610DE"];
        sys.Registry.Seed(RegistryRoot.User, @"Software\AMD\CN", "x", 1);
        return sys;
    }

    private static SystemInfo Info(bool laptop = false) => new(laptop, "CPU", 8, 16, 26200, 9999, "Windows 11", [], false);
    private List<Tweak> Driver(GpuMode mode, bool laptop = false, params GpuInfo[] gpus) =>
        TweakCatalog.Build(_sys, Info(laptop), mode, gpus.Length == 0 ? [Rtx, Radeon] : gpus).Where(t => t.Scope != TweakScope.General).ToList();
    private TweakEngine Engine() => new(_sys, new BackupStore(Path.Combine(_dir, "s.json")), new No(), _ => { });
    private IReadOnlyList<TweakResult> Run(IEnumerable<Tweak> tweaks, string? option = null) => Engine().Run(tweaks.Select(t => new PlanItem(t, true, option)).ToList()).Results;

    [Fact] public void Structs_MatchTheHeader() => Assert.Equal((12320, 414112), (NvApi.SettingSize, NvApi.ValuesSize));

    [Fact]
    public void EachMode_ShowsOnlyItsBrand()
    {
        Assert.Equal(["N1", "N3", "N4", "N5", "N6", "N7", "N8"], Driver(GpuMode.Nvidia).Select(t => t.Id).Order());
        Assert.Equal(["B9", "R1", "R2", "R3", "R5"], Driver(GpuMode.Amd).Select(t => t.Id).Order());
        Assert.Empty(Driver(GpuMode.GeneralOnly));
    }

    [Fact]
    public void Nvidia_WritesTheApprovedValues()
    {
        Assert.All(Run(Driver(GpuMode.Nvidia)), r => Assert.Equal(TweakStatus.Success, r.Status));
        var expected = new Dictionary<uint, string>
        {
            [0x00A879CF] = (0x08416747).ToString(), [0x007BA09E] = "1", [0x00CE2691] = "20", [0x107D639D] = "0",
            [0x1057EB71] = "1", [0x00E73211] = "1", [0x20D0F3E6] = "id,2.0:278610DE",
        };
        Assert.Equal(expected.OrderBy(x => x.Key), _sys.Nvidia.UserValues.OrderBy(x => x.Key));
    }

    [Fact]
    public void Nvidia_Undo_ReturnsToDriverDefaultOrOldValue()
    {
        _sys.Nvidia.Defaults[0x1057EB71] = "5";
        _sys.Nvidia.UserValues[0x00CE2691] = "10";
        var tweaks = Driver(GpuMode.Nvidia);
        Run(tweaks);
        Engine().Undo(tweaks.Select(t => t.Id).ToList(), tweaks);
        Assert.Equal("10", Assert.Single(_sys.Nvidia.UserValues).Value);
        Assert.Equal(new DriverSetting("5", false), ((INvidiaSettings)_sys.Nvidia).Get(0x1057EB71));
    }

    [Fact]
    public void Ultra_OnlyWhenTheDriverOffersIt()
    {
        var n5 = Driver(GpuMode.Nvidia).Where(t => t.Id == "N5").ToList();
        Assert.Contains("NVIDIA Control Panel", Run(n5, "ultra").Single().Detail);
        Assert.Empty(_sys.Nvidia.UserValues);
        _sys.Nvidia.Available[0x10835000] = ["0", "1"];
        Run(n5, "ultra");
        Assert.Equal("1", _sys.Nvidia.UserValues[0x10835000]);
        Run(n5, "on");
        Assert.Equal("0", _sys.Nvidia.UserValues[0x10835000]);
        Engine().Undo(["N5"], n5);
        Assert.Empty(_sys.Nvidia.UserValues);
    }

    [Theory]
    [InlineData(GpuMode.Nvidia, 0x10DE)]
    [InlineData(GpuMode.Amd, 0x1002)]
    public void WithoutDriver_TweaksAreLockedWithReason(GpuMode mode, int vendor)
    {
        var bare = GpuInfo.From(new($@"PCI\VEN_{vendor:X4}&DEV_7550", "Microsoft Basic Display Adapter", "Microsoft", "BasicDisplay", 0, null, null, @"SYSTEM\Class\0001"));
        Assert.All(Run(Driver(mode, false, bare)), r => Assert.Equal((TweakStatus.NotApplicable, "Graphics driver not installed"), (r.Status, r.Detail)));
    }

    [Fact] public void MaxPower_IsDiscouragedOnLaptops() => Assert.Equal(Rating.NotRecommended, Driver(GpuMode.Nvidia, laptop: true).Single(t => t.Id == "N6").Rating);

    [Fact]
    public void Amd_WritesTheApprovedValues_AndUndoes()
    {
        var before = _sys.Registry.Dump();
        var tweaks = Driver(GpuMode.Amd);
        Assert.All(Run(tweaks), r => Assert.Equal(TweakStatus.Success, r.Status));
        Assert.Equal((RegistryValueKind.Binary, "3200"), Value(@"SYSTEM\Class\0001\UMD", "TFQ"));
        Assert.Equal((2, 1), _sys.Amd.Tessellation);
        Assert.Equal((true, 0), _sys.Amd.AntiLag);
        Engine().Undo(tweaks.Select(t => t.Id).ToList(), tweaks);
        Assert.Equal(before, _sys.Registry.Dump());
        Assert.Equal((0, 64), _sys.Amd.Tessellation);
        Assert.Equal((false, 0), _sys.Amd.AntiLag);

        (RegistryValueKind, string) Value(string path, string name) => _sys.Registry.Get(RegistryRoot.Machine, path, name) is { } d ? (d.Kind, Convert.ToHexString((byte[])d.Value)) : default;
    }

    [Fact]
    public void NothingDriverRelated_IsPreselectedBeforeTheHardwareTest() =>
        Assert.All(Driver(GpuMode.Nvidia).Concat(Driver(GpuMode.Amd)), t => Assert.False(t.IsPreselected));

    /// <summary>Liest auf Rechnern mit Nvidia-Treiber die echten Werte. Schreiben ist gesperrt.</summary>
    [Fact]
    public void RealNvidia_ReadOnly()
    {
        var api = new NvApi(readOnly: true);
        output.WriteLine(api.Unavailable ?? "NVAPI antwortet");
        if (api.Unavailable is not null) return;
        foreach (var id in NvidiaIds.Append(0x20D0F3E6u).Append(0x10835000u))
            output.WriteLine($"0x{id:X8}: {api.Get(id)} | verfügbar: {string.Join(" ; ", api.AvailableValues(id).Take(12))}");
    }

    private sealed class No : IInteraction
    {
        public bool ContinueWithoutRestorePoint(string reason) => false;
        public bool KeepChange(Tweak tweak, string question) => false;
        public bool OverwriteUserChange(string title) => false;
    }
}
