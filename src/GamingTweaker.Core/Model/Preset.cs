namespace GamingTweaker.Core.Model;

/// <summary>Die drei Knöpfe, die eine ganze Auswahl setzen.</summary>
public enum Preset { Recommended, RecommendedAndOptional, All }

public static class PresetRules
{
    /// <summary>
    /// Ob ein Tweak zur Auswahl gehört. Ob er auf diesem PC überhaupt geht, entscheidet die Liste; für die andere Marke gibt es dort keine Einträge.
    /// Was Anti-Cheat betreffen kann, kommt nur bei <see cref="Preset.All"/> mit.
    /// </summary>
    public static bool Includes(this Preset preset, Tweak tweak) => preset switch
    {
        Preset.All => true,
        _ when tweak.Flags.HasFlag(TweakFlags.AntiCheat) => false,
        Preset.RecommendedAndOptional => tweak.Rating is Rating.Recommended or Rating.Optional,
        _ => tweak.Rating == Rating.Recommended,
    };
}
