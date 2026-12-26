using GamingTweaker.Core.Actions;
using GamingTweaker.Core.Hardware;
using GamingTweaker.Core.Model;
using GamingTweaker.Core.Platform;
using static GamingTweaker.Core.Catalog.Common;

namespace GamingTweaker.Core.Catalog;

/// <summary>
/// Windows-Einstellungen aus Abschnitt 1 der Tweak-Liste. Was bei einem fehlenden Wert gilt (absent), ist auf frisch installiertem
/// Windows 11 24H2 abgelesen: Dort fehlt der Wert, und die Windows-Einstellungen zeigen diesen Zustand an.
/// </summary>
internal static class WindowsTweaks
{
    private const string UpdateSettings = @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings";
    private const string CommonSettings = "https://learn.microsoft.com/en-us/windows/apps/develop/settings/settings-common";
    private const string PrivacyDoc = "https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services";

    private const string Telemetry = @"SOFTWARE\Policies\Microsoft\Windows\DataCollection";

    private const string Delivery = @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization";

    private static Func<ISystem, bool?> Policy(RegistryRoot root, string path, string name) => s => s.Registry.Get(root, path, name)?.Value is 1;

    /// <summary>
    /// Die Windows-Einstellungen speichern die Wahl beim Konto des Dienstes, nicht als Richtlinie. Eine Richtlinie hat Vorrang.
    /// Lesen lässt sich das nur mit Adminrechten.
    /// </summary>
    private static bool? NoSharingBySetting(ISystem s)
    {
        if (s.Registry.Get(RegistryRoot.Machine, Delivery, "DODownloadMode") is not null) return false;
        try { return s.Registry.Get(RegistryRoot.NetworkService, $@"{CV}\DeliveryOptimization\Settings", "DownloadMode")?.Value is 0; }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>Ohne Richtlinie gilt, was in den Windows-Einstellungen unter „Diagnosedaten“ gewählt ist.</summary>
    private static bool? OnlyRequiredData(ISystem s) => s.Registry.Get(RegistryRoot.Machine, Telemetry, "AllowTelemetry") is null
        && s.Registry.Get(RegistryRoot.Machine, $@"{CV}\Policies\DataCollection", "AllowTelemetry")?.Value is int and <= 1;

    public static IEnumerable<Tweak> All()
    {
        yield return new Tweak
        {
            Id = "A2", Title = Tr("Turn on Game Mode", "Spielmodus an"), Category = TweakCategory.Windows, Rating = Rating.Recommended, Effect = EffectTiming.GameRestart,
            Description = Tr("Games get priority over background tasks. Usually already on by default.", "Spiele bekommen Vorrang vor Hintergrundaufgaben. Meist schon ab Werk an."),
            Actions = [User(@"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1, absent: 1)],
        };
        yield return new Tweak
        {
            Id = "A9", Title = Tr("Turn off notifications", "Benachrichtigungen aus"), Category = TweakCategory.Windows, Rating = Rating.Recommended, Effect = EffectTiming.SignOut,
            Description = Tr("No pop-ups while you play. You also miss messages from other programs.", "Keine Einblendungen beim Spielen. Du verpasst dann auch Meldungen von anderen Programmen."),
            UntestedNote = EffectNotChecked, SourceUrl = CommonSettings,
            Actions = [User($@"{CV}\PushNotifications", "ToastEnabled", 0, absent: 1,
                elsewhere: Policy(RegistryRoot.User, $@"Software\Policies\Microsoft\Windows\CurrentVersion\PushNotifications", "NoToastApplicationNotification"))],
        };
        yield return new Tweak
        {
            Id = "A9b", Title = Tr("Turn on \"Do not disturb\"", "„Nicht stören“ einschalten"), Category = TweakCategory.Windows, Rating = Rating.Optional,
            Description = Tr("Opens the Windows notifications setting.", "Öffnet die Windows-Einstellung für Benachrichtigungen."),
            Warning = Tr("There is no known reliable value that an app can set for \"Do not disturb\". That is why only the setting opens.", "Für „Nicht stören“ ist kein verlässlicher Wert bekannt, den ein Programm setzen kann. Deshalb öffnet sich nur die Einstellung."),
            SettingsUri = "ms-settings:notifications",
        };
        yield return new Tweak
        {
            Id = "A10", Title = Tr("Turn off Bluetooth", "Bluetooth aus"), Category = TweakCategory.Windows, Rating = Rating.Optional,
            UntestedNote = NotTriedYet,
            Description = Tr("Turns off the Bluetooth radio.", "Schaltet das Bluetooth-Funkmodul ab."),
            Warning = Tr("Bluetooth mice, keyboards, controllers and headsets stop working. May reduce interference when you play over 2.4 GHz Wi-Fi. Higher FPS are not proven.", "Bluetooth-Maus, -Tastatur, -Controller und -Kopfhörer funktionieren dann nicht mehr. Kann Störungen verringern, wenn du über 2,4-GHz-WLAN spielst. Mehr FPS sind nicht belegt."),
            SourceUrl = "https://www.intel.com/content/www/us/en/support/articles/000005821/network-and-i-o/wireless.html",
            NotApplicableReason = s => s.Bluetooth.IsOn is null ? Tr("No Bluetooth found.", "Kein Bluetooth gefunden.") : null,
            ExtraConfirmation = s => s.Bluetooth.HasInputDevices ? Tr("Your mouse or keyboard uses Bluetooth. It stops working as soon as you turn Bluetooth off.", "Deine Maus oder Tastatur läuft über Bluetooth. Sie funktioniert nach dem Abschalten sofort nicht mehr.") : null,
            Actions = [new BluetoothOffAction()],
        };
        yield return new Tweak
        {
            Id = "A11", Title = Tr("Turn off Dynamic Lighting", "Dynamische Beleuchtung aus"), Category = TweakCategory.Windows, Rating = Rating.Recommended,
            PossibleGain = Tr("Windows no longer has to control the lighting in the background.", "Windows muss die Beleuchtung nicht mehr im Hintergrund steuern."),
            Description = Tr("Windows no longer controls your RGB lighting.", "Windows steuert deine RGB-Beleuchtung nicht mehr."),
            Warning = Tr("Windows no longer controls your RGB lighting. May prevent conflicts with RGB software. Higher FPS are not proven.", "Windows steuert deine RGB-Beleuchtung nicht mehr. Kann Konflikte mit RGB-Software vermeiden, mehr FPS sind nicht belegt."),
            SourceUrl = "https://support.microsoft.com/windows/hardware/input-devices/control-dynamic-lighting-devices-in-windows",
            Actions = [User(@"Software\Microsoft\Lighting", "AmbientLightingEnabled", 0, absent: 1)],
        };
        yield return new Tweak
        {
            Id = "A16a", Title = Tr("Turn off updates for other Microsoft products", "Updates für andere Microsoft-Produkte aus"), Category = TweakCategory.Windows, Rating = Rating.NotRecommended,
            Description = Tr("Windows Update no longer includes Office updates.", "Windows Update liefert keine Office-Updates mehr mit."),
            Warning = Tr("Windows Update then no longer includes updates for Office and other Microsoft programs. It does not help with games.", "Windows Update liefert dann keine Updates für Office und andere Microsoft-Programme mit. Für Spiele bringt das nichts."),
            UntestedNote = EffectNotChecked,
            Actions = [Machine(UpdateSettings, "AllowMUUpdateService", 0, absent: 0), new MicrosoftUpdateOffAction()],
        };
        yield return new Tweak
        {
            Id = "A16b", Title = Tr("Turn off \"Get me up to date\"", "„Auf den neuesten Stand bringen“ aus"), Category = TweakCategory.Windows, Rating = Rating.Recommended,
            Description = Tr("Prevents the PC from restarting on its own shortly after an update is installed. Security updates still arrive.", "Verhindert, dass der PC kurz nach einer Update-Installation von selbst neu startet. Sicherheitsupdates kommen weiter."),
            Actions = [Machine(UpdateSettings, "IsExpedited", 0, absent: 0)],
        };
        yield return new Tweak
        {
            Id = "A16c", Title = Tr("Turn off updates over metered connections", "Updates über getaktete Verbindungen aus"), Category = TweakCategory.Network, Rating = Rating.Recommended,
            Description = Tr("No automatic update downloads over phone hotspots.", "Keine automatischen Update-Downloads über Handy-Hotspots."),
            Actions = [Machine(UpdateSettings, "AllowAutoWindowsUpdateDownloadOverMeteredNetwork", 0, absent: 0)],
        };
        yield return new Tweak
        {
            Id = "A16d", Title = Tr("Turn off restart notifications from Windows Update", "Neustart-Hinweis von Windows Update aus"), Category = TweakCategory.Windows, Rating = Rating.Optional,
            Description = Tr("Windows no longer reports that an update is waiting for a restart.", "Windows meldet nicht mehr, dass ein Update auf einen Neustart wartet."),
            Warning = Tr("You are more likely to miss that an update still needs a restart.", "Du übersiehst leichter, dass ein Update noch einen Neustart braucht."),
            UntestedNote = EffectNotChecked,
            Actions = [Machine(UpdateSettings, "RestartNotificationsAllowed2", 0, absent: 0)],
        };
        yield return new Tweak
        {
            Id = "B1", Title = Tr("Turn off background recording", "Hintergrundaufnahme aus"), Category = TweakCategory.Graphics, Rating = Rating.Recommended, Effect = EffectTiming.GameRestart,
            Description = Tr("Windows no longer records continuously in the background. Manual clip recording still works.", "Windows nimmt nicht mehr dauerhaft im Hintergrund auf. Clips von Hand gehen weiter."),
            Actions = [User($@"{CV}\GameDVR", "HistoricalCaptureEnabled", 0, absent: 0, elsewhere: RecordingForbidden)],
        };
        yield return new Tweak
        {
            Id = "B3", Title = Tr("Turn off mouse acceleration", "Mausbeschleunigung aus"), Category = TweakCategory.Windows, Rating = Rating.Recommended,
            Description = Tr("Same hand movement, same cursor movement. Many games ignore this setting anyway.", "Gleiche Handbewegung, gleicher Weg. Viele Spiele ignorieren diese Einstellung ohnehin."),
            NotApplicableReason = NeedsSameAccount,
            Actions = [new MouseAccelerationOffAction()],
        };

        yield return new Tweak
        {
            Id = "A12", Title = Tr("Turn off \"Share across devices\"", "Geräteübergreifend teilen aus"), Category = TweakCategory.Privacy, Rating = Rating.Optional, Effect = EffectTiming.SignOut,
            Description = Tr("Apps no longer share anything with your other devices.", "Apps tauschen nichts mehr mit deinen anderen Geräten aus."),
            Warning = Tr("Apps no longer share anything with your other devices. Good for privacy, but higher FPS are not proven.", "Apps tauschen nichts mehr mit deinen anderen Geräten aus. Gut für die Privatsphäre, mehr FPS sind nicht belegt."),
            UntestedNote = EffectNotChecked,
            Actions = [User($@"{CV}\CDP", "RomeSdkChannelUserAuthzPolicy", 0, absent: 1), User($@"{CV}\CDP", "CdpSessionUserAuthzPolicy", 0, absent: 1)],
        };
        yield return new Tweak
        {
            Id = "A14", Title = Tr("Turn off data collection switches", "Datenschutz-Schalter aus"), Category = TweakCategory.Privacy, Rating = Rating.Recommended, Effect = EffectTiming.SignOut,
            Description = Tr("Less data collection by Windows. Does not increase FPS. Online speech recognition no longer works. \"Optional diagnostic data\" is locked in Settings.", "Weniger Datensammlung durch Windows. Bringt keine FPS. Online-Diktat funktioniert dann nicht mehr. „Optionale Diagnosedaten“ sind in den Einstellungen gesperrt."),
            SourceUrl = PrivacyDoc,
            Actions =
            [
                User($@"{CV}\AdvertisingInfo", "Enabled", 0, absent: 1, elsewhere: Policy(RegistryRoot.Machine, @"SOFTWARE\Policies\Microsoft\Windows\AdvertisingInfo", "DisabledByGroupPolicy")),
                User(@"Control Panel\International\User Profile", "HttpAcceptLanguageOptOut", 1, absent: 0),
                User($@"{CV}\Explorer\Advanced", "Start_TrackProgs", 0, absent: 1),
                User($@"{CV}\ContentDeliveryManager", "SubscribedContent-338393Enabled", 0, absent: 1),
                User($@"{CV}\ContentDeliveryManager", "SubscribedContent-353694Enabled", 0, absent: 1),
                User($@"{CV}\ContentDeliveryManager", "SubscribedContent-353696Enabled", 0, absent: 1),
                // Fehlt dieser Wert, hängt der Zustand davon ab, was beim Einrichten von Windows gewählt wurde.
                User(@"Software\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy", "HasAccepted", 0),
                User(@"Software\Microsoft\InputPersonalization", "RestrictImplicitInkCollection", 1, absent: 0),
                User(@"Software\Microsoft\InputPersonalization", "RestrictImplicitTextCollection", 1, absent: 0),
                User(@"Software\Microsoft\InputPersonalization\TrainedDataStore", "HarvestContacts", 0),
                User(@"Software\Microsoft\Personalization\Settings", "AcceptedPrivacyPolicy", 0),
                User($@"{CV}\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0, absent: 1,
                    elsewhere: Policy(RegistryRoot.User, @"Software\Policies\Microsoft\Windows\CloudContent", "DisableTailoredExperiencesWithDiagnosticData")),
                User(@"Software\Microsoft\Input\TIPC", "Enabled", 0, absent: 1),
                User(@"Software\Microsoft\Siuf\Rules", "NumberOfSIUFInPeriod", 0, absent: 1, elsewhere: Policy(RegistryRoot.Machine, Telemetry, "DoNotShowFeedbackNotifications")),
                Machine(Telemetry, "AllowTelemetry", 1, absent: 3, same: v => v <= 1, elsewhere: OnlyRequiredData),
            ],
        };
        yield return new Tweak
        {
            Id = "A15a", Title = Tr("Turn off cloud search, search history and search highlights", "Cloud-Suche, Suchverlauf und Such-Highlights aus"), Category = TweakCategory.Privacy, Rating = Rating.Optional,
            Description = Tr("Windows Search no longer queries your online accounts and remembers nothing.", "Die Windows-Suche fragt keine Online-Konten mehr ab und merkt sich nichts."),
            Warning = Tr("Good for privacy, no proven effect on FPS.", "Gut für die Privatsphäre, ohne belegten Einfluss auf FPS."),
            UntestedNote = EffectNotChecked,
            Actions = new[] { "IsDynamicSearchBoxEnabled", "IsDeviceSearchHistoryEnabled", "IsMSACloudSearchEnabled", "IsAADCloudSearchEnabled" }
                .Select(n => (ITweakAction)User($@"{CV}\SearchSettings", n, 0, absent: 1)).ToList(),
        };
        yield return new Tweak
        {
            Id = "A15b", Title = Tr("Turn on enhanced file search", "Erweiterte Dateisuche an"), Category = TweakCategory.Windows, Rating = Rating.Optional,
            Description = Tr("Opens the Windows search setting.", "Öffnet die Windows-Einstellung für die Suche."),
            Warning = Tr("Searches the entire PC. It does not help with gaming and initially uses processing time; according to Microsoft, it pauses under high load. Windows does not let apps reliably change this, so only the setting opens.", "Durchsucht den ganzen PC. Bringt beim Spielen nichts und kostet zunächst Rechenzeit; laut Microsoft pausiert das aber bei hoher Last. Windows lässt Programme das nicht zuverlässig umstellen, deshalb öffnet sich die Einstellung."),
            SourceUrl = "https://learn.microsoft.com/en-us/troubleshoot/windows-client/shell-experience/windows-search-performance-issues",
            SettingsUri = "ms-settings:search",
        };
        yield return new Tweak
        {
            Id = "A17", Title = Tr("Turn off updates from other devices", "Updates von anderen Geräten aus"), Category = TweakCategory.Network, Rating = Rating.Recommended,
            Description = Tr("Your PC no longer uploads updates for other devices. By default, this only happens on the home network, so the effect is small.", "Dein PC lädt keine Updates mehr für andere Geräte hoch. Ab Werk passiert das nur im Heimnetz, der Effekt ist also klein."),
            SourceUrl = "https://learn.microsoft.com/en-us/windows/deployment/do/waas-delivery-optimization-reference",
            // 99 und 100 verteilen nach Microsofts Beschreibung ebenfalls nichts an andere PCs.
            Actions = [Machine(Delivery, "DODownloadMode", 0, absent: 1, same: v => v is 99 or 100, elsewhere: NoSharingBySetting)],
        };
    }
}
