using GamingTweaker.Core.Model;

namespace GamingTweaker.Core.Hardware;

/// <param name="Mode">null, wenn der Mensch wählen muss.</param>
public sealed record ModeSuggestion(GpuMode? Mode, string Reason);

public static class ModeSelector
{
    public static ModeSuggestion Suggest(IReadOnlyList<GpuInfo> gpus)
    {
        // Grafik im Ryzen-Prozessor zählt nicht als AMD-Grafikkarte.
        var cards = gpus.Where(g => g.Vendor == GpuVendor.Nvidia || (g.Vendor == GpuVendor.Amd && g.Kind != GpuKind.Integrated)).ToList();
        // Eine in Windows abgeschaltete Karte kann niemand zum Spielen nutzen. Sie zählt nur, wenn es keine andere gibt.
        if (cards.Any(g => g.State != DriverState.Disabled)) cards.RemoveAll(g => g.State == DriverState.Disabled);
        var nvidia = cards.FirstOrDefault(g => g.Vendor == GpuVendor.Nvidia);
        var amd = cards.FirstOrDefault(g => g.Vendor == GpuVendor.Amd);

        return (nvidia, amd) switch
        {
            (not null, null) => new(GpuMode.Nvidia, Tr($"{nvidia.Name} detected.", $"{nvidia.Name} erkannt.")),
            (null, not null) => new(GpuMode.Amd, Tr($"{amd.Name} detected.", $"{amd.Name} erkannt.")),
            (not null, not null) => new(null, Tr($"Found {nvidia.Name} and {amd.Name}. Please choose the card you use for gaming.",
                $"{nvidia.Name} und {amd.Name} gefunden. Bitte wähle, welche Karte du zum Spielen nutzt.")),
            _ => new(GpuMode.GeneralOnly, Tr("No Nvidia or AMD graphics card found. Only the general tweaks are available.", "Keine Nvidia- oder AMD-Grafikkarte gefunden. Es gibt nur die allgemeinen Tweaks.")),
        };
    }

    /// <summary>Warnung, wenn der gewählte Modus nicht zur Hardware passt, sonst null.</summary>
    public static string? Mismatch(GpuMode mode, IReadOnlyList<GpuInfo> gpus) => mode switch
    {
        GpuMode.Nvidia when gpus.All(g => g.Vendor != GpuVendor.Nvidia) => Tr("No Nvidia graphics card was found in this PC. The Nvidia tweaks stay locked.", "In diesem PC wurde keine Nvidia-Grafikkarte gefunden. Die Nvidia-Tweaks bleiben gesperrt."),
        GpuMode.Amd when gpus.All(g => g.Vendor != GpuVendor.Amd) => Tr("No AMD graphics card was found in this PC. The AMD tweaks stay locked.", "In diesem PC wurde keine AMD-Grafikkarte gefunden. Die AMD-Tweaks bleiben gesperrt."),
        GpuMode.Amd when gpus.All(g => g.Vendor != GpuVendor.Amd || g.Kind == GpuKind.Integrated) => Tr("This PC only has AMD graphics built into the processor, not an AMD graphics card.", "Hier steckt nur AMD-Grafik im Prozessor, keine AMD-Grafikkarte.")
            + (IsSideGraphics(mode, gpus) ? Tr(" The three buttons leave out the AMD tweaks.", " Die drei Knöpfe lassen die AMD-Tweaks aus.") : ""),
        _ => null,
    };

    /// <summary>
    /// Der gewählte Modus zielt auf die Grafik im Prozessor, obwohl eine eigene Karte zum Spielen da ist. Die drei Knöpfe lassen
    /// deren Treiber-Tweaks dann aus. Von Hand geht es weiter.
    /// </summary>
    public static bool IsSideGraphics(GpuMode mode, IReadOnlyList<GpuInfo> gpus) =>
        Target(mode, gpus) is { Kind: GpuKind.Integrated } && gpus.Any(g => g.Kind != GpuKind.Integrated && g.State != DriverState.Disabled);

    /// <summary>Die Karte, auf die sich der Modus bezieht. Eigene Karten gehen vor Prozessorgrafik.</summary>
    public static GpuInfo? Target(GpuMode mode, IReadOnlyList<GpuInfo> gpus)
    {
        var vendor = mode switch { GpuMode.Nvidia => GpuVendor.Nvidia, GpuMode.Amd => GpuVendor.Amd, _ => GpuVendor.Other };
        return mode == GpuMode.GeneralOnly ? null
            : gpus.Where(g => g.Vendor == vendor).OrderBy(g => g.Kind == GpuKind.Integrated).ThenBy(g => !g.DriverUsable).FirstOrDefault();
    }
}
