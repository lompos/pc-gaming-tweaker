namespace GamingTweaker.Core.Model;

public enum Rating { Recommended, Optional, NotRecommended }

public enum TweakScope { General, Nvidia, Amd }

public enum GpuMode { GeneralOnly, Nvidia, Amd }

public enum TweakCategory { Windows, Performance, Graphics, Network, Privacy, Startup }

[Flags]
public enum TweakFlags { None = 0, Security = 1, AntiCheat = 2 }

/// <summary>Ab wann eine Änderung wirkt.</summary>
public enum EffectTiming { Immediate, GameRestart, SignOut, Restart }

public enum TweakStatus
{
    Success,
    AlreadySet,
    RestartRequired,
    Failed,
    NotApplicable,
    Deselected,
    /// <summary>Nur im Testmodus: würde geändert, wurde aber nicht angefasst.</summary>
    WouldChange,
}

public static class TweakStatusText
{
    public static string Text(this TweakStatus status) => status switch
    {
        TweakStatus.Success => Tr("done", "erfolgreich"),
        TweakStatus.AlreadySet => Tr("was already set", "war bereits gesetzt"),
        TweakStatus.RestartRequired => Tr("restart needed", "Neustart nötig"),
        TweakStatus.Failed => Tr("failed", "fehlgeschlagen"),
        TweakStatus.NotApplicable => Tr("not applicable", "nicht anwendbar"),
        TweakStatus.Deselected => Tr("not selected", "abgewählt"),
        TweakStatus.WouldChange => Tr("would change (test mode)", "würde geändert (Testmodus)"),
        _ => status.ToString(),
    };
}
