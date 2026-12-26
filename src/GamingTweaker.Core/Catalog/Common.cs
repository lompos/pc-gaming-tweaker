using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Catalog;

internal static class Common
{
    public const string CV = @"Software\Microsoft\Windows\CurrentVersion";
    public static string EffectNotChecked => Tr("Applying and undoing works on a throwaway Windows. Whether it really has an effect in everyday use has not been checked yet.",
        "Setzen und Zurücknehmen klappen auf einem Wegwerf-Windows. Ob es im Alltag wirklich wirkt, ist noch nicht geprüft.");
    public static string NotTriedYet => Tr("Not tried on a real PC yet.", "Noch nicht auf einem echten PC ausprobiert.");
    public static string OtherAccount => Tr("You are signed in with a different account than the one this program runs under. This setting can't be changed in that case.",
        "Du bist mit einem anderen Konto angemeldet als dem, unter dem dieses Programm läuft. Diese Einstellung lässt sich dann nicht setzen.");

    public static RegistryAction User(string path, string name, uint value, uint? absent = null, Func<uint, bool>? same = null, Func<ISystem, bool?>? elsewhere = null) =>
        RegistryAction.Dword(RegistryRoot.User, path, name, value, absent, same, elsewhere);
    public static RegistryAction Machine(string path, string name, uint value, uint? absent = null, Func<uint, bool>? same = null, Func<ISystem, bool?>? elsewhere = null) =>
        RegistryAction.Dword(RegistryRoot.Machine, path, name, value, absent, same, elsewhere);

    /// <summary>Diese Richtlinie schaltet die Spielaufnahme für alle ab, egal was der einzelne Benutzer eingestellt hat.</summary>
    public static bool? RecordingForbidden(ISystem s) => s.Registry.Get(RegistryRoot.Machine, @"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR")?.Value is 0;

    /// <summary>Eine misslungene Abfrage sperrt nur den betroffenen Tweak, nicht die ganze Liste.</summary>
    public static (IReadOnlyList<T> Items, string? Problem) TryRead<T>(Func<IReadOnlyList<T>> read)
    {
        try { return (read(), null); }
        catch (Exception ex) { return ([], Tr("Can't be read: ", "Nicht lesbar: ") + ex.Message); }
    }

    /// <summary>Diese Windows-Funktionen wirken nur auf das Konto, unter dem das Programm läuft.</summary>
    public static string? NeedsSameAccount(ISystem s) => s.User.IsProcessUser ? null : OtherAccount;
}
