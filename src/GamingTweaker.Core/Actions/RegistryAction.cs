using System.Globalization;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using Microsoft.Win32;

namespace GamingTweaker.Core.Actions;

/// <summary>Setzt genau einen Registrierungswert.</summary>
/// <param name="absent">Was Windows macht, wenn der Wert fehlt. null heißt: nicht gesichert bekannt, dann zeigt das Programm genau das an.</param>
/// <param name="same">Andere Werte, die dasselbe bewirken.</param>
/// <param name="elsewhere">Windows kennt für manche Einstellungen einen zweiten Ort. true, wenn sie dort schon gilt. null, wenn er sich nicht lesen lässt.</param>
public sealed class RegistryAction(RegistryRoot root, string path, string name, RegistryData target, object? absent = null, Func<object, bool>? same = null,
    Func<ISystem, bool?>? elsewhere = null) : ITweakAction
{
    /// <summary>Art eines Ausgangszustands, bei dem schon der ganze Schlüssel fehlte.</summary>
    private const string KeyMissing = "KeyMissing";

    public RegistryRoot Root => root;
    public string Path => path;
    public string Name => name;
    public RegistryData Target => target;

    public string Key => $"reg:{root}:{path}:{name}";

    public static RegistryAction Dword(RegistryRoot root, string path, string name, uint value, uint? absent = null, Func<uint, bool>? same = null,
        Func<ISystem, bool?>? elsewhere = null) =>
        new(root, path, name, new RegistryData(RegistryValueKind.DWord, unchecked((int)value)), absent is { } a ? unchecked((int)a) : null,
            same is null ? null : v => same(unchecked((uint)(int)v)), elsewhere);

    public static RegistryAction Text(RegistryRoot root, string path, string name, string value, string? absent = null) =>
        new(root, path, name, new RegistryData(RegistryValueKind.String, value), absent);

    public static RegistryAction Binary(RegistryRoot root, string path, string name, params byte[] value) =>
        new(root, path, name, new RegistryData(RegistryValueKind.Binary, value));

    public Snapshot Read(ISystem system)
    {
        var data = system.Registry.Get(root, path, name);
        if (data is null)
            return new Snapshot(false, system.Registry.KeyExists(root, path) ? null : KeyMissing);
        return new Snapshot(true, data.Kind.ToString(), Encode(data));
    }

    public ActionState State(ISystem system)
    {
        var other = elsewhere is null ? false : elsewhere(system);
        if (other == true) return ActionState.Set;
        // Einen Wert der falschen Art liest Windows nicht. Er zählt deshalb nicht als gesetzt.
        if (system.Registry.Get(root, path, name) is { } data) return (data.Kind == target.Kind && Fits(data.Value)).AsState();
        return absent is null || other is null ? ActionState.Unknown : Fits(absent) ? ActionState.SetByDefault : ActionState.NotSet;
    }

    private bool Fits(object value) =>
        string.Equals(Encode(new RegistryData(target.Kind, value)), Encode(target), StringComparison.OrdinalIgnoreCase) || same?.Invoke(value) == true;

    public void Apply(ISystem system) => system.Registry.Set(root, path, name, target);

    public void Restore(ISystem system, Snapshot original)
    {
        if (original.Exists)
        {
            system.Registry.Set(root, path, name, Decode(original));
            return;
        }

        system.Registry.DeleteValue(root, path, name);
        if (original.Kind == KeyMissing)
            system.Registry.DeleteKeyIfEmpty(root, path);
    }

    // Ob der leere Schlüssel noch steht, ist für den Vergleich unwichtig: Entscheidend ist, dass der Wert fehlt.
    public bool Matches(ISystem system, Snapshot expected)
    {
        var now = Read(system);
        return expected.Exists ? now == expected : !now.Exists;
    }

    internal static string Encode(RegistryData data) => data.Kind switch
    {
        RegistryValueKind.DWord => unchecked((uint)Convert.ToInt32(data.Value, CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture),
        RegistryValueKind.QWord => unchecked((ulong)Convert.ToInt64(data.Value, CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture),
        RegistryValueKind.Binary or RegistryValueKind.None or RegistryValueKind.Unknown => Convert.ToHexString((byte[])data.Value),
        RegistryValueKind.MultiString => string.Join('\0', (string[])data.Value),
        _ => (string)data.Value,
    };

    internal static RegistryData Decode(Snapshot snapshot)
    {
        var kind = Enum.Parse<RegistryValueKind>(snapshot.Kind!);
        var text = snapshot.Data!;
        object value = kind switch
        {
            RegistryValueKind.DWord => unchecked((int)uint.Parse(text, CultureInfo.InvariantCulture)),
            RegistryValueKind.QWord => unchecked((long)ulong.Parse(text, CultureInfo.InvariantCulture)),
            RegistryValueKind.Binary or RegistryValueKind.None or RegistryValueKind.Unknown => Convert.FromHexString(text),
            RegistryValueKind.MultiString => text.Length == 0 ? [] : text.Split('\0'),
            _ => text,
        };
        return new RegistryData(kind, value);
    }
}
