using GamingTweaker.Core.Hardware;
using Xunit.Abstractions;

namespace GamingTweaker.Tests;

public class ProbeDump(ITestOutputHelper output)
{
    /// <summary>Zeigt im Testprotokoll, was auf diesem Rechner erkannt wird. Liest nur.</summary>
    [Fact]
    public void Print()
    {
        var info = HardwareProbe.ReadSystem();
        output.WriteLine($"{info.BuildText} | {info.CpuName} | Laptop {info.IsLaptop} | RAM {string.Join(",", info.Memory)} | HVCI {info.MemoryIntegrityRunning}");
        foreach (var g in HardwareProbe.Gpus())
            output.WriteLine($"{g.Name} | {g.Vendor} | {g.Kind} | {g.StateText} | ReBAR {HardwareProbe.ResizableBar(g)}");
        output.WriteLine(ModeSelector.Suggest(HardwareProbe.Gpus()).ToString());
    }
}
