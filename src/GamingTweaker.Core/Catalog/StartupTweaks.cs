using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using static GamingTweaker.Core.Catalog.Common;

namespace GamingTweaker.Core.Catalog;

/// <summary>Autostart-Programme zum Selbstauswählen (A13). Jeder Eintrag ist ein eigener Tweak, keiner ist vorausgewählt.</summary>
internal static class StartupTweaks
{
    private const string StartMenu = @"Microsoft\Windows\Start Menu\Programs\Startup";

    public static IEnumerable<Tweak> All(ISystem s)
    {
        var commonData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
        var sources = new (string Name, Func<IEnumerable<Tweak>> Read)[]
        {
            (Tr("your account", "dein Konto"), () => FromRegistry(s, RegistryRoot.User, $@"{CV}\Run", "Run")),
            (Tr("all users", "alle Benutzer"), () => FromRegistry(s, RegistryRoot.Machine, $@"{CV}\Run", "Run")),
            (Tr("32-bit programs", "32-Bit-Programme"), () => FromRegistry(s, RegistryRoot.Machine, @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", "Run32")),
            (Tr("your startup folder", "dein Autostart-Ordner"), () => FromFolder(s, RegistryRoot.User, Path.Combine(s.User.RoamingAppData, StartMenu))),
            (Tr("startup folder for all users", "Autostart-Ordner für alle"), () => FromFolder(s, RegistryRoot.Machine, Path.Combine(commonData, StartMenu))),
        };
        foreach (var (name, read) in sources)
        {
            var (entries, problem) = TryRead(() => read().ToList());
            foreach (var entry in entries) yield return entry;
            if (problem is null) continue;
            yield return new Tweak
            {
                Id = $"A13:Fehler:{name}", Title = Tr($"List can't be read ({name})", $"Liste nicht lesbar ({name})"), Category = TweakCategory.Startup, Rating = Rating.Optional,
                Description = Tr("Programs from this list are missing here.", "Programme aus dieser Liste fehlen hier."), Warning = Tr("Check Startup apps in Task Manager instead.", "Sieh stattdessen im Task-Manager unter Autostart nach."), NotApplicableReason = _ => problem,
            };
        }
    }

    private static IEnumerable<Tweak> FromRegistry(ISystem s, RegistryRoot root, string path, string list) =>
        s.Registry.ValueNames(root, path).Where(n => n.Length > 0)
            .Select(name => Entry(root, list, name, name, s.Registry.Get(root, path, name)?.Value as string ?? ""));

    private static IEnumerable<Tweak> FromFolder(ISystem s, RegistryRoot root, string folder) =>
        s.Files.List(folder).Where(f => !string.Equals(Path.GetFileName(f), "desktop.ini", StringComparison.OrdinalIgnoreCase))
            .Select(file => Entry(root, "StartupFolder", Path.GetFileName(file), Path.GetFileNameWithoutExtension(file), file));

    // Ohne ihren Autostart lassen sich manche Spiele erst nach einem Neustart wieder öffnen.
    private static readonly string[] AntiCheats = ["vanguard", "vgtray", "vgc.exe", "anticheat", "battleye", "beservice", "faceit", "eseaclient", "punkbuster", "pnkbstr",
        "xigncode", "gameguard", "gamemon.des", "npggsvc", "nprotect", "sguard32", "sguard64", "sguardsvc", "sguardupdate", "aceservice64", "acesetup64", "ricochet", "equ8"];

    /// <summary>Leerzeichen und Striche zählen nicht, damit auch „Easy Anti-Cheat“ erkannt wird.</summary>
    internal static bool IsAntiCheat(string text)
    {
        var plain = text.Replace(" ", "").Replace("-", "").Replace("_", "");
        return AntiCheats.Any(a => plain.Contains(a, StringComparison.OrdinalIgnoreCase));
    }

    private static Tweak Entry(RegistryRoot root, string list, string name, string title, string command) => new()
    {
        Flags = IsAntiCheat($"{name}|{command}") ? TweakFlags.AntiCheat : TweakFlags.None,
        Id = $"A13:{root}:{list}:{name}", Title = title, Category = TweakCategory.Startup, Rating = Rating.Optional, Effect = EffectTiming.SignOut,
        Description = command,
        Warning = Tr("The program no longer starts automatically with Windows. You can still open it manually.", "Das Programm startet dann nicht mehr automatisch mit Windows. Von Hand öffnen geht weiter."),
        Actions = [new StartupOffAction(root, list, name)],
    };
}
