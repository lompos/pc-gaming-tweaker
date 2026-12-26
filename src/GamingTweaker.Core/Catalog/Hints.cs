using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;

namespace GamingTweaker.Core.Catalog;

public enum HintState { Good, Check, Info }

/// <summary>Ein Hinweis zum Selbstprüfen. Das Programm ändert hier nichts.</summary>
public sealed record Hint(string Id, string Title, string Status, string Text, HintState State, string? SourceUrl = null);

public static class Hints
{
    private static string Bios => Tr("Setting in the BIOS/UEFI. ", "Einstellung im BIOS/UEFI. ");

    public static IReadOnlyList<Hint> Build(ISystem system, SystemInfo info, GpuMode mode, IReadOnlyList<GpuInfo> gpus, Func<GpuInfo, bool?> resizableBar)
    {
        var hints = new List<Hint>();

        var speeds = info.Memory.Select(m => m.ConfiguredMtps).Where(s => s > 0).Distinct().Order().ToList();
        hints.Add(new Hint("A22", "XMP / EXPO / DOCP",
            speeds.Count == 0 ? Tr("Can't be read", "Nicht auslesbar") : Tr($"RAM runs at {string.Join(Tr(" and ", " und "), speeds)} MT/s", $"RAM läuft mit {string.Join(Tr(" and ", " und "), speeds)} MT/s"),
            Bios + Tr("Check whether your RAM runs at the speed you paid for.", "Prüfe, ob dein RAM mit dem gekauften Tempo läuft."), HintState.Check));

        var card = ModeSelector.Target(mode, gpus);
        var bar = card is null ? null : resizableBar(card);
        hints.Add(new Hint("A24", Tr("Above 4G Decoding and Resizable BAR", "Above 4G Decoding und Resizable BAR"),
            bar switch { true => Tr("On", "Ist an"), false => Tr("Off", "Ist aus"), null => Tr("Can't be read, please check it yourself", "Nicht auslesbar, bitte selbst prüfen") },
            Bios + Tr("Usually improves performance, but some older games run slightly slower.", "Meist ein Gewinn, einzelne ältere Spiele werden etwas langsamer."), bar == true ? HintState.Good : HintState.Check,
            "https://www.club386.com/resizable-bar-on-or-off/"));

        if (info.Cores >= 8)
            hints.Add(new Hint("A23", "SMT / Hyper-Threading", info.Threads > info.Cores ? Tr("On", "Ist an") : Tr("Off or not present", "Ist aus oder nicht vorhanden"),
                Bios + Tr("The video recommends turning it off with 8 or more cores. Mixed results: A Ryzen 7 9700X was around 2.5% faster on average without SMT, while X3D models were often just as fast or slower. Only useful if you run your own before-and-after test.", "Das Video rät ab 8 Kernen zum Abschalten. Uneinheitlich: Ein Ryzen 7 9700X war ohne SMT im Schnitt rund 2,5 % schneller, X3D-Modelle dagegen oft gleich schnell oder langsamer. Nur mit eigenem Vorher-Nachher-Test sinnvoll."),
                HintState.Info, "https://techpowerup.com/review/amd-ryzen-9-9700x-performance-smt-disabled/"));

        var secureBoot = system.Registry.Get(RegistryRoot.Machine, @"SYSTEM\CurrentControlSet\Control\SecureBoot\State", "UEFISecureBootEnabled")?.Value;
        hints.Add(new Hint("H1", Tr("Leave Secure Boot and TPM on", "Secure Boot und TPM anlassen"),
            secureBoot switch { 1 => Tr("Secure Boot is on", "Secure Boot ist an"), 0 => Tr("Secure Boot is off", "Secure Boot ist aus"), _ => Tr("Can't be read", "Nicht auslesbar") },
            Bios + Tr("Some anti-cheats require both. This program never changes either of them.", "Manche Anti-Cheats verlangen beides. Dieses Programm ändert daran nie etwas."), secureBoot is 1 ? HintState.Good : HintState.Check));

        hints.Add(new Hint("H2", Tr("Memory Integrity", "Speicherintegrität"),
            info.MemoryIntegrityRunning switch { true => Tr("Running", "Läuft"), false => Tr("Not running", "Läuft nicht"), null => Tr("Can't be read", "Nicht auslesbar") },
            Tr("Shows the state since the last restart. You can turn it off under \"Performance\", but this reduces security.", "Zeigt den Zustand seit dem letzten Start. Abschalten kannst du sie unter „Leistung“, das senkt aber die Sicherheit."), HintState.Info));

        // Ab diesen Ständen ist die Korrektur enthalten; spätere Updates bringen sie mit.
        var fixedSince = info.Build switch { 26100 or 26200 or 26300 => 9711, 28000 => 3231, _ => (int?)null };
        var kb = info.Build == 28000 ? "KB5127646" : "KB5127648";
        if (info.Revision < fixedSince)
            hints.Add(new Hint("B7", Tr("Windows update for mouse stutter", "Windows-Update gegen Mausruckler"), Tr("Still missing", "Fehlt noch"),
                Tr($"The October 2026 update ({kb}) fixes mouse stutter in some games, according to Microsoft. Please run Windows Update.", $"Das Oktober-Update 2026 ({kb}) behebt laut Microsoft Mausruckler in manchen Spielen. Bitte Windows Update ausführen."), HintState.Check,
                $"https://support.microsoft.com/help/{kb[2..]}"));

        if (mode == GpuMode.Nvidia)
            hints.Add(new Hint("B8", Tr("Game filters in the NVIDIA app", "Spielfilter der NVIDIA App"), Tr("Please check it yourself", "Bitte selbst prüfen"), Tr("Can reduce FPS when it is on. Please check it in the NVIDIA app.", "Kann FPS kosten, wenn er an ist. Bitte in der NVIDIA App prüfen."), HintState.Check,
                "https://www.tomshardware.com/pc-components/gpus/we-tested-nvidia-app-performance-problems-games-run-up-to-15-percent-slower-with-the-app"));
        if (mode == GpuMode.Amd)
            hints.Add(new Hint("R1b", Tr("Additional toggles in AMD Software", "Weitere Schalter der AMD-Software"), Tr("Please check it yourself", "Bitte selbst prüfen"),
                Tr("The video also turns off \"Game Adjustment Tracking\", \"Tutorials\", and \"Always on Top\" in the settings. No confirmed values are known for this.", "Das Video schaltet in den Einstellungen auch „Game Adjustment Tracking“, „Tutorials“ und „Always on Top“ ab. Dafür sind keine gesicherten Werte bekannt."), HintState.Info));
        return hints;
    }
}
