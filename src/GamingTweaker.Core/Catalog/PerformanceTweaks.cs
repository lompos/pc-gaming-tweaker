using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using static GamingTweaker.Core.Catalog.Common;

namespace GamingTweaker.Core.Catalog;

/// <summary>Leistung, Anzeige und Netzwerk aus Abschnitt 1 der Tweak-Liste.</summary>
internal static class PerformanceTweaks
{
    private const string Multimedia = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";
    private const string DeviceGuard = @"SYSTEM\CurrentControlSet\Control\DeviceGuard";
    private const string Integrity = DeviceGuard + @"\Scenarios\HypervisorEnforcedCodeIntegrity";
    private const string MmcssStudy = "https://djdallmann.github.io/GamingPCSetup/CONTENT/RESEARCH/WINSERVICES";
    private static readonly string[] TimerElements = ["useplatformclock", "useplatformtick", "disabledynamictick", "tscsyncpolicy"];

    public static IEnumerable<Tweak> All(ISystem system, SystemInfo info)
    {
        // Fehlt der gespeicherte Wert, entscheidet der Treiber. Dann zählt, wie Windows gerade wirklich läuft.
        var scheduling = system.Displays.Scheduling;
        yield return new Tweak
        {
            Id = "A3", Title = Tr("Turn on Optimizations for windowed games", "Optimierungen für Fenstermodus an"), Category = TweakCategory.Graphics, Rating = Rating.Recommended, Effect = EffectTiming.GameRestart,
            Description = Tr("Older DirectX games use the faster presentation mode in borderless window mode. Less input lag.", "Ältere DirectX-Spiele nutzen im randlosen Fenster die schnellere Bildausgabe. Weniger Input-Lag."),
            UntestedNote = EffectNotChecked,
            Actions = [new RegistryListPartAction(RegistryRoot.User, @"Software\Microsoft\DirectX\UserGpuPreferences", "DirectXUserGlobalSettings", "SwapEffectUpgradeEnable", "1",
                // Ab Werk an ist belegt für Windows 11 24H2 und neuer. Für ältere Ausgaben zeigt das Programm „nicht feststellbar“.
                absent: info.Build >= 26100 ? "1" : null)],
        };
        yield return new Tweak
        {
            Id = "A4", Title = Tr("Turn on HAGS (hardware-accelerated GPU scheduling)", "HAGS an (Grafikplanung durch die Grafikkarte)"), Category = TweakCategory.Graphics, Rating = Rating.Recommended, Effect = EffectTiming.Restart,
            Description = Tr("The graphics card schedules part of its work itself. Required for DLSS Frame Generation. It can cause stutter on some PCs. If that happens, turn it off again.", "Die Grafikkarte plant ihre Aufgaben teilweise selbst. Nötig für DLSS Frame Generation. Bei manchen PCs kann es Ruckler verursachen, dann wieder ausschalten."),
            UntestedNote = Tr("Not yet tested on a real graphics card.", "Noch nicht mit einer echten Grafikkarte ausprobiert."),
            NotApplicableReason = s => s.Displays.Scheduling is { Supported: false } ? Tr("Your graphics card or its driver does not support HAGS.", "Deine Grafikkarte oder ihr Treiber beherrscht HAGS nicht.") : null,
            RunsNow = s => s.Displays.Scheduling?.Running,
            Actions = [Machine(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2, absent: scheduling?.Running switch { true => 2, false => 1, null => null })],
        };
        yield return new Tweak
        {
            Id = "A5", Title = Tr("Turn off Memory Integrity", "Speicherintegrität aus"), Category = TweakCategory.Performance, Rating = Rating.NotRecommended, Effect = EffectTiming.Restart,
            Flags = TweakFlags.Security | TweakFlags.AntiCheat,
            Description = Tr("Turns off a protection in the Windows kernel that costs CPU performance.", "Schaltet einen Schutz im Windows-Kern ab, der CPU-Leistung kostet."),
            Warning = Tr("Gives a measurable gain when the CPU is the bottleneck: ComputerBase measured around 4% more FPS on average, from -1 to +13% depending on the game. In return you lose a protection against malicious code in the Windows kernel, and some anti-cheats may require the feature. Riot Vanguard, for example, can then only run permanently in the background instead of on demand.", "Bringt messbar Leistung, wenn die CPU bremst: ComputerBase maß im Schnitt rund 4 % mehr FPS, je nach Spiel −1 bis +13 %. Dafür fällt ein Schutz gegen Schadcode im Windows-Kern weg, und manche Anti-Cheats können die Funktion verlangen. Riot Vanguard läuft ohne sie zum Beispiel nur noch dauerhaft im Hintergrund statt bei Bedarf."),
            SourceUrl = "https://www.computerbase.de/2024-09/benchmarks-windows-11-23h2-kb5041587-24h2-hvci/",
            NotApplicableReason = s => new[] { Integrity, DeviceGuard }.Any(k => s.Registry.Get(RegistryRoot.Machine, k, "Locked")?.Value is 1) ? Tr("Locked by the firmware or an administrator.", "Von der Firmware oder dem Administrator gesperrt.") : null,
            RunsNow = _ => info.MemoryIntegrityRunning is { } running ? !running : null,
            Actions = [Machine(Integrity, "Enabled", 0, absent: info.MemoryIntegrityRunning switch { true => 1, false => 0, null => null })],
        };

        var (planRating, planWarning) = info switch
        {
            { IsLaptop: true } => (Rating.NotRecommended, Tr("Not recommended for laptops: more heat, fan noise, and battery use. Some laptops do not offer the plan at all.", "Für Laptops nicht empfohlen: mehr Wärme, Lüfterlärm und Akkuverbrauch. Manche Laptops bieten den Plan gar nicht an.")),
            { IsDualCcdX3D: true } => (Rating.NotRecommended, Tr("The \"Balanced\" plan is recommended for this CPU. According to user reports, games otherwise tend to end up on cores without 3D cache.", "Für diese CPU wird „Ausbalanciert“ empfohlen. Laut Nutzerberichten landen Spiele sonst eher auf den Kernen ohne 3D-Cache.")),
            _ => (Rating.Recommended, Tr("Keeps the CPU closer to its maximum clock speed. Small tests usually show no difference or only a small difference, with smoother frame pacing in a few cases. Uses more power.", "Hält die CPU näher am Höchsttakt. Kleine Tests zeigen meist keinen oder nur geringen Unterschied, vereinzelt gleichmäßigere Bilder. Verbraucht mehr Strom.")),
        };
        yield return new Tweak
        {
            Id = "A6", Title = Tr("\"Ultimate Performance\" power plan", "Energieplan „Ultimative Leistung“"), Category = TweakCategory.Performance, Rating = planRating,
            Description = Tr("Enables the hidden high-performance power plan in Windows.", "Aktiviert den versteckten Hochleistungsplan von Windows."), Warning = planWarning,
            SourceUrl = info.IsDualCcdX3D ? "https://www.xda-developers.com/your-high-performance-power-plan-might-be-hurting-your-cpus-gaming-performance"
                : "https://www.xda-developers.com/this-hidden-windows-11-power-plan-improved-my-games-performance/",
            PossibleGain = planRating == Rating.Recommended ? Tr("The CPU does not have to raise its clock speed first when a game suddenly needs power.", "Die CPU muss nicht erst hochtakten, wenn ein Spiel plötzlich Leistung braucht.") : null,
            Actions = [new UltimatePowerPlanAction()],
        };

        var optics = Tr("Cosmetic only: The desktop feels faster. Higher FPS are not proven, but a small effect is possible on weak hardware.", "Reine Optik: Der Desktop wirkt flotter. Mehr FPS sind nicht belegt, auf schwacher Hardware ist ein kleiner Effekt möglich.");
        var lessToDraw = Tr("Windows has fewer effects to draw.", "Windows muss weniger Effekte zeichnen.");
        yield return new Tweak
        {
            Id = "A7", Title = Tr("Reduce visual effects", "Visuelle Effekte reduzieren"), Category = TweakCategory.Performance, Rating = Rating.Recommended, Effect = EffectTiming.SignOut, PossibleGain = lessToDraw,
            Description = Tr("Turns off effects. Thumbnails, window contents while dragging, and font smoothing remain unchanged.", "Schaltet Effekte ab. Miniaturansichten, Fensterinhalt beim Ziehen und Schriftglättung bleiben, wie sie sind."), Warning = optics,
            NotApplicableReason = NeedsSameAccount,
            Actions =
            [
                .. new[]
                {
                    UiEffect.ClientAreaAnimation, UiEffect.WindowAnimation, UiEffect.MenuAnimation, UiEffect.ToolTipAnimation, UiEffect.SelectionFade,
                    UiEffect.CursorShadow, UiEffect.DropShadow, UiEffect.ComboBoxAnimation, UiEffect.ListBoxSmoothScrolling,
                }.Select(e => new UiEffectAction(e, false)),
            ],
        };
        yield return new Tweak
        {
            Id = "A8", Title = Tr("Turn off transparency and animations", "Transparenz und Animationen aus"), Category = TweakCategory.Performance, Rating = Rating.Recommended, PossibleGain = lessToDraw,
            Description = Tr("Windows and the taskbar become opaque, and transitions are removed.", "Fenster und Taskleiste werden undurchsichtig, Übergänge entfallen."), Warning = optics, SourceUrl = "https://learn.microsoft.com/en-us/windows/apps/develop/settings/settings-common",
            NotApplicableReason = NeedsSameAccount,
            Actions = [User($@"{CV}\Themes\Personalize", "EnableTransparency", 0, absent: 1), new UiEffectAction(UiEffect.ClientAreaAnimation, false)],
        };
        yield return new Tweak
        {
            Id = "A18", Title = Tr("Games priority \"High\"", "Games-Priorität „High“"), Category = TweakCategory.Performance, Rating = Rating.Recommended, Effect = EffectTiming.Restart,
            PossibleGain = Tr("Games that register with this service get CPU time sooner.", "Spiele, die sich bei diesem Dienst anmelden, bekommen eher Rechenzeit."),
            Description = Tr("Sets the Scheduling Category for games in the Multimedia Class Scheduler service.", "Setzt die Scheduling Category für Spiele im Multimedia-Dienst."),
            Warning = Tr("Only affects programs that register with Windows for this. In a study with Fortnite, Apex, and CS:GO, none of the games did this. As far as known today, it does no harm.", "Wirkt nur auf Programme, die sich bei Windows dafür anmelden. In einer Untersuchung mit Fortnite, Apex und CS:GO tat das kein Spiel. Schadet nach heutigem Stand nicht."),
            SourceUrl = MmcssStudy,
            Actions = [RegistryAction.Text(RegistryRoot.Machine, $@"{Multimedia}\Tasks\Games", "Scheduling Category", "High", absent: "Medium")],
        };

        yield return new Tweak
        {
            Id = "A19", Title = "Win32PrioritySeparation 26", Category = TweakCategory.Performance, Rating = Rating.Recommended,
            PossibleGain = Tr("If an earlier tweak changed the value, the game in the foreground gets its usual priority back.", "Hat ein früherer Tweak den Wert verstellt, bekommt das Spiel im Vordergrund seinen üblichen Vorrang zurück."),
            Description = Tr("Gives the foreground game the usual priority. This also reverts different values left by earlier tweaks.", "Gibt dem Spiel im Vordergrund den üblichen Vorrang. Macht damit abweichende Werte aus früheren Tweaks rückgängig."),
            Warning = Tr("According to Microsoft's description, the value 26 (hexadecimal) means the same as the Windows default. So it gives you nothing beyond the normal state.", "Der Wert 26 (hexadezimal) bedeutet nach Microsofts Beschreibung dasselbe wie der Standard von Windows. Mehr als den Normalzustand bringt er also nicht."),
            SourceUrl = "https://learn.microsoft.com/en-us/archive/blogs/embedded/master-your-quantum",
            Actions = [Machine(@"SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 0x26, absent: 2, same: v => PrioritySeparation.Meaning(v) == PrioritySeparation.Meaning(0x26))],
        };
        yield return new Tweak
        {
            Id = "A20", Title = Tr("Turn off network throttling", "Netzwerkdrosselung aus"), Category = TweakCategory.Network, Rating = Rating.Recommended, Effect = EffectTiming.Restart,
            PossibleGain = Tr("Network packets are no longer held back when music or a video plays alongside the game.", "Netzwerkpakete werden nicht mehr gebremst, wenn neben dem Spiel Musik oder ein Video läuft."),
            Description = Tr("Removes the packet throttle during audio or video playback.", "Hebt die Paketbremse bei laufender Audio- oder Videowiedergabe auf."),
            Warning = Tr("Lifts a throttle that only starts at around 10,000 packets per second and only during audio or video playback. A better ping is not proven. The video also recommends testing it separately.", "Hebt eine Bremse auf, die erst ab rund 10.000 Paketen pro Sekunde und nur bei laufender Audio- oder Videowiedergabe greift. Ein besserer Ping ist nicht belegt. Auch das Video rät, es einzeln zu testen."),
            SourceUrl = "https://learn.microsoft.com/en-us/archive/blogs/markrussinovich/vista-multimedia-playback-and-network-throughput",
            Actions = [Machine(Multimedia, "NetworkThrottlingIndex", 0xFFFFFFFF, absent: 10)],
        };
        yield return new Tweak
        {
            Id = "A21", Title = "SystemResponsiveness 10", Category = TweakCategory.Performance, Rating = Rating.Recommended, Effect = EffectTiming.Restart,
            PossibleGain = Tr("Leaves more CPU time for games that use this service.", "Lässt mehr Rechenzeit für Spiele übrig, die diesen Dienst nutzen."),
            Description = Tr("Reserves less CPU time for background tasks.", "Reserviert weniger CPU-Zeit für Hintergrundaufgaben."),
            Warning = Tr("Reserves 10% instead of 20% of CPU time for background tasks. Only affects programs that use the Multimedia Class Scheduler service. Barely noticeable, but safe.", "Reserviert 10 statt 20 % CPU-Zeit für Hintergrundaufgaben. Betrifft nur Programme, die den Multimedia-Dienst nutzen. Kaum spürbar, aber unbedenklich."),
            SourceUrl = "https://learn.microsoft.com/en-us/windows/win32/procthread/multimedia-class-scheduler-service",
            Actions = [Machine(Multimedia, "SystemResponsiveness", 10, absent: 20, same: v => v is >= 10 and < 20)],
        };

        var (displays, displayProblem) = TryRead(system.Displays.Current);
        yield return new Tweak
        {
            Id = "B2", Title = Tr("Highest refresh rate", "Höchste Bildwiederholrate"), Category = TweakCategory.Graphics, Rating = Rating.Recommended,
            Description = Tr("Windows often runs at only 60 Hz, even if your monitor can do more. Reverts after 15 seconds if you do not confirm.", "Windows läuft oft nur mit 60 Hz, auch wenn dein Monitor mehr kann. Wird nach 15 Sekunden zurückgesetzt, wenn du nicht bestätigst."),
            UntestedNote = Tr("Not yet tested on any monitor with multiple refresh rates.", "Bisher auf keinem Monitor mit mehreren Bildwiederholraten ausprobiert."),
            NotApplicableReason = _ => displayProblem ?? (displays.Count == 0 ? Tr("No monitor found.", "Kein Monitor gefunden.") : null),
            KeepQuestion = Tr("Do you see the image correctly? If you do not answer, the previous refresh rate will be restored.", "Siehst du das Bild richtig? Ohne Antwort wird die alte Bildwiederholrate wiederhergestellt."),
            Actions = displays.Select(d => (ITweakAction)new DisplayHertzAction(d.Device, d.MaxHertz)).ToList(),
        };

        var (cards, cardProblem) = TryRead(system.Network.Physical);
        var able = cards.Select(c => (Card: c, Action: NetworkPowerSavingOffAction.For(system, c))).Where(x => x.Action is not null).ToList();
        var names = string.Join(", ", (able.Count > 0 ? able.Select(x => x.Card) : cards).Select(c => c.Description).Distinct());
        // Nur für diese beiden Karten empfiehlt der Hersteller selbst das Abschalten bei Abbrüchen. Der Treiber von Windows kann es bei ihnen nicht.
        static bool HasKnownProblem(NetworkAdapter c) => new[] { "I225", "I226" }.Any(n => c.Description.Contains(n, StringComparison.OrdinalIgnoreCase));
        var knownProblem = able.Any(x => HasKnownProblem(x.Card));
        var driverHint = cards.Any(HasKnownProblem) ? Tr(" It works with the driver from Intel.", " Mit dem Treiber von Intel geht es.") : "";
        yield return new Tweak
        {
            Id = "B5", Title = Tr("Turn off Energy-Efficient Ethernet", "Energiesparendes Ethernet aus"), Category = TweakCategory.Network, Rating = Rating.Recommended,
            PossibleGain = knownProblem ? null : Tr("The network adapter does not have to wake up first, which can avoid short delays.", "Die Netzwerkkarte muss nicht erst aufwachen. Das kann kurze Verzögerungen vermeiden."),
            Description = Tr("The network adapter no longer goes to sleep during short pauses. The connection drops briefly while the setting is changed.", "Die Netzwerkkarte schläft in kurzen Pausen nicht mehr ein. Das Netz ist beim Umstellen kurz weg.") + (able.Count > 0 ? Tr($" Found: {names}.", $" Gefunden: {names}.") : ""),
            Warning = knownProblem ? null : Tr("Helps if your cable connection stutters or drops. If it runs stably, no difference is expected. A better ping is not proven.", "Hilft, wenn deine Kabelverbindung stockt oder abbricht. Läuft sie stabil, ist kein Unterschied zu erwarten. Ein besserer Ping ist nicht belegt."),
            SourceUrl = "https://www.intel.com/content/www/us/en/support/articles/000093989/ethernet-products.html",
            UntestedNote = Tr("Detection works on real adapters. Changing the setting itself has not yet been tried on them.", "Erkennen klappt auf echten Karten. Das Umstellen selbst ist dort noch nicht ausprobiert."),
            NotApplicableReason = _ => cardProblem ?? (cards.Count == 0 ? Tr("No network adapter found.", "Keine Netzwerkkarte gefunden.") : able.Count == 0 ? Tr($"The driver does not offer this setting ({names}).{driverHint}", $"Der Treiber bietet diese Einstellung nicht an ({names}).{driverHint}") : null),
            Actions = able.Select(x => (ITweakAction)x.Action!).ToList(),
        };
        yield return new Tweak
        {
            Id = "B6", Title = Tr("Reset old timer tweaks", "Alte Timer-Tweaks zurücksetzen"), Category = TweakCategory.Performance, Rating = Rating.Recommended, Effect = EffectTiming.Restart,
            Description = Tr("Removes remnants of earlier tweaks that, according to Microsoft, were intended only for troubleshooting.", "Entfernt Reste früherer Tweaks, die laut Microsoft nur zur Fehlersuche gedacht sind."),
            SourceUrl = "https://learn.microsoft.com/en-us/windows-hardware/drivers/devtest/bcdedit--set",
            NotApplicableReason = s => TimerElements.All(e => s.Boot.Get(e) is null) ? Tr("No old timer tweaks found.", "Keine alten Timer-Tweaks gefunden.") : null,
            Actions = TimerElements.Select(e => (ITweakAction)new BootElementRemovedAction(e)).ToList(),
        };
    }
}
