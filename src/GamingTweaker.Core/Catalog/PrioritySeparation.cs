namespace GamingTweaker.Core.Catalog;

/// <summary>
/// Übersetzt Win32PrioritySeparation in das, was Windows daraus macht. Nach Microsofts Tabelle stehen je zwei Bits für
/// Länge, Art und Vorrang; 0 und nicht belegte Werte bedeuten den Standard für Heim-PCs: kurz, veränderlich, höchster Vorrang.
/// </summary>
internal static class PrioritySeparation
{
    public static (uint Length, uint Kind, uint Boost) Meaning(uint value)
    {
        var (length, kind, boost) = ((value >> 4) & 3, (value >> 2) & 3, value & 3);
        return (length is 1 or 2 ? length : 2, kind is 1 or 2 ? kind : 1, Math.Min(boost, 2));
    }
}
