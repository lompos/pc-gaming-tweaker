global using static GamingTweaker.Core.Translation;
using System.Globalization;

namespace GamingTweaker.Core;

public enum Language { English, German }

/// <summary>
/// Jeder Text steht in beiden Sprachen direkt dort, wo er gebraucht wird. Texte deshalb nie in const oder static readonly ablegen,
/// sonst bleiben sie nach dem Umschalten in der alten Sprache.
/// </summary>
public static class Translation
{
    private static volatile Language _current = Language.English;
    public static Language Current
    {
        get => _current;
        set
        {
            _current = value;
            // Auch Fehlermeldungen von .NET selbst sollen in dieser Sprache kommen.
            CultureInfo.CurrentUICulture = CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo(value == Language.German ? "de-DE" : "en-US");
        }
    }

    public static string Tr(string english, string german) => _current == Language.German ? german : english;
}
