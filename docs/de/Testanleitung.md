# Testanleitung

[English](../test-guide.md) | **Deutsch**

Plane etwa 20 Minuten ein. Speichere vorher offene Arbeit. Notiere, was abweicht, und schau ins Protokoll (`C:\ProgramData\PC Gaming Tweaker\Logs`). Darin stehen Angaben zu deiner Hardware. Prüfe es, bevor du es öffentlich anhängst.

Die Anleitung nennt die deutschen Knöpfe. Stell das Programm dafür oben rechts auf **DE**.

## 1. Ohne Risiko ansehen

1. PowerShell im Ordner der Datei öffnen und `.\PC-Gaming-Tweaker.exe --test-mode` eingeben.
2. Stimmen Grafikkarte, Treiberversion und Windows-Version oben im Fenster?
3. Ist der richtige Modus gewählt? Schalte um: Verschwinden die Tweaks der anderen Marke, und erscheint eine Warnung?
4. Klick nacheinander auf **Empfohlen**, **Empfohlen + Optional** und **Alle**. Die Auswahl muss jedes Mal komplett wechseln, und nur bei „Alle“ darf die Anti-Cheat-Warnung erscheinen. Danach „Testlauf starten“: Das Ergebnis muss sagen, dass nichts geändert wurde.
5. Passt der Zustand rechts? Vergleiche ein paar Tweaks mit den Windows-Einstellungen, zum Beispiel Spielmodus, Benachrichtigungen und HAGS.
6. **Netzwerk** > **Energiesparendes Ethernet aus**: Steht dort deine Netzwerkkarte? Vergleiche mit Geräte-Manager > Netzwerkkarte > **Erweitert** > „Energy-Efficient Ethernet“.

## 2. Auf frischem Windows (Windows Sandbox)

Die Sandbox ist ein frisches Windows, das beim Schließen verschwindet. Sie hat keine echte Grafikkarte, prüft also den Start und die allgemeinen Tweaks.

Einmalig einschalten (nicht bei Windows Home), danach neu starten. PowerShell als Administrator:

```powershell
Enable-WindowsOptionalFeature -Online -FeatureName "Containers-DisposableClientVM" -All
```

1. „Windows-Sandbox“ über das Startmenü öffnen.
2. Die .exe auf deinem PC kopieren (Strg+C) und auf dem Desktop der Sandbox einfügen (Strg+V).
3. Dort starten. Öffnet sie sich ohne weitere Installation?
4. Empfohlene Tweaks starten, danach alle zurücknehmen. Klappt der Wiederherstellungspunkt in der Sandbox nicht, muss das Programm nachfragen, ob es trotzdem weitermachen soll.

## 3. Auf deinem PC

1. Programm normal starten, nur die Vorauswahl nehmen, **Starten**.
2. Schlägt etwas fehl? Steht ein Wiederherstellungspunkt im Ergebnis?
3. Noch einmal **Starten**: Alles muss „war bereits gesetzt“ zeigen.
4. Neu starten und das Programm wieder öffnen. Steht bei allen angewendeten Tweaks „bereits gesetzt“?
5. **Rückgängig machen**, alle auswählen. Danach muss alles wieder wie vorher sein.

### Nvidia

1. Schau vorher in der NVIDIA-Systemsteuerung unter **3D-Einstellungen verwalten** und **Globale Einstellungen** nach und mach ein Foto.
2. Im Programm unter **Grafik** diese Tweaks wählen: V-Sync aus, Low Latency Mode, Texturfilterung „Hohe Leistung“.
3. Systemsteuerung schließen und neu öffnen. Es muss stehen: Vertikale Synchronisierung **Aus**, Modus für geringe Latenz **Ein**, Texturfilterung Qualität **Hohe Leistung**.
4. Zurücknehmen und mit dem Foto vergleichen.
5. HAGS: anwenden, neu starten, unter **Einstellungen > System > Anzeige > Grafik** nachsehen.

### AMD

Die AMD-Tweaks wurden noch nie auf einer echten Karte getestet. Teste sie einzeln.

1. Foto der Einstellungen in AMD Software unter **Gaming > Grafik**.
2. **Radeon Anti-Lag** und **Tessellation aus** anwenden. AMD Software neu öffnen: Anti-Lag muss an sein, Tessellation auf „Anwendungseinstellungen überschreiben“ und „Aus“.
3. Texturfilterung, Overlay und Tastenkürzel anwenden, neu starten und in AMD Software nachsehen.
4. Alles zurücknehmen und mit dem Foto vergleichen.
5. Startet dein Spiel mit Anti-Cheat noch normal?

### Laptop

Zeigt das Programm oben „Laptop“? Stehen „Ultimative Leistung“ und „Maximale Leistung“ unter „Nicht empfohlen“?

## 4. Bringt es etwas?

Miss mit [CapFrameX](https://www.capframex.com/) dreimal dieselbe Stelle im Spiel, vorher und nachher. Vergleiche Durchschnitt und 1-%-Low. Unterschiede unter etwa 3 % sind meist Zufall.
