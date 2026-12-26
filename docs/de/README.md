# PC Gaming Tweaker

[English](../../README.md) | **Deutsch**

Ein Programm für Windows 11 mit geprüften Einstellungen für Spiele. Es erkennt deine Grafikkarte, zeigt zu jedem Tweak, ob er schon gesetzt ist und was er wirklich bringt, und kann alles wieder zurücknehmen.

![Das Hauptfenster im Nvidia-Modus](../images/main-window-de.png)

**Erwarte keine Wunder.** Viele bekannte Tweaks bringen auf einem gesunden Windows wenig oder nichts. Das Programm sagt dir bei jedem, was dafür und was dagegen spricht.

> **Benutzung auf eigene Gefahr.** Das Programm ändert Einstellungen in Windows und im Grafiktreiber. Lies die Begründung, bevor du etwas anhakst, und ändere wenige Dinge auf einmal.

## Voraussetzungen

- Windows 11 (64 Bit). Auf Windows 10 startet das Programm nicht.
- ein Konto mit Adminrechten
- Internet nur für die Treiberseite, Quellen und das Tech Tool

## Installation und Nutzung

1. `PC-Gaming-Tweaker.exe` aus dem neuesten [Release](https://github.com/lompos/pc-gaming-tweaker/releases) laden und doppelklicken. Du musst nichts dazu installieren.
2. Die Abfrage nach Adminrechten bestätigen. Ohne diese Rechte öffnet sich auf Wunsch der Testmodus.
3. Oben rechts auf **DE** klicken, wenn du das Programm auf Deutsch willst. Ab Werk ist es englisch. Es merkt sich deine Wahl.
4. Oben prüfen, ob deine Grafikkarte stimmt. Der Modus lässt sich umschalten.
5. Tweaks auswählen, einzeln oder mit einem der [drei Knöpfe](#die-drei-knöpfe). Beim Öffnen ist nur angehakt, was empfohlen und getestet ist. Das Symbol rechts erklärt den Grund, beim Darüberfahren oder per Klick.
6. Rechts steht der heutige Zustand:
   - **bereits gesetzt**: egal ob vom Programm, von Hand oder von anderer Software
   - **ab Werk schon so**: nichts gespeichert, aber der Standard passt schon
   - **teilweise gesetzt**: das Programm ergänzt nur, was fehlt
   - **gesetzt, wirkt nach Neustart**
   - **nicht feststellbar**: Das Programm rät nicht, sondern sagt es dir.
7. **Starten** drücken. Am Ende siehst du, was geklappt hat, was schon gesetzt war und was einen Neustart braucht.

Nur umsehen: Starte die Datei mit `--test-mode`. Dann wird nichts geändert.

### Die drei Knöpfe

| Knopf | Wählt aus |
|---|---|
| **Empfohlen** | alle empfohlenen Tweaks |
| **Empfohlen + Optional** | dazu alle optionalen Tweaks und deine Autostart-Programme |
| **Alle** | jeden Tweak, der auf diesem PC möglich ist, auch die nicht empfohlenen |

- Die Knöpfe wählen nur aus. Angewendet wird erst, wenn du **Starten** drückst.
- Jeder Klick ersetzt die vorherige Auswahl. Danach kannst du einzelne Tweaks weiter an- und abwählen.
- Ausgewählt wird nur, was zu deiner Grafikkarte und deinem PC passt.
- **Anti-Cheat:** Tweaks, die Anti-Cheat betreffen können, wählt nur **Alle** aus, und dann mit deutlicher Warnung.
- Als „ungetestet“ markierte Tweaks werden mit ausgewählt. Wie viele das sind, sagt dir das Programm vor dem Start.

### Windows warnt beim ersten Start

Das Programm hat kein gekauftes Zertifikat. Deshalb kennt Windows den Herausgeber nicht.

- **SmartScreen („Der Computer wurde durch Windows geschützt“):** auf **Weitere Informationen** klicken, dann auf **Trotzdem ausführen**. Vergleiche vorher gern die SHA-256-Prüfsumme mit der im Release, zum Beispiel mit `Get-FileHash .\PC-Gaming-Tweaker.exe` in PowerShell.
- **Smart App Control:** Diese Funktion kann auf frisch installiertem Windows 11 aktiv sein und das Programm ganz blockieren. Eine Ausnahme für einzelne Programme gibt es nicht. Ob du sie abschaltest, ist deine Entscheidung: Das senkt den Schutz vor unbekannten Programmen.

## Was es kann

- Nvidia-Modus, AMD-Modus und „Nur allgemein“. Tweaks der anderen Marke werden weder gezeigt noch ausgeführt.
- Erkennt Netzwerkkarten von Realtek, Intel, Killer, Broadcom und anderen. Es zählt, was der installierte Treiber anbietet, nicht der Name der Karte.
- Prüft den Grafiktreiber, egal wie er installiert wurde. Fehlt er, öffnet sich das Programm trotzdem und sperrt nur die Treiber-Tweaks.
- Autostart-Programme abschalten, wie im Task-Manager.
- Hinweise zu XMP/EXPO, Resizable BAR, Secure Boot und Ähnlichem. Am BIOS ändert das Programm nichts.
- Öffnet auf Wunsch das [Chris Titus Tech Tool](https://github.com/ChrisTitusTech/winutil) in der neuesten Version. Was du dort änderst, kann dieses Programm nicht zurücknehmen.

## Tweaks

✅ empfohlen, ⚠ optional, ⛔ nicht empfohlen, 🔒 senkt die Sicherheit, 🎮 kann Anti-Cheat betreffen, 🧪 noch nicht auf echter Hardware oder in der Wirkung getestet und deshalb beim Öffnen nicht angehakt.

„Empfohlen“ sind auch Tweaks, die die Leistung theoretisch steigern könnten, deren Wirkung aber nicht belegt ist. Das Programm sagt das bei jedem davon dazu.

Begründungen, Quellen und genaue Werte stehen in der [Tweak-Liste](Tweak-Liste.md).

### Für alle

| Bereich | Tweaks |
|---|---|
| Windows | ✅ Spielmodus an<br>✅🧪 Benachrichtigungen aus<br>✅ „Auf den neuesten Stand bringen“ aus<br>✅ Mausbeschleunigung aus<br>⚠ „Nicht stören“ einschalten (öffnet die Einstellung)<br>⚠🧪 Bluetooth aus<br>✅ Dynamische Beleuchtung aus<br>⚠🧪 Neustart-Hinweis von Windows Update aus<br>⚠ Erweiterte Dateisuche an<br>⚠ Terminal startet mit PowerShell 7<br>⛔🧪 Updates für andere Microsoft-Produkte aus<br>⛔🧪 Edge sperren |
| Leistung | ✅ Alte Timer-Tweaks zurücksetzen<br>✅ Energieplan „Ultimative Leistung“ (Laptop ⛔)<br>✅ Visuelle Effekte reduzieren<br>✅ Transparenz und Animationen aus<br>✅ Games-Priorität „High“<br>✅ Win32PrioritySeparation 26<br>✅ SystemResponsiveness 10<br>✅ Adobe-Dienste reduzieren<br>✅🧪 Intel-Fernwartungsdienst (LMS) aus<br>⚠🧪 Ruhezustand als Standard (Laptop)<br>⛔🔒🎮 Speicherintegrität aus |
| Grafik | ✅ Hintergrundaufnahme aus<br>✅🧪 Höchste Bildwiederholrate<br>✅🧪 Optimierungen für Fenstermodus an<br>✅🧪 HAGS an (Grafikplanung durch die Grafikkarte)<br>✅ GameDVR aus |
| Netzwerk | ✅ Updates über getaktete Verbindungen aus<br>✅ Updates von anderen Geräten aus<br>✅ Netzwerkdrosselung aus<br>✅🧪 Energiesparendes Ethernet aus |
| Datenschutz | ✅ Datenschutz-Schalter aus<br>⚠🧪 Geräteübergreifend teilen aus<br>⚠🧪 Cloud-Suche, Suchverlauf und Such-Highlights aus |

### Nur Nvidia

Alle 🧪: Das Lesen ist auf einer echten Karte geprüft, das Setzen bisher nur bei V-Sync.

✅ V-Sync aus, ✅🎮 Low Latency Mode, ✅ Texturfilterung „Hohe Leistung“, ✅ OpenGL-Grafikkarte festlegen (⚠ bei mehreren Nvidia-Karten), ✅ Energieverwaltung „Maximale Leistung“ (Laptop ⛔), ✅ Anisotrope Abtastoptimierung an, ⚠ Antialiasing-Gammakorrektur aus

### Nur AMD

**Alle 🧪: nicht auf echter AMD-Hardware getestet.**

✅ Overlay, Werbung und Animationen der AMD-Software aus, ✅ Texturfilterung „Leistung“, ✅ Tessellation aus, ⚠ AMD-Tastenkürzel aus, ⚠🎮 Radeon Anti-Lag an

## Risiken

- **Speicherintegrität aus** schwächt den Schutz vor Schadsoftware im Windows-Kern. Manche Spiele oder Anti-Cheats verlangen sie. Das Programm nennt den Tweak deshalb vor dem Start noch einmal einzeln.
- **Low Latency Mode (Nvidia):** Das Anti-Cheat BattlEye [rät, ihn auszuschalten](https://www.battleye.com/support/faq/), weil beim Spielen andere Programme versehentlich beendet werden können. Deshalb wählt ihn nur der Knopf „Alle“ aus.
- **Edge sperren** kann Links in Windows und einzelne Apps stören.
- Treiber-Tweaks gelten für alle Spiele. Ein Treiber-Update kann sie zurücksetzen.
- Miss selbst nach, zum Beispiel mit CapFrameX, und ändere wenige Dinge auf einmal.

## Rückgängig machen

Vor der ersten Änderung legt das Programm einen Wiederherstellungspunkt an und sichert jeden alten Wert. Mit **Rückgängig machen** nimmst du einzelne oder alle Tweaks zurück. Hast du einen Wert danach selbst geändert, fragt es nach.

Sicherung und Protokolle liegen in `C:\ProgramData\PC Gaming Tweaker`. Lösche den Ordner erst, wenn du nichts mehr zurücknehmen willst.

Startet Windows nicht mehr richtig: In den erweiterten Startoptionen unter **Problembehandlung** die **Computerwiederherstellung** wählen und den Punkt „PC Gaming Tweaker“ nehmen.

## Bekannte Einschränkungen

- Die AMD-Tweaks wurden nie auf einer echten AMD-Karte getestet.
- Bei einigen AMD-Werten lässt sich nur prüfen, ob sie gespeichert sind, nicht ob der Treiber sie nutzt.
- Spielprofile im Nvidia-Treiber können die globalen Einstellungen überschreiben.
- Große Windows-Updates und Treiber-Updates können einzelne Werte zurücksetzen. Beim nächsten Öffnen zeigt das Programm das an.
- Meldungen, die direkt von Windows kommen, erscheinen in der Sprache deines Windows.
- Firmen- und Schul-PCs mit zentraler Verwaltung können Werte wieder überschreiben.

## Datenschutz

Das Programm sendet nichts. In den Protokollen auf deinem PC stehen Windows-Version, Prozessor, Grafikkarte und die geänderten Werte. Schau hinein, bevor du ein Protokoll irgendwo öffentlich anhängst.

## Selbst bauen

Mit dem [.NET-10-SDK](https://dotnet.microsoft.com/download/dotnet/10.0):

```powershell
dotnet publish src/GamingTweaker -c Release -r win-x64 --self-contained -o publish
```

Tests, die wirklich etwas ändern, laufen nur auf einem Wegwerf-Windows bei GitHub Actions. Auf deinem PC überspringt `dotnet test` sie. Wie du das Programm selbst prüfst, steht in der [Testanleitung](Testanleitung.md).

## Lizenz

[MIT](../../LICENSE): Du darfst das Programm frei nutzen, ändern und weitergeben, ohne Gewähr.

## Fremde Bestandteile

Die fertige Datei enthält Teile von Microsoft .NET. Deren Lizenzen stehen in [THIRD-PARTY-NOTICES.txt](../../THIRD-PARTY-NOTICES.txt) und im Programm unter „Version“. Das Chris Titus Tech Tool ist nicht enthalten, der Knopf lädt es direkt vom Projekt. NVIDIA, AMD, Microsoft und Chris Titus haben mit diesem Programm nichts zu tun.
