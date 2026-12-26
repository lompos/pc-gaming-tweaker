# Tweak-Liste

[English](../tweak-list.md) | **Deutsch**

Alle Tweaks aus Version 1.1.0 mit Einstufung, Begründung, genauen Werten und Quellen. Einen kurzen Überblick gibt die [README](README.md).

**V1** = [Fortnite Optimization Guide](https://www.youtube.com/watch?v=CjHvpGGmRp8) · **V2** = [Windows 11 For Gaming](https://www.youtube.com/watch?v=Ntkc6PeImhU) · **Eigene** = eigene Recherche

## Einstufung

| Stufe | Bedeutung | Ausgewählt von |
|---|---|---|
| ✅ **Empfohlen** | sinnvoll, oder könnte die Leistung steigern | allen drei Knöpfen |
| ⚠ **Optional** | Geschmackssache oder für einen besonderen Zweck, kein Gewinn in Spielen zu erwarten | „Empfohlen + Optional“ und „Alle“ |
| ⛔ **Nicht empfohlen** | klarer Nachteil oder ohne Wirkung | nur „Alle“ |

Was 🎮 trägt, wählt nur „Alle“ aus, egal wie es eingestuft ist.

🔒 senkt die Sicherheit · 🎮 kann Anti-Cheat betreffen · 🧪 noch nicht auf echter Hardware oder in der Wirkung getestet, im Programm als „ungetestet" gekennzeichnet und beim Öffnen nicht angehakt

Die Texte in Anführungszeichen erscheinen im Programm.

---

## 1. Allgemein (beide Modi)

### ✅ Empfohlen

| ID | Tweak | Quelle | Text im Programm |
|---|---|---|---|
| A2 | Spielmodus an | V1 8:46, V2 1:04 | „Spiele bekommen Vorrang vor Hintergrundaufgaben. Meist schon ab Werk an." |
| A3 | Optimierungen für Fenstermodus an 🧪 | V1 9:01, V2 1:20 | „Ältere DirectX-Spiele nutzen im randlosen Fenster die schnellere Bildausgabe. Weniger Input-Lag." |
| A4 | HAGS an 🧪 | V1 9:24, V2 1:35 | „Die Grafikkarte plant ihre Aufgaben teilweise selbst. Nötig für DLSS Frame Generation. Bei manchen PCs kann es Ruckler verursachen, dann wieder ausschalten." |
| A9 | Benachrichtigungen aus 🧪 | V2 10:11 | „Keine Einblendungen beim Spielen. Du verpasst dann auch Meldungen von anderen Programmen." |
| A14 | Datenschutz-Schalter aus | V2 11:22 | „Weniger Datensammlung durch Windows. Bringt keine FPS. Online-Diktat funktioniert dann nicht mehr. ‚Optionale Diagnosedaten' sind in den Einstellungen gesperrt." |
| A16b | „Auf den neuesten Stand bringen" aus | V2 12:00 | „Verhindert, dass der PC kurz nach einer Update-Installation von selbst neu startet. Sicherheitsupdates kommen weiter." |
| A16c | Updates über getaktete Verbindungen aus | V2 12:00 | „Keine automatischen Update-Downloads über Handy-Hotspots." |
| A17 | Updates von anderen Geräten aus | V2 12:08 | „Dein PC lädt keine Updates mehr für andere Geräte hoch. Ab Werk passiert das nur im Heimnetz, der Effekt ist also klein." |
| B1 | Hintergrundaufnahme aus | Eigene | „Windows nimmt nicht mehr dauerhaft im Hintergrund auf. Clips von Hand gehen weiter." |
| B2 | Höchste Bildwiederholrate 🧪 | Eigene | „Windows läuft oft nur mit 60 Hz, auch wenn dein Monitor mehr kann. Wird nach 15 Sekunden zurückgesetzt, wenn du nicht bestätigst." |
| B3 | Mausbeschleunigung aus | Eigene | „Gleiche Handbewegung, gleicher Weg. Viele Spiele ignorieren diese Einstellung ohnehin." |
| B5 | Energiesparendes Ethernet aus, bei Intel I225/I226 🧪 | Eigene | „Die Netzwerkkarte schläft in kurzen Pausen nicht mehr ein. Das Netz ist beim Umstellen kurz weg." |
| B6 | Alte Timer-Tweaks zurücksetzen | Eigene | „Entfernt Reste früherer Tweaks, die laut Microsoft nur zur Fehlersuche gedacht sind." (nur wenn welche gefunden werden) |

Diese Tweaks sind empfohlen, weil sie die Leistung steigern könnten. Das ist theoretisch plausibel, aber nicht belegt. Den Grund nennt auch das Programm:

| ID | Tweak | Quelle | Text im Programm |
|---|---|---|---|
| A6 | Energieplan „Ultimative Leistung", Desktop | V1 11:52, V2 4:22 | „Hält die CPU näher am Höchsttakt. Kleine Tests zeigen meist keinen oder nur geringen Unterschied, vereinzelt gleichmäßigere Bilder. Verbraucht mehr Strom." **Warum:** „Die CPU muss nicht erst hochtakten, wenn ein Spiel plötzlich Leistung braucht." |
| A7 | Visuelle Effekte reduzieren | V1 16:50, V2 12:25 | „Reine Optik: Der Desktop wirkt flotter. Mehr FPS sind nicht belegt, auf schwacher Hardware ist ein kleiner Effekt möglich." **Warum:** „Windows muss weniger Effekte zeichnen." |
| A8 | Transparenz und Animationen aus | V2 11:04 | wie A7 **Warum:** „Windows muss weniger Effekte zeichnen." |
| A11 | Dynamische Beleuchtung aus | V2 10:43 | „Windows steuert deine RGB-Beleuchtung nicht mehr. Kann Konflikte mit RGB-Software vermeiden, mehr FPS sind nicht belegt." **Warum:** „Windows muss die Beleuchtung nicht mehr im Hintergrund steuern." |
| A18 | Games-Priorität „High" | V1 17:47, V2 13:25 | „Wirkt nur auf Programme, die sich bei Windows dafür anmelden. In einer Untersuchung mit Fortnite, Apex und CS:GO tat das kein Spiel. Schadet nach heutigem Stand nicht." **Warum:** „Spiele, die sich bei diesem Dienst anmelden, bekommen eher Rechenzeit." |
| A19 | Win32PrioritySeparation 26 | V1 18:32, V2 13:50 | „Der Wert 26 (hexadezimal) bedeutet nach Microsofts Beschreibung dasselbe wie der Standard von Windows. Mehr als den Normalzustand bringt er also nicht." **Warum:** „Hat ein früherer Tweak den Wert verstellt, bekommt das Spiel im Vordergrund seinen üblichen Vorrang zurück." |
| A20 | Netzwerkdrosselung aus | V1 19:23, V2 14:38 | „Hebt eine Bremse auf, die erst ab rund 10.000 Paketen pro Sekunde und nur bei laufender Audio- oder Videowiedergabe greift. Ein besserer Ping ist nicht belegt. Auch das Video rät, es einzeln zu testen." **Warum:** „Netzwerkpakete werden nicht mehr gebremst, wenn neben dem Spiel Musik oder ein Video läuft." |
| A21 | SystemResponsiveness 10 | V1 20:11, V2 15:24 | „Reserviert 10 statt 20 % CPU-Zeit für Hintergrundaufgaben. Betrifft nur Programme, die den Multimedia-Dienst nutzen. Kaum spürbar, aber unbedenklich." **Warum:** „Lässt mehr Rechenzeit für Spiele übrig, die diesen Dienst nutzen." |
| B5 | Energiesparendes Ethernet aus, bei allen anderen Karten 🧪 | Eigene | „Hilft, wenn deine Kabelverbindung stockt oder abbricht. Läuft sie stabil, ist kein Unterschied zu erwarten. Ein besserer Ping ist nicht belegt." Ausgegraut, wenn der Treiber die Einstellung nicht anbietet **Warum:** „Die Netzwerkkarte muss nicht erst aufwachen. Das kann kurze Verzögerungen vermeiden." |

### ⚠ Optional

| ID | Tweak | Quelle | Text im Programm |
|---|---|---|---|
| A10 | Bluetooth aus 🧪 | V2 10:28 | „Bluetooth-Maus, -Tastatur, -Controller und -Kopfhörer funktionieren dann nicht mehr. Kann Störungen verringern, wenn du über 2,4-GHz-WLAN spielst. Mehr FPS sind nicht belegt." |
| A12 | Geräteübergreifend teilen aus 🧪 | V2 10:51 | „Apps tauschen nichts mehr mit deinen anderen Geräten aus. Gut für die Privatsphäre, mehr FPS sind nicht belegt." |
| A15a | Cloud-Suche, Suchverlauf und Such-Highlights aus 🧪 | V2 11:46 | „Gut für die Privatsphäre, ohne belegten Einfluss auf FPS." |
| A15b | Erweiterte Dateisuche an (öffnet nur die Einstellung) | V2 11:46 | „Durchsucht den ganzen PC. Bringt beim Spielen nichts und kostet zunächst Rechenzeit; laut Microsoft pausiert das aber bei hoher Last. Windows lässt Programme das nicht zuverlässig umstellen, deshalb öffnet sich die Einstellung." |
| A16d | Neustart-Hinweis aus 🧪 | V2 12:00 | „Du übersiehst leichter, dass ein Update noch einen Neustart braucht." |

### ⛔ Nicht empfohlen

| ID | Tweak | Quelle | Text im Programm |
|---|---|---|---|
| A5 | Speicherintegrität aus 🔒🎮 | V1 9:48, V2 2:12 | „Bringt messbar Leistung, wenn die CPU bremst: ComputerBase maß im Schnitt rund 4 % mehr FPS, je nach Spiel −1 bis +13 %. Dafür fällt ein Schutz gegen Schadcode im Windows-Kern weg, und manche Anti-Cheats können die Funktion verlangen. Riot Vanguard läuft ohne sie zum Beispiel nur noch dauerhaft im Hintergrund statt bei Bedarf." |
| A6 | „Ultimative Leistung" auf Laptops | V1, V2 | „Für Laptops nicht empfohlen: mehr Wärme, Lüfterlärm und Akkuverbrauch. Manche Laptops bieten den Plan gar nicht an." |
| A6 | „Ultimative Leistung" bei Ryzen X3D mit zwei Chiplets (z. B. 7950X3D, 9950X3D) | V1, V2 | „Für diese CPU wird ‚Ausbalanciert' empfohlen. Laut Nutzerberichten landen Spiele sonst eher auf den Kernen ohne 3D-Cache." |
| A16a | Updates für andere Microsoft-Produkte aus 🧪 | V2 12:00 | „Windows Update liefert dann keine Updates für Office und andere Microsoft-Programme mit. Für Spiele bringt das nichts." |

**A13 Autostart** (V2 10:59): ⚠ eigene Liste deiner Autostart-Programme zum Selbstauswählen, nichts vorab angehakt. „Empfohlen“ lässt sie aus, die beiden anderen Knöpfe nehmen sie mit. Bekannte Anti-Cheat-Programme tragen 🎮 und werden nur von „Alle“ ausgewählt. Gespeichert wird das wie im Task-Manager.

**A1 Wiederherstellungspunkt** (V1 8:21, V2 0:33): feste Programmfunktion, einmal vor jedem Durchlauf.

---

## 2. Früher im Chris Titus Tech Tool, hier fest eingebaut

Diese Tweaks kamen in den Videos vor und fehlen im Tech Tool 26.12.13. Einige Originale waren fehlerhaft oder nicht umkehrbar. Dort steht eine sichere Variante, die Abweichung ist genannt.

| ID | Tweak | Stufe | Text im Programm | Abweichung vom Original |
|---|---|---|---|---|
| W7 | GameDVR aus | ✅ | „Schaltet die Spielaufnahme von Windows komplett ab. Der Spielmodus bleibt an. Wer Clips mit Win+G aufnimmt, lässt das aus." **Warum:** „Windows hält seine Aufnahmefunktion beim Spielen nicht mehr bereit." | ohne drei undokumentierte Vollbild-Werte |
| W15 | Adobe-Dienste reduzieren | ✅ | „Adobe-Aktualisierungsdienste starten nicht mehr von selbst. Sicherheitsupdates für Acrobat können dann später kommen." **Warum:** „Im Hintergrund läuft weniger, und kein Adobe-Update startet mitten im Spiel." | nur zwei Dienste auf „Manuell". Das Original benennt eine Adobe-Programmdatei um und kann Creative Cloud beschädigen |
| W19 | Terminal startet mit PowerShell 7 | ⚠ | „Reine Komfortfrage, kein Einfluss auf Spiele." | nur wenn PowerShell 7 installiert ist, sonst ausgegraut |
| W20 | Edge sperren 🧪 | ⛔ | „Blockiert nur den Start über den Windows-Explorer. Edge bleibt installiert und kann von anderen Programmen weiter gestartet werden. In der EU lässt sich Edge stattdessen normal deinstallieren." | Sperre nur für deinen Benutzer, wie von Microsoft vorgesehen |
| W27 | Intel-Fernwartungsdienst (LMS) aus 🧪 | ✅ | „Schaltet den Intel-Dienst für Fernwartung ab, den Privatnutzer normalerweise nicht brauchen. Nicht auf Firmen-PCs verwenden." **Warum:** „Im Hintergrund läuft ein Dienst weniger." | Dienst wird nur deaktiviert. Das Original löscht Dienst und Dateien unwiderruflich |
| W35 | Ruhezustand als Standard, nur Laptops (V1 11:24, V2 3:26) 🧪 | ⚠ | „Kann Akku sparen, wenn der Laptop zugeklappt liegt. Schaltet den Ruhezustand ein und ändert die Zeiten: Bildschirm aus nach 1 Minute im Akkubetrieb und 10 Minuten am Netz, Standby nach 60 Minuten. Bringt keine FPS." | stellt beim Rückgängigmachen deine vorherigen Zeiten wieder her statt fester 15 Minuten |

Alle anderen Tech-Tool-Tweaks aus den Videos wählst du über den Knopf direkt im Tool aus.

---

## 3. Nur Nvidia

| ID | Tweak | Stufe | Quelle | Text im Programm |
|---|---|---|---|---|
| N3 | V-Sync aus | ✅ | V1 14:16, V2 6:44 | „Weniger Input-Lag, dafür kann das Bild zerreißen (Tearing). Wer G-SYNC nutzt, lässt V-Sync im Treiber laut NVIDIA besser an." |
| N5 | Low Latency Mode 🎮, **Auswahl:** „Ein" (✅) oder „Ultra" (⚠) | ✅ | V1 14:31, V2 7:15 | „Hält höchstens ein Bild in der Warteschlange und kann so den Input-Lag senken, vor allem in DirectX-11-Spielen. Mit NVIDIA Reflex im Spiel bringt es voraussichtlich nichts zusätzlich." „Das Anti-Cheat BattlEye rät, diesen Modus auszuschalten, weil beim Spielen andere Programme versehentlich beendet werden können." Bei Ultra: „Kann den Input-Lag weiter senken, aber laut Video FPS kosten. Lässt sich nur setzen, wenn dein Treiber es Programmen erlaubt, sonst bitte in der NVIDIA-Systemsteuerung." |
| N7 | Texturfilterung „Hohe Leistung" | ✅ | V1 15:32, V2 8:18 | „Filtert Texturen gröber, um Leistung zu sparen. Der Gewinn ist meist klein, Texturen können etwas unschärfer wirken." |
| N1 | OpenGL-Grafikkarte festlegen, bei mehreren Nvidia-Karten ⚠, weil du die richtige wählen musst | ✅ | V1 13:28, V2 6:04 | „Mit nur einer Grafikkarte ist kein Unterschied zu erwarten. Kann bei mehreren Karten helfen." **Warum:** „OpenGL-Spiele laufen sicher auf der Nvidia-Karte und nicht auf der langsameren Prozessorgrafik." |
| N4 | Antialiasing-Gammakorrektur aus | ⚠ | V1 14:23, V2 6:58 | „Ändert nur, wie geglättete Kanten aussehen. Kostet und bringt laut Video keine FPS." |
| N6 | Energieverwaltung „Maximale Leistung" | ✅ | V1 15:12, V2 7:52 | „Hält den Grafiktakt hoch. Ein Test von 2019 fand kaum mehr FPS, aber 33 bis 42 Watt mehr Verbrauch im Leerlauf. Das Video berichtet von gleichmäßigeren Bildern." Auf Laptops ⛔: „Auf Laptops nicht empfohlen: höherer Verbrauch und mehr Wärme. Auch das Video rät hier davon ab." **Warum:** „Der Takt fällt in ruhigen Szenen nicht ab und ist sofort da, wenn es hektisch wird." |
| N8 | Anisotrope Abtastoptimierung an | ✅ | V1 15:32, V2 8:33 | „Ein messbarer FPS-Gewinn ist nicht belegt. Bei Texturfilterung ‚Hohe Leistung' schaltet der Treiber sie vermutlich ohnehin ein." **Warum:** „Die Grafikkarte arbeitet beim Filtern von Texturen weniger." |

Alle Nvidia-Tweaks sind mit 🧪 markiert: Auf einer echten Karte ist bisher nur das Lesen und das Setzen von V-Sync ausprobiert.

## 4. Nur AMD

Alle AMD-Tweaks tragen zusätzlich den Hinweis „nicht auf echter AMD-Hardware getestet". Deshalb ist hier **beim Öffnen nichts angehakt**, bis das jemand geprüft hat. Die drei Knöpfe wählen sie mit aus.

| ID | Tweak | Stufe | Quelle | Text im Programm |
|---|---|---|---|---|
| B9 | Radeon Anti-Lag an 🎮 | ⚠ | Eigene | „Senkt den Input-Lag, wenn die Grafikkarte der Engpass ist. Schaltet Radeon Chill automatisch ab. Gesetzt wird nur das normale Anti-Lag, nicht das frühere Anti-Lag+, das 2023 in Counter-Strike 2 zu Sperren führte." |
| R1 | Overlay, Werbung und Animationen der AMD-Software aus | ✅ | V1 16:02, V2 8:59 | „Stört weniger beim Spielen. Mehr FPS sind nicht belegt." **Warum:** „Über dem Spiel wird kein Overlay gezeichnet, und im Hintergrund läuft weniger." |
| R2 | AMD-Tastenkürzel aus | ⚠ | V1 16:12, V2 9:06 | „Verhindert versehentliche Tastenkürzel. Alt+R und Ähnliches geht dann nicht mehr." |
| R3 | Texturfilterung „Leistung" | ✅ | V1 16:19, V2 9:15 | „Filtert Texturen gröber, um Leistung zu sparen. Der Gewinn ist vermutlich klein; AMD nennt ‚Standard' den besten Kompromiss." **Warum:** „Die Grafikkarte arbeitet beim Filtern von Texturen weniger." |
| R5 | Tessellation aus | ✅ | V1 16:42, V2 9:39 | „Entfernt zusätzliche Geometriedetails. In einem älteren Spiel brachte das auf älteren Karten bis zu 26 % mehr FPS. Oberflächen können flacher aussehen, für neue Spiele fehlen Messungen." **Warum:** „Die Grafikkarte muss weniger Geometriedetails berechnen." |

Bei R1 bis R3 kann das Programm nur prüfen, ob der Wert gespeichert ist, nicht ob der Treiber ihn nutzt. Das steht dann im Ergebnis.

---

## 5. Hinweise statt Tweaks

| ID | Hinweis | Was das Programm zeigt |
|---|---|---|
| A22 | **XMP / EXPO / DOCP** (V1 20:37, V2 15:42) ✅ | aktueller RAM-Takt und „Prüfe, ob dein RAM mit dem gekauften Tempo läuft." |
| A24 | **Above 4G Decoding und Resizable BAR** (V1 21:51, V2 17:06) ✅ | Status, falls auslesbar. „Meist ein Gewinn, einzelne ältere Spiele werden etwas langsamer." |
| A23 | **SMT / Hyper-Threading ab 8 Kernen aus** (V1 21:32, V2 16:33) ⚠ | Status an oder aus. „Uneinheitlich: Ein Ryzen 7 9700X war ohne SMT im Schnitt rund 2,5 % schneller, X3D-Modelle dagegen oft gleich schnell oder langsamer. Nur mit eigenem Vorher-Nachher-Test sinnvoll." |
| B7 | **Windows-Update KB5127648** (Eigene) | behebt Mausruckler in manchen Spielen. Erscheint nur, wenn es fehlt |
| B8 | **Spielfilter der NVIDIA App** (Eigene, nur Nvidia) | „Kann FPS kosten, wenn er an ist. Bitte in der NVIDIA App prüfen." |

**Nicht enthalten:** ExitLag (V1 4:26). Das ist bezahlte Werbung für einen Fremddienst, kein Tweak. Ebenso alle Fortnite-Einstellungen, weil spielspezifisch und G-SYNC/FreeSync.

---

## 6. Technische Werte

`CV` = `Software\Microsoft\Windows\CurrentVersion`. DWORD, wenn nichts anderes steht. War ein Wert vorher nicht vorhanden, wird er beim Rückgängigmachen gelöscht.

| ID | Änderung | Wirksam |
|---|---|---|
| A2 | `HKCU\Software\Microsoft\GameBar` `AutoGameModeEnabled`=1 | Spiel neu starten |
| A3 | `HKCU\Software\Microsoft\DirectX\UserGpuPreferences` `DirectXUserGlobalSettings` (REG_SZ): Teil `SwapEffectUpgradeEnable=1;`, Rest erhalten | Spiel neu starten |
| A4 | `HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers` `HwSchMode`=2 | Neustart |
| A5 | `HKLM\SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity` `Enabled`=0. Bei `Locked`=1 ausgrauen. Prüfen über WMI `Win32_DeviceGuard` | Neustart |
| A6 | `powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61`, aktivieren, mit `powercfg /l` prüfen | sofort |
| A7 | Windows-API `SystemParametersInfo` je Effekt; Miniaturansichten, Fensterinhalt beim Ziehen und Schriftglättung bleiben unverändert | sofort, teils Neuanmeldung |
| A8 | `HKCU\CV\Themes\Personalize` `EnableTransparency`=0; Animationen über `SPI_SETCLIENTAREAANIMATION` | sofort |
| A9 | `HKCU\CV\PushNotifications` `ToastEnabled`=0 | Neuanmeldung |
| A10 | WinRT `Windows.Devices.Radios`. Extra-Rückfrage, wenn Maus oder Tastatur über Bluetooth läuft | sofort |
| A11 | `HKCU\Software\Microsoft\Lighting` `AmbientLightingEnabled`=0 | offen |
| A12 | `HKCU\CV\CDP` `RomeSdkChannelUserAuthzPolicy`=0, `CdpSessionUserAuthzPolicy`=0 | Neuanmeldung |
| A14 | `HKCU\CV\AdvertisingInfo` `Enabled`=0; `HKCU\Control Panel\International\User Profile` `HttpAcceptLanguageOptOut`=1; `HKCU\CV\Explorer\Advanced` `Start_TrackProgs`=0; `HKCU\CV\ContentDeliveryManager` `SubscribedContent-338393Enabled`, `-353694Enabled`, `-353696Enabled` = 0 (Vorschläge in den Einstellungen); `HKCU\Software\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy` `HasAccepted`=0; `HKCU\Software\Microsoft\InputPersonalization` `RestrictImplicitInkCollection`=1, `RestrictImplicitTextCollection`=1, `…\TrainedDataStore` `HarvestContacts`=0; `HKCU\Software\Microsoft\Personalization\Settings` `AcceptedPrivacyPolicy`=0; `HKCU\CV\Privacy` `TailoredExperiencesWithDiagnosticDataEnabled`=0; `HKCU\Software\Microsoft\Input\TIPC` `Enabled`=0; `HKCU\Software\Microsoft\Siuf\Rules` `NumberOfSIUFInPeriod`=0; `HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection` `AllowTelemetry`=1 (nur erforderliche Daten; ganz aus geht nur in Enterprise) | sofort bis Neuanmeldung |
| A15a | `HKCU\CV\SearchSettings` `IsDynamicSearchBoxEnabled`, `IsDeviceSearchHistoryEnabled`, `IsMSACloudSearchEnabled`, `IsAADCloudSearchEnabled` = 0. SafeSearch bleibt unverändert, der Wert ist nicht gesichert | sofort |
| A16 | `HKLM\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings` `AllowMUUpdateService` (a, zusätzlich über die Windows-Update-Schnittstelle), `IsExpedited` (b), `AllowAutoWindowsUpdateDownloadOverMeteredNetwork` (c), `RestartNotificationsAllowed2` (d) = 0 | sofort |
| A17 | `HKLM\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization` `DODownloadMode`=0. Erkannt wird auch der Schalter in den Windows-Einstellungen (`HKU\S-1-5-20\CV\DeliveryOptimization\Settings` `DownloadMode`=0) | sofort |
| A18 | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games` `Scheduling Category` (REG_SZ)=`High` | Neustart |
| A19 | `HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl` `Win32PrioritySeparation`=0x26. 2 bedeutet dasselbe und bleibt stehen | sofort |
| A20 / A21 | `…\Multimedia\SystemProfile` `NetworkThrottlingIndex`=0xFFFFFFFF (Standard 10) / `SystemResponsiveness`=10 (Standard 20) | Neustart |
| B1 | `HKCU\CV\GameDVR` `HistoricalCaptureEnabled`=0 | Spiel neu starten |
| B2 | Windows-API `ChangeDisplaySettingsEx`, gleiche Auflösung und Farbtiefe | sofort |
| B3 | `SPI_SETMOUSE` {0,0,0} (Standard {6,10,1}) | sofort |
| B5 | Netzwerkkarten-Eigenschaft `*EEE` = 0 (genormter Name, zum Beispiel bei Realtek, Killer, Broadcom und ASIX) oder `EEELinkAdvertisement` = 0 (Intel), je nachdem, was der Treiber anbietet | sofort, Netz kurz weg |
| B6 | `bcdedit /deletevalue {current}` für `useplatformclock`, `useplatformtick`, `disabledynamictick`, `tscsyncpolicy` | Neustart |
| W7 | `HKLM\SOFTWARE\Policies\Microsoft\Windows\GameDVR` `AllowGameDVR`=0; `HKCU\System\GameConfigStore` `GameDVR_Enabled`=0; `HKCU\CV\GameDVR` `AppCaptureEnabled`=0 | Spiel neu starten |
| W15 | Dienste `AdobeUpdateService`, `AdobeARMservice` auf Manuell, nur falls vorhanden | sofort |
| W19 | Windows Terminal `settings.json`: nur `defaultProfile`, vorher sichern | sofort |
| W20 | `HKCU\CV\Policies\Explorer` `DisallowRun`=1 und Unterschlüssel `DisallowRun` mit `msedge.exe`; vorhandene Einträge bleiben | Neuanmeldung |
| W35 | `powercfg /hibernate on`; `/change standby-timeout-ac` und `-dc` 60, `monitor-timeout-ac` 10, `monitor-timeout-dc` 1 | sofort |
| W27 | Dienst `LMS` beenden und deaktivieren, nur wenn er von Intel stammt | sofort |
| N1 | `0x20D0F3E6`, nur Text, den der Treiber selbst liefert | Spiel neu starten |
| N3 | `0x00A879CF`=0x08416747 | Spiel neu starten |
| N4 | `0x107D639D`=0 | Spiel neu starten |
| N5 | „Ein": `0x007BA09E`=1. „Ultra": zusätzlich `0x10835000`=1; neuere Treiber bieten diese ID nicht mehr an, dann ausgegraut | Spiel neu starten |
| N6 | `0x1057EB71`=1 | Spiel neu starten |
| N7 / N8 | `0x00CE2691`=0x14 / `0x00E73211`=1 | Spiel neu starten |
| R1 | `HKCU\Software\AMD\DVR` `ShowRSOverlay`; `HKCU\Software\AMD\CN` `AllowWebContent`, `AnimationEffect`, `SystemTray` (REG_SZ `false`), `CN_Hide_Toast_Notification` (`true`) | offen |
| R2 | `HKCU\Software\AMD\DVR` `HotkeysDisabled`=1 | offen |
| R3 | `HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\NNNN\UMD` `TFQ`=`32 00` (REG_BINARY) | offen |
| R5 / B9 | ADLX: Tessellation Modus 2, Stufe 1 / Anti-Lag an, Stufe 0 | sofort |

Die Nvidia-Nummern sind Einstellungen im globalen Treiberprofil, gesetzt über NVIDIAs offizielle Schnittstelle. Spielprofile können sie überschreiben.

---

## 7. Entfernt seit Version 0.1.0

Alte Sicherungen lassen sich trotzdem weiter zurücknehmen.

| Tweak | Grund |
|---|---|
| Wi-Fi Sense aus | Microsoft hat die Funktion schon 2016 entfernt |
| Heimnetzgruppe aus | gibt es seit Windows 10 Version 1803 nicht mehr |
| Shader-Cache 10 GB | der Treiberstandard ist inzwischen größer, der Tweak hätte den Speicher verkleinert |
| Win32PrioritySeparation 24, 14, 29, 40, 37 | geben dem Spiel weniger Vorrang oder haben keine bekannte Bedeutung |
| Vollbildoptimierung aus | der Wert ist undokumentiert, eine Wirkung ist nicht belegt. Pro Spiel geht es über Eigenschaften > Kompatibilität |
| AMD: Oberflächenformat-Optimierung an | keine Quelle zur Wirkung, Nutzer berichten von Bildfehlern |

---

## 8. Quellen

- **Windows:** [Einstellungen allgemein](https://learn.microsoft.com/en-us/windows/apps/develop/settings/settings-common), [Windows 11](https://learn.microsoft.com/en-us/windows/apps/develop/settings/settings-windows-11), [Datenschutz](https://learn.microsoft.com/en-us/windows/privacy/manage-connections-from-windows-operating-system-components-to-microsoft-services), [Suche](https://learn.microsoft.com/en-us/troubleshoot/windows-client/shell-experience/windows-search-performance-issues), [Übermittlungsoptimierung](https://learn.microsoft.com/en-us/windows/deployment/do/waas-delivery-optimization-reference), [Vollbildoptimierung](https://devblogs.microsoft.com/directx/demystifying-full-screen-optimizations/)
- **Speicherintegrität:** [Microsoft](https://learn.microsoft.com/en-us/windows/security/hardware-security/enable-virtualization-based-protection-of-code-integrity), [Einführung ab Oktober 2026](https://techcommunity.microsoft.com/blog/windows-itpro-blog/expanding-memory-integrity-protection-across-windows-devices/4551984), [ComputerBase](https://www.computerbase.de/2024-09/benchmarks-windows-11-23h2-kb5041587-24h2-hvci/)
- **Registry-Tweaks:** [Multimedia-Dienst](https://learn.microsoft.com/en-us/windows/win32/procthread/multimedia-class-scheduler-service), [Untersuchung zu Spielen](https://djdallmann.github.io/GamingPCSetup/CONTENT/RESEARCH/WINSERVICES), [Zeitscheiben](https://learn.microsoft.com/en-us/archive/blogs/embedded/master-your-quantum), [Netzwerkdrosselung](https://learn.microsoft.com/en-us/archive/blogs/markrussinovich/vista-multimedia-playback-and-network-throughput)
- **Energieplan:** [XDA](https://www.xda-developers.com/this-hidden-windows-11-power-plan-improved-my-games-performance/), [XDA zu X3D](https://www.xda-developers.com/your-high-performance-power-plan-might-be-hurting-your-cpus-gaming-performance)
- **BIOS:** [SMT 9700X](https://techpowerup.com/review/amd-ryzen-9-9700x-performance-smt-disabled/), [SMT 9950X3D](https://redgamingtech.com/?p=17011), [Resizable BAR](https://www.club386.com/resizable-bar-on-or-off/)
- **Nvidia:** [Einstellungs-IDs](https://github.com/NVIDIA/nvapi/blob/main/NvApiDriverSettings.h), [Shader-Cache](https://nvidia.custhelp.com/app/answers/detail/a_id/5735/), [Latenz](https://www.nvidia.com/en-us/geforce/guides/system-latency-optimization-guide), [Low Latency](https://www.nvidia.com/en-us/geforce/news/gamescom-2019-game-ready-driver/), [Low Latency und BattlEye](https://www.battleye.com/support/faq/), [Energiemodus](https://www.thefpsreview.com/2019/12/04/nvidia-geforce-driver-power-mode-settings-compared/)
- **AMD:** [Grafikeinstellungen](https://www.amd.com/en/resources/support-articles/faqs/DH3-012.html), [Anti-Lag](https://www.amd.com/en/products/software/adrenalin/radeon-software-anti-lag.html), [ADLX](https://github.com/GPUOpen-LibrariesAndSDKs/ADLX)
- **Einzelne Punkte:** [A10 Bluetooth, Intel](https://www.intel.com/content/www/us/en/support/articles/000005821/network-and-i-o/wireless.html), [A11 Beleuchtung](https://support.microsoft.com/windows/hardware/input-devices/control-dynamic-lighting-devices-in-windows), [B5 Intel I226](https://www.intel.com/content/www/us/en/support/articles/000093989/ethernet-products.html), [B6 Timer](https://learn.microsoft.com/en-us/windows-hardware/drivers/devtest/bcdedit--set), [B7 Mausruckler](https://www.windowslatest.com/2026/10/14/microsoft-admits-a-windows-11-bug-is-causing-stutter-in-games-and-its-not-your-mouse-or-drivers-fault/), [B8 Spielfilter](https://www.tomshardware.com/pc-components/gpus/we-tested-nvidia-app-performance-problems-games-run-up-to-15-percent-slower-with-the-app), [W15 Adobe](https://www.adobe.com/devnet-docs/acrobatetk/tools/PrefRef/Windows/Updater-Win.html), [W20 Edge](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-shellcommandpromptregedittools), [W27 Intel LMS](https://cdrdv2-public.intel.com/841935/intc-sa-00075_mitigation_guide-r1.2.pdf)
- **Chris Titus Tool:** [Alte Definitionen](https://github.com/ChrisTitusTech/winutil/blob/25.12.01/config/tweaks.json), [aktuelle Version](https://github.com/ChrisTitusTech/winutil/blob/26.12.13/config/tweaks.json)

**Nur als Suchauszug gelesen,** weil die Seite den Abruf sperrte: Shader-Cache-Artikel von NVIDIA, AMDs Hilfeseiten, der Nvidia-Energietest, TechPowerUp zum 720p-Schnitt. Diese Stellen sind deshalb weniger gut abgesichert.
