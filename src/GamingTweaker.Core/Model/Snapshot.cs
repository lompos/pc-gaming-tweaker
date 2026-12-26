namespace GamingTweaker.Core.Model;

/// <summary>
/// Gelesener Zustand einer Aktion. <see cref="Exists"/> = false bedeutet, dass der Wert nicht vorhanden war.
/// Beim Rückgängigmachen wird er dann gelöscht statt auf einen geratenen Standard gesetzt.
/// </summary>
public sealed record Snapshot(bool Exists, string? Kind = null, string? Data = null)
{
    public static readonly Snapshot Missing = new(false);

    public static Snapshot Of(string data, string? kind = null) => new(true, kind, data);
}
