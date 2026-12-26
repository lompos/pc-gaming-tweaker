using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Model;

/// <summary>Wie eine einzelne Einstellung gerade steht.</summary>
public enum ActionState
{
    NotSet,
    Set,
    /// <summary>Es ist nichts gespeichert, aber der Standard von Windows oder dem Treiber entspricht schon dem Ziel.</summary>
    SetByDefault,
    /// <summary>Es ist nichts gespeichert, und was dann gilt, ist nicht gesichert bekannt.</summary>
    Unknown,
}

/// <summary>Eine einzelne, umkehrbare Änderung am System.</summary>
public interface ITweakAction
{
    /// <summary>Eindeutig und über Programmversionen stabil. Unter diesem Schlüssel liegt der Ausgangswert in der Sicherung.</summary>
    string Key { get; }

    Snapshot Read(ISystem system);

    ActionState State(ISystem system);

    void Apply(ISystem system);

    void Restore(ISystem system, Snapshot original);

    /// <summary>Entspricht der heutige Zustand dem gespeicherten?</summary>
    bool Matches(ISystem system, Snapshot expected) => Read(system) == expected;
}

public static class TweakActionExtensions
{
    public static bool IsApplied(this ITweakAction action, ISystem system) => action.State(system) is ActionState.Set or ActionState.SetByDefault;

    /// <summary>Für Einstellungen, die sich immer eindeutig auslesen lassen.</summary>
    internal static ActionState AsState(this bool set) => set ? ActionState.Set : ActionState.NotSet;
}
