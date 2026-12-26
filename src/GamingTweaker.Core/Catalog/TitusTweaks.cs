using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using static GamingTweaker.Core.Catalog.Common;

namespace GamingTweaker.Core.Catalog;

/// <summary>Sechs Tweaks aus den Videos, die es im aktuellen Chris Titus Tool nicht mehr gibt (Abschnitt 2 der Tweak-Liste).</summary>
internal static class TitusTweaks
{
    private static readonly Guid SleepGroup = new("238c9fa8-0aad-41ed-83f4-97be242c8f20"), StandbyAfter = new("29f6c1db-86da-48c5-9fdb-f2b67b1f44da");
    private static readonly Guid DisplayGroup = new("7516b95f-f776-4464-8c53-06167f40cc99"), DisplayOffAfter = new("3c0bc021-c8a8-4e07-a973-6b14cbcb2b7e");

    private static Func<ISystem, string?> NeedsOneService(string reason, params string[] names) => s => names.All(n => s.Services.Get(n) is null) ? reason : null;

    public static IEnumerable<Tweak> All(SystemInfo info)
    {
        yield return new Tweak
        {
            Id = "W7", Title = Tr("Turn off GameDVR", "GameDVR aus"), Category = TweakCategory.Graphics, Rating = info.IsDualCcdX3D ? Rating.NotRecommended : Rating.Recommended, Effect = EffectTiming.GameRestart,
            PossibleGain = info.IsDualCcdX3D ? null : Tr("Windows no longer keeps its recording ready while you play.", "Windows hält seine Aufnahmefunktion beim Spielen nicht mehr bereit."),
            Description = Tr("Completely turns off Windows game recording.", "Schaltet die Spielaufnahme von Windows komplett ab."),
            Warning = Tr("Turns off Windows game recording completely. Game Mode stays on. Leave this unticked if you record clips with Win+G.", "Schaltet die Spielaufnahme von Windows komplett ab. Der Spielmodus bleibt an. Wer Clips mit Win+G aufnimmt, lässt das aus.")
                + (info.IsDualCcdX3D ? Tr(" On your CPU, Windows uses the Xbox Game Bar to put games on the right cores. It is not clear whether turning this off interferes with that.", " Bei deiner CPU verteilt Windows Spiele mit Hilfe der Xbox Game Bar auf die richtigen Kerne. Ob das Abschalten dabei stört, ist nicht geklärt.") : ""),
            Actions =
            [
                Machine(@"SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", 0, absent: 1),
                User(@"System\GameConfigStore", "GameDVR_Enabled", 0, absent: 1, elsewhere: RecordingForbidden),
                User($@"{CV}\GameDVR", "AppCaptureEnabled", 0, absent: 1, elsewhere: RecordingForbidden),
            ],
        };
        yield return new Tweak
        {
            Id = "W15", Title = Tr("Reduce Adobe services", "Adobe-Dienste reduzieren"), Category = TweakCategory.Performance, Rating = Rating.Recommended,
            PossibleGain = Tr("Fewer programs run in the background, and no Adobe update starts in the middle of a game.", "Im Hintergrund läuft weniger, und kein Adobe-Update startet mitten im Spiel."),
            Description = Tr("Sets two Adobe update services to \"Manual\".", "Stellt zwei Adobe-Aktualisierungsdienste auf „Manuell“."),
            Warning = Tr("Adobe update services no longer start automatically. Acrobat security updates can then arrive later.", "Adobe-Aktualisierungsdienste starten nicht mehr von selbst. Sicherheitsupdates für Acrobat können dann später kommen."),
            SourceUrl = "https://www.adobe.com/devnet-docs/acrobatetk/tools/PrefRef/Windows/Updater-Win.html",
            NotApplicableReason = NeedsOneService(Tr("No Adobe services found.", "Keine Adobe-Dienste gefunden."), "AdobeUpdateService", "AdobeARMservice"),
            Actions = [new ServiceStartAction("AdobeUpdateService", ServiceStart.Manual), new ServiceStartAction("AdobeARMservice", ServiceStart.Manual)],
        };
        yield return new Tweak
        {
            Id = "W19", Title = Tr("Terminal starts with PowerShell 7", "Terminal startet mit PowerShell 7"), Category = TweakCategory.Windows, Rating = Rating.Optional,
            Description = Tr("Changes the default profile in Windows Terminal.", "Stellt das Standardprofil im Windows Terminal um."),
            Warning = Tr("Just a matter of convenience, with no effect on games.", "Reine Komfortfrage, kein Einfluss auf Spiele."),
            NotApplicableReason = s =>
                !s.Files.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"PowerShell\7\pwsh.exe")) ? Tr("PowerShell 7 is not installed.", "PowerShell 7 ist nicht installiert.")
                : !s.Files.Exists(TerminalDefaultProfileAction.SettingsPath(s)) ? Tr("Windows Terminal has never been opened.", "Das Windows Terminal wurde noch nie gestartet.") : null,
            Actions = [new TerminalDefaultProfileAction()],
        };
        yield return new Tweak
        {
            Id = "W20", Title = Tr("Block Edge", "Edge sperren"), Category = TweakCategory.Windows, Rating = Rating.NotRecommended, Effect = EffectTiming.SignOut,
            Description = Tr("Prevents Microsoft Edge from starting through File Explorer.", "Verhindert den Start von Microsoft Edge über den Windows-Explorer."),
            Warning = Tr("Only blocks starting Edge through File Explorer. Edge remains installed and can still be started by other programs. In the EU you can simply uninstall Edge instead.", "Blockiert nur den Start über den Windows-Explorer. Edge bleibt installiert und kann von anderen Programmen weiter gestartet werden. In der EU lässt sich Edge stattdessen normal deinstallieren."),
            UntestedNote = EffectNotChecked,
            SourceUrl = "https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-shellcommandpromptregedittools",
            Actions = [new DisallowRunAction("msedge.exe")],
        };
        yield return new Tweak
        {
            Id = "W27", Title = Tr("Turn off Intel remote management service (LMS)", "Intel-Fernwartungsdienst (LMS) aus"), Category = TweakCategory.Performance, Rating = Rating.Recommended,
            PossibleGain = Tr("One less service runs in the background.", "Im Hintergrund läuft ein Dienst weniger."),
            Description = Tr("Stops and disables the Intel remote management service.", "Beendet und deaktiviert den Intel-Dienst für Fernwartung."),
            Warning = Tr("Turns off the Intel remote management service, which home users normally do not need. Do not use this on business PCs.", "Schaltet den Intel-Dienst für Fernwartung ab, den Privatnutzer normalerweise nicht brauchen. Nicht auf Firmen-PCs verwenden."),
            SourceUrl = "https://cdrdv2-public.intel.com/841935/intc-sa-00075_mitigation_guide-r1.2.pdf",
            UntestedNote = NotTriedYet,
            NotApplicableReason = s => s.Services.Get("LMS") is not { } lms ? Tr("The service is not installed here.", "Der Dienst ist hier nicht installiert.")
                : lms.Company?.Contains("Intel", StringComparison.OrdinalIgnoreCase) == true ? null : Tr("The service \"LMS\" found here is not from Intel.", "Der gefundene Dienst „LMS“ stammt nicht von Intel."),
            Actions = [new ServiceStartAction("LMS", ServiceStart.Disabled)],
        };
        yield return new Tweak
        {
            Id = "W35", Title = Tr("Hibernation as default (laptop)", "Ruhezustand als Standard (Laptop)"), Category = TweakCategory.Performance, Rating = Rating.Optional,
            Description = Tr("Turns on hibernation and changes the display and sleep times.", "Schaltet den Ruhezustand ein und ändert die Zeiten für Bildschirm und Standby."),
            Warning = Tr("Can save battery while the laptop is closed. Turns on hibernation and changes the times: display off after 1 minute on battery and 10 minutes on AC power, sleep after 60 minutes. It does not increase FPS.", "Kann Akku sparen, wenn der Laptop zugeklappt liegt. Schaltet den Ruhezustand ein und ändert die Zeiten: Bildschirm aus nach 1 Minute im Akkubetrieb und 10 Minuten am Netz, Standby nach 60 Minuten. Bringt keine FPS."),
            UntestedNote = NotTriedYet,
            NotApplicableReason = _ => info.IsLaptop ? null : Tr("Only for laptops.", "Nur für Laptops."),
            Actions =
            [
                new HibernateOnAction(),
                new PowerTimeoutAction("standby", false, SleepGroup, StandbyAfter, 60 * 60),
                new PowerTimeoutAction("standby", true, SleepGroup, StandbyAfter, 60 * 60),
                new PowerTimeoutAction("monitor", false, DisplayGroup, DisplayOffAfter, 10 * 60),
                new PowerTimeoutAction("monitor", true, DisplayGroup, DisplayOffAfter, 60),
            ],
        };
    }
}
