using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.ViewModels;

/// <summary>Eine Zeile in der Liste.</summary>
public sealed class TweakRow : Observable
{
    private bool _isChecked, _isReasonOpen;
    private TweakState? _state;
    private string? _blockedReason;
    private TweakOption? _option;

    public TweakRow(Tweak tweak, int order = 0)
    {
        Order = order;
        Tweak = tweak;
        _option = tweak.FindOption(null);
        ToggleReason = new Command(() => IsReasonOpen = !IsReasonOpen);
    }

    public Tweak Tweak { get; }
    /// <summary>Platz im Katalog. Ohne ihn würde die Sortierung nach Gruppen die Reihenfolge verwürfeln.</summary>
    public int Order { get; }
    public string Title => Tweak.Title;
    public string Description => Tweak.Description;
    public IReadOnlyList<TweakOption> Options => Tweak.Options;
    public bool HasOptions => Tweak.Options.Count > 1;
    public bool IsLink => Tweak.SettingsUri is not null;
    public bool IsSecurity => Tweak.Flags.HasFlag(TweakFlags.Security);
    public bool IsAntiCheat => Tweak.Flags.HasFlag(TweakFlags.AntiCheat);
    public bool IsUntested => Tweak.UntestedNote is not null;
    public Command ToggleReason { get; }

    /// <summary>Gruppe in der Liste. Sie bleibt gleich, auch wenn eine Auswahl eine andere Einstufung hat.</summary>
    public Rating Group => Tweak.Rating;

    public Rating Rating => Option?.Rating ?? Tweak.Rating;
    public bool HasReason => Reason.Length > 0;

    public string Reason
    {
        get
        {
            var parts = new List<string>();
            if (Option?.Warning is { } fromOption) parts.Add(fromOption);
            else if (Tweak.Warning is { } own) parts.Add(own);
            if (Tweak.PossibleGain is { } gain) parts.Add(Tr("Why it is recommended: ", "Warum empfohlen: ") + gain + Tr(" This is plausible in theory, but not proven.", " Das ist theoretisch plausibel, aber nicht belegt."));
            if (IsSecurity) parts.Add(Tr("Lowers the security of your PC.", "Senkt die Sicherheit deines PCs."));
            if (IsAntiCheat) parts.Add(Tr("May affect anti-cheat programs.", "Kann Anti-Cheat-Programme betreffen."));
            if (Tweak.UntestedNote is { } note) parts.Add(Tr("Untested: ", "Ungetestet: ") + note);
            if (parts.Count > 0 && Tweak.SourceUrl is { } url) parts.Add(Tr("Source: ", "Quelle: ") + new Uri(url).Host.Replace("www.", ""));
            return string.Join("\n\n", parts);
        }
    }

    public TweakOption? Option
    {
        get => _option;
        set
        {
            if (value is null || !Set(ref _option, value)) return;
            Raise(nameof(Rating));
            Raise(nameof(Reason));
            Raise(nameof(HasReason));
            OptionChanged?.Invoke(this);
        }
    }

    /// <summary>Gewählt ist eine schlechter eingestufte Variante als die vorgesehene. Die drei Knöpfe stellen das zurück.</summary>
    public bool HasWorseOption => HasOptions && Option!.Rating > Options[0].Rating;
    public void ResetOption() => Option = Options[0];

    public event Action<TweakRow>? OptionChanged;
    public event Action? CheckedChanged;

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (Set(ref _isChecked, value && IsAvailable)) CheckedChanged?.Invoke();
            else if (value && !IsAvailable) Raise();
        }
    }

    public bool IsReasonOpen { get => _isReasonOpen; set => Set(ref _isReasonOpen, value); }

    public string? BlockedReason { get => _blockedReason; private set { if (Set(ref _blockedReason, value)) { Raise(nameof(IsAvailable)); Raise(nameof(StateText)); } } }
    /// <summary>null, solange noch gelesen wird oder es nichts zu lesen gibt.</summary>
    public TweakState? State { get => _state; private set { if (!Set(ref _state, value)) return; Raise(nameof(IsApplied)); Raise(nameof(StateText)); Raise(nameof(StateHelp)); } }
    public bool IsApplied => State?.IsApplied == true;
    public bool IsAvailable => BlockedReason is null && !IsLink;
    /// <summary>Was hinter der kurzen Anzeige steckt, erscheint beim Darüberfahren.</summary>
    public string? StateHelp => BlockedReason is not null ? null : State?.Kind switch
    {
        StateKind.SetByDefault => Tr("Nothing is saved here. The default of Windows or the driver is already right.",
            "Hier ist nichts gespeichert. Der Standard von Windows oder dem Treiber ist schon richtig."),
        StateKind.Unknown => Tr("Nothing is saved here, and it is not known for certain what applies then. Applying the tweak saves the value explicitly.",
            "Hier ist nichts gespeichert, und es ist nicht gesichert bekannt, was dann gilt. Beim Anwenden wird der Wert ausdrücklich gespeichert."),
        StateKind.Partly => Tr("Some of the values already fit. Applying the tweak only adds the missing ones.", "Ein Teil der Werte passt schon. Beim Anwenden kommen nur die fehlenden dazu."),
        StateKind.AfterRestart => Tr("The value is saved. Windows picks it up at the next start.", "Der Wert ist gespeichert. Windows übernimmt ihn beim nächsten Start."),
        _ => null,
    };

    public string StateText => BlockedReason ?? State?.Text ?? "";

    /// <summary>Liest den echten Zustand. Läuft im Hintergrund, das Ergebnis übernimmt <see cref="Accept"/>.</summary>
    /// <param name="changedSinceBoot">Das Programm hat diesen Tweak seit dem letzten Windows-Start gesetzt.</param>
    public (string? Blocked, TweakState? State) Inspect(ISystem system, bool changedSinceBoot)
    {
        if (IsLink) return (null, null);
        try
        {
            if (Tweak.WhyNotApplicable(system, Option?.Id) is { } reason) return (reason, null);
            if (Tweak.ActionsFor(Option?.Id).Count == 0) return (Tr("There is nothing to set here.", "Hier gibt es nichts einzustellen."), null);
            var state = TweakState.Read(Tweak, Option?.Id, system);
            // Manche Werte liest Windows nur beim Start. Ob sie schon wirken, verrät es nicht, der Zeitpunkt der Änderung aber schon.
            return (null, state.IsApplied && Tweak is { Effect: EffectTiming.Restart, RunsNow: null } && changedSinceBoot ? TweakState.Pending : state);
        }
        catch (Exception ex)
        {
            return (Tr("Can't be determined: ", "Nicht feststellbar: ") + ex.Message, null);
        }
    }

    public void Accept((string? Blocked, TweakState? State) result)
    {
        BlockedReason = result.Blocked;
        State = result.State;
        if (!IsAvailable) IsChecked = false;
    }

    public PlanItem ToPlanItem() => new(Tweak, IsChecked, Option?.Id);
}
