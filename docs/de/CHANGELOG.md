# Änderungen

[English](../../CHANGELOG.md) | **Deutsch**

## 1.1.0

### Neu

- **Drei Knöpfe, die eine Auswahl für dich treffen:** „Empfohlen“, „Empfohlen + Optional“ und „Alle“. Sie wählen nur aus, angewendet wird erst mit „Starten“. Jeder Klick ersetzt die vorherige Auswahl, und die Zahl auf dem Knopf zeigt, wie viele Tweaks zu deinem PC passen.
- „Empfohlen“ und „Empfohlen + Optional“ wählen nie Tweaks aus, die Anti-Cheat betreffen können. „Alle“ tut das und zeigt eine deutliche Warnung. Sie erscheint auch, wenn du so einen Tweak selbst anhakst.
- Ist einer der Knöpfe aktiv und du wechselst zwischen Nvidia und AMD, sind die passenden Treiber-Tweaks gleich mit ausgewählt.
- Vor dem Start nennt das Programm auch die Autostart-Programme, die abgeschaltet werden, und wie viele der ausgewählten Tweaks ungetestet sind.

### Geändert

- 18 Tweaks sind von „Optional“ zu „Empfohlen“ gewechselt, weil sie die Leistung steigern könnten. Das ist theoretisch plausibel, aber nicht belegt. Das Programm nennt bei jedem den Grund:
  - für alle: Energieplan „Ultimative Leistung“ (nicht bei Laptops und Ryzen X3D mit zwei Chiplets), Visuelle Effekte reduzieren, Transparenz und Animationen aus, Dynamische Beleuchtung aus, Games-Priorität „High“, Win32PrioritySeparation 26, Netzwerkdrosselung aus, SystemResponsiveness 10, Energiesparendes Ethernet aus (jetzt bei allen Karten), GameDVR aus (nicht bei Ryzen X3D mit zwei Chiplets), Adobe-Dienste reduzieren, Intel-Fernwartungsdienst (LMS) aus
  - Nvidia: OpenGL-Grafikkarte festlegen (wenn es nur eine gibt), Energieverwaltung „Maximale Leistung“ (nicht bei Laptops), Anisotrope Abtastoptimierung an
  - AMD: Overlay, Werbung und Animationen aus, Texturfilterung „Leistung“, Tessellation aus
- Alle Tweaks wurden noch einmal auf Anti-Cheat geprüft. Low Latency Mode (Nvidia) ist jetzt markiert, weil das Anti-Cheat BattlEye rät, ihn auszuschalten.
- „Empfohlene auswählen“ und „Alle auswählen“ sind durch die neuen Knöpfe ersetzt. Innerhalb eines Bereichs kannst du weiterhin alles an- oder abwählen.

### Verbessert

- Eine in Windows deaktivierte Grafikkarte zählt nicht mehr, wenn das Programm zwischen Nvidia und AMD entscheidet.
- Im Autostart werden mehr Anti-Cheat-Programme erkannt.
- Lange Rückfragen vor dem Start lassen sich scrollen, damit die Knöpfe immer sichtbar bleiben.

## 1.0.0

### Behoben

- **Netzwerkkarten von Realtek und anderen Herstellern wurden nicht erkannt.** Das Programm suchte nur nach den Namen „I225“ und „I226“. Jetzt fragt es den installierten Treiber, ob er energiesparendes Ethernet anbietet, und kennt dafür auch den eigenen Namen von Intel.
- **Schon gesetzte Einstellungen wurden nicht erkannt.** Fehlte ein gespeicherter Wert, galt der Tweak immer als nicht gesetzt, auch wenn der Standard von Windows oder dem Treiber schon passte. Jetzt zählen auch Standards, gleichwertige Werte, Richtlinien, von Hand geänderte Windows-Einstellungen und bei HAGS und Speicherintegrität das, was wirklich läuft. Die Standards sind auf frischem Windows 11 abgelesen.
- Eine strengere Einstellung für Diagnosedaten wird nicht mehr gelockert.
- Auf kleinen oder stark vergrößerten Bildschirmen ragte das Fenster über den Rand, und Knöpfe waren nicht erreichbar.
- „Starten“ und „Zurücksetzen“ blieben gesperrt, wenn man die Auswahl per Bildschirmleser oder Sprachsteuerung traf.
- „Visuelle Effekte reduzieren“ verlangte nebenbei zwei Effekte, die eingeschaltet sein mussten. Diese bleiben jetzt unberührt.

### Neu

- Das Programm gibt es auf Englisch und Deutsch, umschaltbar oben rechts. Ab Werk ist es englisch.
- Jeder Tweak zeigt seinen Zustand: bereits gesetzt, ab Werk schon so, teilweise gesetzt, wirkt nach Neustart, nicht gesetzt oder nicht feststellbar.
- Die Anzeige aktualisiert sich, wenn du zum Programm zurückkehrst.
- Fenster mit Version und Lizenzen.

### Entfernt

- Wi-Fi Sense aus, Heimnetzgruppe aus: Beides gibt es in Windows längst nicht mehr.
- Shader-Cache 10 GB: verkleinert bei heutigen Nvidia-Treibern den Speicher.
- Win32PrioritySeparation 24, 14, 29, 40 und 37: weniger Vorrang für Spiele oder keine bekannte Bedeutung. Die 26 bleibt.
- Vollbildoptimierung aus: undokumentierter Wert ohne belegte Wirkung.
- AMD Oberflächenformat-Optimierung: keine Quelle zur Wirkung, Berichte über Bildfehler.
- Drei Nebenwerte ohne eigenen Nutzen bei „Dynamische Beleuchtung aus“ und „Ruhezustand als Standard“.

Hast du sie mit Version 0.1.0 gesetzt, kannst du sie weiter zurücknehmen.

## 0.1.0

Erste Testversion, nicht öffentlich.
