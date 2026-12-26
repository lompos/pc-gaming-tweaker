using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;

namespace GamingTweaker.Tests;

public class HardwareTests
{
    private static GpuInfo Gpu(int vendor, int device, string name, string? provider = "NVIDIA", string? service = "svc", int code = 0, string? version = null) =>
        GpuInfo.From(new GpuDevice($@"PCI\VEN_{vendor:X4}&DEV_{device:X4}&SUBSYS_0\4&1", name, provider, service, code, version, null, null));

    private static readonly GpuInfo Rtx = Gpu(0x10DE, 0x2786, "NVIDIA GeForce RTX 4070");
    private static readonly GpuInfo RyzenGraphics = Gpu(0x1002, 0x164E, "AMD Radeon(TM) Graphics", "Advanced Micro Devices, Inc.", "amdkmdag");
    private static readonly GpuInfo Radeon = Gpu(0x1002, 0x7550, "AMD Radeon RX 9070 XT", "Advanced Micro Devices, Inc.", "amdkmdag");
    private static readonly GpuInfo UnknownAmd = Gpu(0x1002, 0x2222, "Microsoft Basic Display Adapter", "Microsoft", "BasicDisplay");
    private static readonly GpuInfo Intel = Gpu(0x8086, 0x4680, "Intel(R) UHD Graphics 770", "Intel Corporation", "igfxn");

    [Fact] public void RyzenGraphics_PlusNvidia_IsNvidia() => Assert.Equal(GpuMode.Nvidia, ModeSelector.Suggest([RyzenGraphics, Rtx]).Mode);
    [Fact] public void OnlyRadeonCard_IsAmd() => Assert.Equal(GpuMode.Amd, ModeSelector.Suggest([RyzenGraphics, Radeon]).Mode);
    [Fact] public void OnlyProcessorGraphics_IsGeneralOnly() => Assert.Equal(GpuMode.GeneralOnly, ModeSelector.Suggest([RyzenGraphics]).Mode);
    [Fact] public void OnlyIntel_IsGeneralOnly() => Assert.Equal(GpuMode.GeneralOnly, ModeSelector.Suggest([Intel]).Mode);
    [Fact] public void Nothing_IsGeneralOnly() => Assert.Equal(GpuMode.GeneralOnly, ModeSelector.Suggest([]).Mode);
    [Fact] public void NvidiaAndRadeonCard_AsksUser() => Assert.Null(ModeSelector.Suggest([Rtx, Radeon]).Mode);
    [Fact] public void NvidiaAndUnknownAmd_AsksUser() => Assert.Null(ModeSelector.Suggest([Rtx, UnknownAmd]).Mode);

    [Fact]
    public void DisabledCard_DoesNotCount_UnlessItIsTheOnlyOne()
    {
        var off = Gpu(0x10DE, 0x2786, "NVIDIA GeForce RTX 4070", code: 22);
        Assert.Equal(GpuMode.Amd, ModeSelector.Suggest([off, Radeon]).Mode);
        Assert.Equal(GpuMode.Nvidia, ModeSelector.Suggest([off, RyzenGraphics]).Mode);
    }

    [Fact]
    public void FreshWindows_RadeonWithoutDriver_IsStillAmd()
    {
        var card = Gpu(0x1002, 0x7550, "Microsoft Basic Display Adapter", "Microsoft", "BasicDisplay");
        Assert.Equal(GpuMode.Amd, ModeSelector.Suggest([RyzenGraphics, card]).Mode);
        Assert.Equal(DriverState.Missing, card.State);
        Assert.Equal("Graphics driver not installed", card.StateText);
        Assert.Contains("7550", card.Name);
    }

    [Theory]
    [InlineData("NVIDIA", "nvlddmkm", 0, DriverState.Installed)]
    [InlineData("Microsoft", "BasicDisplay", 0, DriverState.Missing)]
    [InlineData(null, null, 28, DriverState.Missing)]
    [InlineData("NVIDIA", "nvlddmkm", 22, DriverState.Disabled)]
    [InlineData("NVIDIA", "nvlddmkm", 43, DriverState.Error)]
    public void DriverState_ComesFromTheDeviceOnly(string? provider, string? service, int code, DriverState expected) =>
        Assert.Equal(expected, GpuInfo.Classify(provider, service, code));

    [Fact]
    public void NvidiaVersion_IsShownLikeOnTheWebsite() =>
        Assert.Equal("560.94", Gpu(0x10DE, 0x2786, "RTX", version: "32.0.15.6094").Version);

    [Fact]
    public void Mismatch_WarnsOnlyWhenWrong()
    {
        Assert.Null(ModeSelector.Mismatch(GpuMode.Nvidia, [Rtx]));
        Assert.NotNull(ModeSelector.Mismatch(GpuMode.Amd, [Rtx]));
        Assert.NotNull(ModeSelector.Mismatch(GpuMode.Amd, [Rtx, RyzenGraphics]));
        Assert.Null(ModeSelector.Mismatch(GpuMode.GeneralOnly, []));
    }

    [Theory]
    [InlineData("AMD Ryzen 9 9950X3D 16-Core Processor", true)]
    [InlineData("AMD Ryzen 7 9800X3D 8-Core Processor", false)]
    public void DualCcdX3D_IsRecognised(string cpu, bool expected) =>
        Assert.Equal(expected, new SystemInfo(false, cpu, 8, 16, 26200, 1, "Windows 11", [], null).IsDualCcdX3D);

    [Fact]
    public void Probe_ReadsThisMachine()
    {
        var info = HardwareProbe.ReadSystem();
        Assert.True(info.Build > 17000);
        Assert.True(info.Cores > 0);
        foreach (var gpu in HardwareProbe.Gpus()) Assert.False(string.IsNullOrWhiteSpace(gpu.StateText));
    }
}
