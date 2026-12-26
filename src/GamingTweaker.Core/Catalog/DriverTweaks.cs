using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using static GamingTweaker.Core.Catalog.Common;

namespace GamingTweaker.Core.Catalog;

/// <summary>Treiber-Tweaks aus den Abschnitten 3 und 4. Es entsteht immer nur die Liste für den gewählten Modus.</summary>
internal static class DriverTweaks
{
    private static string NvidiaUntested => Tr("On a real NVIDIA card, only reading values and setting V-Sync have been tried so far.", "Auf einer echten Nvidia-Karte ist bisher nur das Lesen und das Setzen von V-Sync ausprobiert.");
    private static string AmdUntested => Tr("Not tested on real AMD hardware.", "Nicht auf echter AMD-Hardware getestet.");
    private const string NvidiaIds = "https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h";
    private const string AmdHelp = "https://www.amd.com/en/resources/support-articles/faqs/DH3-012.html";
    private const uint OpenGlGpu = 0x20D0F3E6, PreRendered = 0x007BA09E, UltraLowLatency = 0x10835000;

    public static IEnumerable<Tweak> All(ISystem system, SystemInfo info, GpuMode mode, IReadOnlyList<GpuInfo> gpus)
    {
        var card = ModeSelector.Target(mode, gpus);
        return mode switch
        {
            GpuMode.Nvidia => Nvidia(system, info, card),
            GpuMode.Amd => Amd(system, card),
            _ => [],
        };
    }

    private static string? DriverProblem(GpuInfo? card, string brand, string? interfaceProblem) =>
        card is null ? Tr($"No {brand} graphics card found.", $"Keine {brand}-Grafikkarte gefunden.") : !card.DriverUsable ? card.StateText : interfaceProblem;

    private static IEnumerable<Tweak> Nvidia(ISystem system, SystemInfo info, GpuInfo? card)
    {
        var problem = DriverProblem(card, "Nvidia", system.Nvidia.Unavailable);

        Tweak Setting(string id, string title, Rating rating, string description, string? warning, uint setting, uint value, string? source = null, string? gain = null) => new()
        {
            Id = id, Title = title, Category = TweakCategory.Graphics, Scope = TweakScope.Nvidia, Rating = rating, Effect = EffectTiming.GameRestart,
            Description = description, Warning = warning, PossibleGain = gain, SourceUrl = source ?? NvidiaIds, UntestedNote = NvidiaUntested,
            NotApplicableReason = s => problem ?? (s.Nvidia.AvailableValues(setting).Count == 0 ? Tr("Your driver does not recognize this setting.", "Dein Treiber kennt diese Einstellung nicht.") : null),
            Actions = [NvidiaSettingAction.Dword(setting, value)],
        };

        yield return Setting("N3", Tr("Turn off V-Sync", "V-Sync aus"), Rating.Recommended,
            Tr("Less input lag, but the image can tear (tearing). If you use G-SYNC, NVIDIA recommends leaving V-Sync on in the driver.", "Weniger Input-Lag, dafür kann das Bild zerreißen (Tearing). Wer G-SYNC nutzt, lässt V-Sync im Treiber laut NVIDIA besser an."), null, 0x00A879CF, 0x08416747,
            "https://www.nvidia.com/en-us/geforce/guides/system-latency-optimization-guide");

        var battlEye = Tr("The anti-cheat BattlEye advises turning this mode off, because other programs can be closed by mistake while you play.", "Das Anti-Cheat BattlEye rät, diesen Modus auszuschalten, weil beim Spielen andere Programme versehentlich beendet werden können.");
        yield return new Tweak
        {
            Id = "N5", Title = "Low Latency Mode", Category = TweakCategory.Graphics, Scope = TweakScope.Nvidia, Rating = Rating.Recommended, Effect = EffectTiming.GameRestart,
            Flags = TweakFlags.AntiCheat, Warning = battlEye,
            Description = Tr("Keeps at most one frame in the queue and can reduce input lag, especially in DirectX 11 games. With NVIDIA Reflex in the game, it probably adds nothing.", "Hält höchstens ein Bild in der Warteschlange und kann so den Input-Lag senken, vor allem in DirectX-11-Spielen. Mit NVIDIA Reflex im Spiel bringt es voraussichtlich nichts zusätzlich."),
            SourceUrl = "https://www.battleye.com/support/faq/", UntestedNote = NvidiaUntested,
            NotApplicableReason = _ => problem,
            Options =
            [
                new TweakOption
                {
                    Id = "on", Label = Tr("On", "Ein"), Rating = Rating.Recommended,
                    Actions = [NvidiaSettingAction.Dword(PreRendered, 1), NvidiaSettingAction.Dword(UltraLowLatency, 0, onlyIfPresent: true)],
                },
                new TweakOption
                {
                    Id = "ultra", Label = "Ultra", Rating = Rating.Optional,
                    Warning = Tr("Can reduce input lag further, but according to the video it costs FPS. It can only be set if your driver allows programs to do so. Otherwise set it in the NVIDIA Control Panel.", "Kann den Input-Lag weiter senken, aber laut Video FPS kosten. Lässt sich nur setzen, wenn dein Treiber es Programmen erlaubt, sonst bitte in der NVIDIA-Systemsteuerung.") + " " + battlEye,
                    NotApplicableReason = s => s.Nvidia.AvailableValues(UltraLowLatency).Contains("1") ? null
                        : Tr("Your driver does not allow programs to use \"Ultra\". Please set it in the NVIDIA Control Panel.", "Dein Treiber erlaubt Programmen „Ultra“ nicht. Bitte in der NVIDIA-Systemsteuerung einstellen."),
                    Actions = [NvidiaSettingAction.Dword(PreRendered, 1), NvidiaSettingAction.Dword(UltraLowLatency, 1)],
                },
            ],
        };

        yield return Setting("N7", Tr("Texture filtering quality: \"High performance\"", "Texturfilterung „Hohe Leistung“"), Rating.Recommended,
            Tr("Filters textures more coarsely to reduce the load. The gain is usually small, and textures can look slightly blurrier.", "Filtert Texturen gröber, um Leistung zu sparen. Der Gewinn ist meist klein, Texturen können etwas unschärfer wirken."), null, 0x00CE2691, 0x14);

        var (gpuNames, openGlProblem) = problem is null ? TryRead(() => system.Nvidia.AvailableValues(OpenGlGpu)) : ([], problem);
        var openGl = gpuNames.Where(v => v.Length > 0 && !v.Equals("autoselect", StringComparison.OrdinalIgnoreCase)).Distinct().ToList();
        // Bei mehreren Karten muss ein Mensch wählen, welche die richtige ist. Bei nur einer kann die Festlegung nicht schaden.
        var openGlRating = openGl.Count > 1 ? Rating.Optional : Rating.Recommended;
        yield return new Tweak
        {
            Id = "N1", Title = Tr("Choose the OpenGL graphics card", "OpenGL-Grafikkarte festlegen"), Category = TweakCategory.Graphics, Scope = TweakScope.Nvidia, Rating = openGlRating, Effect = EffectTiming.GameRestart,
            PossibleGain = openGl.Count > 1 ? null : Tr("OpenGL games are sure to run on the Nvidia card and not on slower processor graphics.", "OpenGL-Spiele laufen sicher auf der Nvidia-Karte und nicht auf der langsameren Prozessorgrafik."),
            Description = Tr("Choose which card OpenGL programs use.", "Legt fest, welche Karte OpenGL-Programme benutzen."),
            Warning = Tr("If you have only one graphics card, no difference is expected. This can help if you have multiple cards.", "Mit nur einer Grafikkarte ist kein Unterschied zu erwarten. Kann bei mehreren Karten helfen."),
            SourceUrl = NvidiaIds, UntestedNote = NvidiaUntested,
            NotApplicableReason = _ => openGlProblem ?? (openGl.Count == 0 ? Tr("Your driver does not list any cards to choose.", "Dein Treiber nennt hier keine Karte zur Auswahl.") : null),
            Options = openGl.Select((v, i) => new TweakOption
            {
                Id = v, Label = openGl.Count == 1 ? card!.Name : Tr($"Card {i + 1}", $"Karte {i + 1}"), Rating = openGlRating,
                Warning = Tr("If you have only one graphics card, no difference is expected. This can help if you have multiple cards.", "Mit nur einer Grafikkarte ist kein Unterschied zu erwarten. Kann bei mehreren Karten helfen."),
                Actions = [new NvidiaSettingAction(OpenGlGpu, v, isText: true)],
            }).ToList(),
        };

        yield return Setting("N4", Tr("Turn off antialiasing gamma correction", "Antialiasing-Gammakorrektur aus"), Rating.Optional, Tr("Smooths edges without brightness compensation.", "Glättet Kanten ohne Helligkeitsausgleich."),
            Tr("Only changes how smoothed edges look. According to the video it neither costs nor gains FPS.", "Ändert nur, wie geglättete Kanten aussehen. Kostet und bringt laut Video keine FPS."), 0x107D639D, 0);
        yield return Setting("N6", Tr("Power management: \"Prefer maximum performance\"", "Energieverwaltung „Maximale Leistung“"), info.IsLaptop ? Rating.NotRecommended : Rating.Recommended, Tr("The graphics card lowers its clock speed less often.", "Die Grafikkarte taktet weniger herunter."),
            info.IsLaptop ? Tr("Not recommended on laptops: higher power use and more heat. The video also advises against this.", "Auf Laptops nicht empfohlen: höherer Verbrauch und mehr Wärme. Auch das Video rät hier davon ab.")
                : Tr("Keeps the graphics clock high. A 2019 test found almost no FPS gain, but 33 to 42 watts more power use at idle. The video reports smoother frame pacing.", "Hält den Grafiktakt hoch. Ein Test von 2019 fand kaum mehr FPS, aber 33 bis 42 Watt mehr Verbrauch im Leerlauf. Das Video berichtet von gleichmäßigeren Bildern."),
            0x1057EB71, 1, "https://www.thefpsreview.com/2019/12/04/nvidia-geforce-driver-power-mode-settings-compared/",
            info.IsLaptop ? null : Tr("The clock speed does not drop in calm scenes and is there at once when things get busy.", "Der Takt fällt in ruhigen Szenen nicht ab und ist sofort da, wenn es hektisch wird."));
        yield return Setting("N8", Tr("Turn on anisotropic sample optimization", "Anisotrope Abtastoptimierung an"), Rating.Recommended, Tr("Lets the driver save work when filtering textures.", "Der Treiber darf bei der Texturfilterung sparen."),
            Tr("A measurable FPS gain is not proven. With texture filtering quality set to \"High performance\", the driver probably enables it anyway.", "Ein messbarer FPS-Gewinn ist nicht belegt. Bei Texturfilterung „Hohe Leistung“ schaltet der Treiber sie vermutlich ohnehin ein."), 0x00E73211, 1,
            gain: Tr("The graphics card does less work when filtering textures.", "Die Grafikkarte arbeitet beim Filtern von Texturen weniger."));
    }

    private static IEnumerable<Tweak> Amd(ISystem system, GpuInfo? card)
    {
        const string cn = @"Software\AMD\CN", dvr = @"Software\AMD\DVR";
        var noDriver = DriverProblem(card, "AMD", null);
        var noInterface = DriverProblem(card, "AMD", system.Amd.Unavailable);
        string? NoApp(ISystem s) => noDriver ?? (s.Registry.KeyExists(RegistryRoot.User, cn) ? null : Tr("AMD Software has not been set up here.", "Die AMD-Software wurde hier noch nicht eingerichtet."));
        var umd = card?.ClassKey is { } key ? $@"{key}\UMD" : null;
        IReadOnlyList<ITweakAction> Driver(string name, params byte[] value) => umd is null ? [] : [RegistryAction.Binary(RegistryRoot.Machine, umd, name, value)];
        static RegistryAction Text(string path, string name, string value) => RegistryAction.Text(RegistryRoot.User, path, name, value);

        Tweak Make(string id, string title, string description, string warning, IReadOnlyList<ITweakAction> actions, Func<ISystem, string?> reason,
            bool verifiable = false, string source = AmdHelp, TweakFlags flags = TweakFlags.None, string? gain = null) => new()
        {
            Id = id, Title = title, Category = TweakCategory.Graphics, Scope = TweakScope.Amd, Rating = gain is null ? Rating.Optional : Rating.Recommended, PossibleGain = gain, Flags = flags, Effect = EffectTiming.GameRestart,
            Description = description, Warning = warning, SourceUrl = source, UntestedNote = AmdUntested, VerificationNote = verifiable ? null : Tr("Saved. Whether the driver really uses the value can't be checked.", "Gespeichert. Ob der Treiber den Wert auch nutzt, lässt sich nicht prüfen."),
            NotApplicableReason = reason, Actions = actions,
        };

        yield return Make("B9", Tr("Turn on Radeon Anti-Lag", "Radeon Anti-Lag an"), Tr("Shortens the queue between the processor and graphics card.", "Verkürzt die Warteschlange zwischen Prozessor und Grafikkarte."),
            Tr("Reduces input lag when the graphics card is the bottleneck. Turns off Radeon Chill automatically. Only standard Radeon Anti-Lag is set, not the earlier Anti-Lag+, which led to bans in Counter-Strike 2 in 2023.", "Senkt den Input-Lag, wenn die Grafikkarte der Engpass ist. Schaltet Radeon Chill automatisch ab. Gesetzt wird nur das normale Anti-Lag, nicht das frühere Anti-Lag+, das 2023 in Counter-Strike 2 zu Sperren führte."),
            [new AmdAntiLagAction()], s => noInterface ?? (s.Amd.AntiLag is null ? Tr("Your card does not support Radeon Anti-Lag.", "Deine Karte unterstützt Anti-Lag nicht.") : null), true,
            "https://www.amd.com/en/products/software/adrenalin/radeon-software-anti-lag.html", TweakFlags.AntiCheat);
        yield return Make("R1", Tr("Turn off AMD Software overlay, ads and animations", "Overlay, Werbung und Animationen der AMD-Software aus"), Tr("Turns off extra features in AMD Software.", "Schaltet Extras der AMD-Software ab."), Tr("Less disruptive while you play. An FPS gain is not proven.", "Stört weniger beim Spielen. Mehr FPS sind nicht belegt."),
            [Text(dvr, "ShowRSOverlay", "false"), Text(cn, "AllowWebContent", "false"), Text(cn, "AnimationEffect", "false"), Text(cn, "SystemTray", "false"), Text(cn, "CN_Hide_Toast_Notification", "true")], NoApp,
            gain: Tr("No overlay is drawn over the game, and less runs in the background.", "Über dem Spiel wird kein Overlay gezeichnet, und im Hintergrund läuft weniger."));
        yield return Make("R2", Tr("Turn off AMD keyboard shortcuts", "AMD-Tastenkürzel aus"), Tr("Alt+R and other AMD Software shortcuts no longer respond.", "Alt+R und andere Kürzel der AMD-Software reagieren nicht mehr."), Tr("Prevents pressing shortcuts by accident. Alt+R and the like no longer work.", "Verhindert versehentliche Tastenkürzel. Alt+R und Ähnliches geht dann nicht mehr."),
            [RegistryAction.Dword(RegistryRoot.User, dvr, "HotkeysDisabled", 1)], NoApp);
        yield return Make("R3", Tr("Texture filtering quality: \"Performance\"", "Texturfilterung „Leistung“"), Tr("Filters textures more coarsely.", "Filtert Texturen gröber."), Tr("Filters textures more coarsely to reduce the load. The gain is probably small; AMD says \"Standard\" is the best compromise.", "Filtert Texturen gröber, um Leistung zu sparen. Der Gewinn ist vermutlich klein; AMD nennt „Standard“ den besten Kompromiss."),
            Driver("TFQ", 0x32, 0x00), _ => noDriver,
            gain: Tr("The graphics card does less work when filtering textures.", "Die Grafikkarte arbeitet beim Filtern von Texturen weniger."));
        yield return Make("R5", Tr("Turn off tessellation", "Tessellation aus"), Tr("The driver omits additional geometry details.", "Der Treiber lässt zusätzliche Geometriedetails weg."),
            Tr("Removes additional geometry details. In an older game, this gave up to 26% more FPS on older cards. Surfaces can look flatter, and there are no measurements for new games.", "Entfernt zusätzliche Geometriedetails. In einem älteren Spiel brachte das auf älteren Karten bis zu 26 % mehr FPS. Oberflächen können flacher aussehen, für neue Spiele fehlen Messungen."),
            [new AmdTessellationAction(2, 1)], s => noInterface ?? (s.Amd.Tessellation is null ? Tr("Your card does not support this.", "Deine Karte unterstützt das nicht.") : null), true,
            gain: Tr("The graphics card has fewer geometry details to calculate.", "Die Grafikkarte muss weniger Geometriedetails berechnen."));
    }
}
