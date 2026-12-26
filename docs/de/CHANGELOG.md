# Änderungen

[English](../../CHANGELOG.md) | **Deutsch**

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
