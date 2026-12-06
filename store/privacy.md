# Datenschutzerklärung – Eigene Widgets

Stand: 4. Dezember 2026

Eigene Widgets verarbeitet Medien-, System- und Lautstärkedaten ausschließlich
lokal auf dem Gerät. Die App hat keine Konten, keine Anmeldung, keine Cloud und
keine Telemetrie. Die einzige Netzwerkverbindung ist die Update-Prüfung der
Sideloading-Fassung (siehe unten); die Store-Fassung hat keine. Verantwortlich
ist Noah (github.com/NHoart); der Kontakt steht unter [Kontakt](#kontakt).

## Welche Daten gelesen werden

- **Medienwiedergabe** (Widget „Jetzt läuft“ und Desktop-Host): Titel,
  Interpret, Album, Wiedergabestatus und Cover der aktiven Sitzung der
  System-Mediensteuerung (GlobalSystemMediaTransportControls). Die App liest
  diese Angaben, um sie anzuzeigen, und sendet Wiedergabebefehle (Zurück,
  Play/Pause, Weiter) an dieselbe Sitzung.
- **Systemwerte** (Widget „System“ und Desktop-Host): CPU-Auslastung,
  Arbeitsspeicher, GPU-Auslastung und Akkustand über die Windows-Systemabfragen.
- **Audioausgabe** (Desktop-Host): Master-Lautstärke, Stummschaltung und Name
  des aktiven Ausgabegeräts über die Windows-Core-Audio-Schnittstelle.

## Was gespeichert wird

- Die zuletzt gewählte Position, das gewählte Design, der optionale Board-Schalter
  und die angezeigten Werte des Desktop-Hosts in
  `%LOCALAPPDATA%\CustomWidgets\desktop-host.json`.
- Die aufgelöste Designpalette für die optionale Übertragung auf Windows-Board und
  Sperrbildschirm in `%LOCALAPPDATA%\CustomWidgets\board-theme.json`.
- Die Auswahl der im Widgets-Board angezeigten Systemwerte in
  `%LOCALAPPDATA%\CustomWidgets\system-widget.json`.
- Der Zeitpunkt der letzten Update-Prüfung in
  `%LOCALAPPDATA%\CustomWidgets\update-state.json` (nur Sideloading-Fassung).
- Das heruntergeladene Update-Paket in `%LOCALAPPDATA%\CustomWidgets\updates`
  (nur Sideloading-Fassung).
- Technische Protokolldateien in `%LOCALAPPDATA%\CustomWidgets\logs` bzw. im
  paketierten LocalCache-Verzeichnis der App, damit Fehler nachvollziehbar sind.
  Sie können den Paketnamen (AUMID) der wiedergegebenen App sowie Name und ID
  des aktiven Ausgabegeräts enthalten.

Diese gespeicherten Angaben verlassen das Gerät nicht. Zum Löschen den Ordner
`%LOCALAPPDATA%\CustomWidgets` entfernen; bei paketierter Ausführung liegt er
unter `%LOCALAPPDATA%\Packages\CustomWidgets.WidgetProvider_*\LocalCache\Local\CustomWidgets`.
Die App legt ihn beim nächsten Start neu an.

## Update-Prüfung (nur Sideloading-Fassung)

Die Sideloading-Fassung fragt beim Start, danach höchstens einmal täglich und
auf Anforderung über **Einstellungen → Nach Updates suchen** die GitHub-Releases
des Projekts (`api.github.com`) nach einer neueren Version und lädt auf Wunsch
das neue MSIX herunter. Dabei wird nur der öffentliche Release-Eintrag gelesen
(HTTP-Anfrage mit eigenem User-Agent); es werden keine Medien-, System- oder
Nutzungsdaten übertragen, und nach einem Fehler versucht sie es nach vier
Stunden erneut. Wie bei jeder HTTP-Anfrage sieht GitHub dabei die IP-Adresse
und den User-Agent des Geräts; die App speichert diese Angaben nicht und wertet
sie nicht aus. Die Store-Fassung enthält diese Prüfung nicht, dort aktualisiert
der Store die App.

## Was nicht passiert

- Keine Übertragung von Medien-, System- oder Nutzungsdaten an den Entwickler
  oder an Dritte.
- Keine Analyse, keine Werbung, keine Profile.
- Kein Zugriff auf persönliche Dateien, Kamera, Mikrofon, Standort oder
  Kontakte. Die App schreibt nur ihre eigenen Einstellungen, Protokolle und das
  heruntergeladene Update-Paket.
- Keine Weitergabe oder kein Verkauf von Daten.

## Kontakt

Fragen zum Datenschutz: https://github.com/NHoart/WinWidget/issues

## English summary (non-binding)

Eigene Widgets runs entirely on the device. It reads media metadata, system
metrics (CPU, RAM, GPU and battery) and the master volume to display them, and
stores the desktop host position and selected values, the board's value
selection, the last update-check timestamp and local log files. Logs can
contain the package name (AUMID) of the media app and the name and ID of the
audio output device. The sideloaded build checks the project's GitHub releases
at most once a day for a newer MSIX; that request exposes the IP address and
user agent to GitHub, and the app does not store or evaluate them. The Store
build checks nothing; the Store updates it. Nothing else is uploaded, and there
is no telemetry or advertising.
