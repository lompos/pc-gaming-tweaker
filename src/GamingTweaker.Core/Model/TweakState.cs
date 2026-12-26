using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Model;

public enum StateKind { NotSet, Partly, Set, SetByDefault, AfterRestart, Unknown }

/// <summary>Was die Liste über den heutigen Zustand eines Tweaks sagt.</summary>
public sealed record TweakState(StateKind Kind, string Text)
{
    public bool IsApplied => Kind is StateKind.Set or StateKind.SetByDefault or StateKind.AfterRestart;

    public static TweakState Pending => new(StateKind.AfterRestart, Tr("set, active after restart", "gesetzt, wirkt nach Neustart"));

    public static TweakState Read(Tweak tweak, string? optionId, ISystem system)
    {
        var states = tweak.ActionsFor(optionId).Select(a => a.State(system)).ToList();
        var done = states.Count(s => s is ActionState.Set or ActionState.SetByDefault);
        if (done == states.Count)
        {
            if (tweak.RunsNow?.Invoke(system) == false) return Pending;
            return states.All(s => s == ActionState.SetByDefault)
                ? new(StateKind.SetByDefault, Tr("already the default", "ab Werk schon so"))
                : new(StateKind.Set, tweak.VerificationNote is null ? Tr("already set", "bereits gesetzt") : Tr("saved, effect can't be checked", "gespeichert, Wirkung nicht prüfbar"));
        }
        if (states.Contains(ActionState.NotSet))
            return done == 0 ? new(StateKind.NotSet, Tr("not set", "nicht gesetzt")) : new(StateKind.Partly, Tr($"partly set ({done} of {states.Count})", $"teilweise gesetzt ({done} von {states.Count})"));
        return new(StateKind.Unknown, Tr("can't be determined", "nicht feststellbar"));
    }
}
