using System.Globalization;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Actions;

/// <summary>Eine globale Einstellung im Nvidia-Treiber.</summary>
/// <param name="onlyIfPresent">Ein fehlender Wert gilt schon als richtig. Damit wird nur aufgeräumt, was jemand gesetzt hat.</param>
public sealed class NvidiaSettingAction(uint id, string target, bool isText = false, bool onlyIfPresent = false) : ITweakAction
{
    public uint Id => id;
    public string Target => target;
    public string Key => $"nvidia:{id:X8}";

    public static NvidiaSettingAction Dword(uint id, uint value, bool onlyIfPresent = false) =>
        new(id, value.ToString(CultureInfo.InvariantCulture), onlyIfPresent: onlyIfPresent);

    // Treiberstandard zählt als "nicht vorhanden". Rückgängig stellt dann wieder den Standard her, nicht eine feste Zahl.
    public Snapshot Read(ISystem s) => s.Nvidia.Get(id) is { UserSet: true } v ? Snapshot.Of(v.Value) : Snapshot.Missing;

    /// <summary>Hat niemand etwas gespeichert, gilt der Standard, den der Treiber selbst nennt.</summary>
    public ActionState State(ISystem s)
    {
        if (s.Nvidia.Get(id) is { UserSet: true } own) return (own.Value == target).AsState();
        if ((s.Nvidia.Get(id)?.Value ?? s.Nvidia.DefaultValue(id)) is { } standard) return standard == target ? ActionState.SetByDefault : ActionState.NotSet;
        return onlyIfPresent ? ActionState.SetByDefault : ActionState.Unknown;
    }

    public void Apply(ISystem s) => Set(s, target);

    public void Restore(ISystem s, Snapshot original)
    {
        if (original.Exists) Set(s, original.Data!);
        else s.Nvidia.RestoreDefault(id);
    }

    private void Set(ISystem s, string value)
    {
        if (isText) s.Nvidia.SetText(id, value);
        else s.Nvidia.SetDword(id, uint.Parse(value, CultureInfo.InvariantCulture));
    }
}

public sealed class AmdTessellationAction(int mode, int level) : ITweakAction
{
    public string Key => "amd:tessellation";
    public Snapshot Read(ISystem s) => s.Amd.Tessellation is { } t ? Snapshot.Of($"{t.Mode}|{t.Level}") : Snapshot.Missing;
    public ActionState State(ISystem s) => (s.Amd.Tessellation == (mode, level)).AsState();
    public void Apply(ISystem s) => s.Amd.SetTessellation(mode, level);
    public void Restore(ISystem s, Snapshot original) => original.Data!.Split('|').Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray().Pass(p => s.Amd.SetTessellation(p[0], p[1]));

    // Die Stufe zählt nur, wenn die Karte den Wert der Spiele überschreibt.
    public bool Matches(ISystem s, Snapshot expected)
    {
        var now = Read(s);
        return now == expected || (now.Exists && expected.Exists && now.Data![0] == expected.Data![0] && now.Data[0] != '2');
    }
}

public sealed class AmdAntiLagAction : ITweakAction
{
    public string Key => "amd:antilag";
    public Snapshot Read(ISystem s) => s.Amd.AntiLag is { } a ? Snapshot.Of($"{(a.Enabled ? 1 : 0)}|{a.Level}") : Snapshot.Missing;

    /// <summary>Stufe 0 ist das normale Anti-Lag.</summary>
    public ActionState State(ISystem s) => (s.Amd.AntiLag == (true, 0)).AsState();
    public void Apply(ISystem s) => s.Amd.SetAntiLag(true, 0);
    public void Restore(ISystem s, Snapshot original) => original.Data!.Split('|').Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray().Pass(p => s.Amd.SetAntiLag(p[0] == 1, p[1]));
}

internal static class PassExtensions
{
    public static void Pass<T>(this T value, Action<T> use) => use(value);
}
