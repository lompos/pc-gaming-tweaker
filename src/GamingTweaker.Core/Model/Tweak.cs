using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Model;

/// <summary>Eine von mehreren wählbaren Ausprägungen, zum Beispiel die Werte von Win32PrioritySeparation.</summary>
public sealed class TweakOption
{
    public required string Id { get; init; }
    public required string Label { get; init; }
    public required Rating Rating { get; init; }
    public string? Warning { get; init; }
    public required IReadOnlyList<ITweakAction> Actions { get; init; }
    public Func<ISystem, string?>? NotApplicableReason { get; init; }
}

/// <summary>Ein Tweak als eigenständiger Baustein: Beschreibung, Einstufung und die Aktionen dahinter.</summary>
public sealed class Tweak
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required TweakCategory Category { get; init; }
    public TweakScope Scope { get; init; } = TweakScope.General;
    public required Rating Rating { get; init; }

    /// <summary>Begründung für optional oder nicht empfohlen; erscheint beim Darüberfahren.</summary>
    public string? Warning { get; init; }

    /// <summary>
    /// Warum der Tweak die Leistung steigern könnte, obwohl ein Nachweis fehlt. Nur bei Tweaks, die allein deshalb empfohlen sind.
    /// </summary>
    public string? PossibleGain { get; init; }

    public string? SourceUrl { get; init; }
    public TweakFlags Flags { get; init; }
    public EffectTiming Effect { get; init; }

    /// <summary>Warum der Tweak als ungetestet gilt, sonst null. Ungetestetes wird nie vorausgewählt.</summary>
    public string? UntestedNote { get; init; }

    /// <summary>Was sich nach dem Setzen nicht prüfen lässt; steht dann im Ergebnis.</summary>
    public string? VerificationNote { get; init; }

    public IReadOnlyList<ITweakAction> Actions { get; init; } = [];
    public IReadOnlyList<TweakOption> Options { get; init; } = [];

    /// <summary>Liefert den Grund, warum der Tweak hier nicht geht, oder null.</summary>
    public Func<ISystem, string?>? NotApplicableReason { get; init; }

    /// <summary>Läuft Windows gerade schon so? false: gespeichert, wirkt aber erst nach dem Neustart. null: nicht auslesbar.</summary>
    public Func<ISystem, bool?>? RunsNow { get; init; }

    /// <summary>Frage, die nach dem Setzen bestätigt werden muss. Ohne Bestätigung wird zurückgestellt.</summary>
    public string? KeepQuestion { get; init; }

    /// <summary>Zusätzliche Rückfrage vor dem Start, zum Beispiel bei Bluetooth-Maus.</summary>
    public Func<ISystem, string?>? ExtraConfirmation { get; init; }

    /// <summary>Öffnet nur eine Windows-Einstellung, setzt selbst nichts.</summary>
    public string? SettingsUri { get; init; }

    /// <summary>Beim Öffnen schon angehakt. Vorsichtiger als der Knopf „Empfohlen“, denn darum hat noch niemand gebeten.</summary>
    public bool IsPreselected => Rating == Rating.Recommended && UntestedNote is null && SettingsUri is null && !Flags.HasFlag(TweakFlags.AntiCheat)
                                 && Category != TweakCategory.Startup;

    public TweakOption? FindOption(string? optionId) =>
        Options.Count == 0 ? null : Options.FirstOrDefault(o => o.Id == optionId) ?? Options[0];

    public IReadOnlyList<ITweakAction> ActionsFor(string? optionId) => FindOption(optionId)?.Actions ?? Actions;

    public IEnumerable<ITweakAction> AllActions => Actions.Concat(Options.SelectMany(o => o.Actions));

    public string? WhyNotApplicable(ISystem system, string? optionId = null) =>
        NotApplicableReason?.Invoke(system) ?? FindOption(optionId)?.NotApplicableReason?.Invoke(system);
}
