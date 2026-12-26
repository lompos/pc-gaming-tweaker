using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Catalog;

public static class TweakCatalog
{
    /// <summary>
    /// Alle Tweaks dieses PCs. Die Reihenfolge ist auch die der Ausführung: Der Energieplan kommt vor den Energiezeiten,
    /// und was die Netzwerkverbindung kurz trennt, vor dem, was sie nicht braucht.
    /// </summary>
    public static IReadOnlyList<Tweak> Build(ISystem system, SystemInfo info, GpuMode mode = GpuMode.GeneralOnly, IReadOnlyList<GpuInfo>? gpus = null) =>
        [.. WindowsTweaks.All(), .. PerformanceTweaks.All(system, info), .. TitusTweaks.All(info), .. DriverTweaks.All(system, info, mode, gpus ?? []), .. StartupTweaks.All(system)];

    /// <summary>Zum Zurücknehmen zählt alles, was je gesetzt worden sein kann, auch für die andere Marke und aus älteren Versionen.</summary>
    public static IReadOnlyList<Tweak> ForUndo(ISystem system, SystemInfo info, IReadOnlyList<GpuInfo> gpus) =>
        [.. new[] { GpuMode.Nvidia, GpuMode.Amd }.SelectMany(m => Build(system, info, m, gpus)).DistinctBy(t => t.Id), .. RetiredTweaks.All(gpus)];
}
