# Datenschutzerklärung – Eigene Widgets

Stand: 3. Dezember 2026

Eigene Widgets verarbeitet alle Daten ausschließlich lokal auf dem Gerät. Die
App hat keine Konten, keine Anmeldung, keine Cloud und keine Telemetrie.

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

- Die zuletzt gewählte Position und die angezeigten Werte des Desktop-Hosts in
  `%LOCALAPPDATA%\CustomWidgets\desktop-host.json`.
- Die Auswahl der im Widgets-Board angezeigten Systemwerte in
  `%LOCALAPPDATA%\CustomWidgets\system-widget.json`.
- Der Zeitpunkt der letzten Update-Prüfung in
  `%LOCALAPPDATA%\CustomWidgets\update-state.json` (nur Sideloading-Fassung).
- Technische Protokolldateien in `%LOCALAPPDATA%\CustomWidgets\logs` bzw. im
  paketierten LocalCache-Verzeichnis der App, damit Fehler nachvollziehbar sind.

Diese lokalen Angaben verlassen das Gerät nicht und können jederzeit gelöscht werden.

## Update-Prüfung (nur Sideloading-Fassung)

Die Sideloading-Fassung fragt höchstens einmal täglich die GitHub-Releases des
Projekts (`api.github.com`) nach einer neueren Version und lädt auf Wunsch das
neue MSIX herunter. Dabei wird nur der öffentliche Release-Eintrag gelesen
(HTTP-Anfrage mit eigenem User-Agent); es werden keine Medien-, System- oder
Nutzungsdaten übertragen, und nach einem Fehler versucht sie es nach vier
Stunden erneut. Die Store-Fassung enthält diese Prüfung nicht, dort aktualisiert
der Store die App.

## Was nicht passiert

- Keine Übertragung von Medien-, System- oder Nutzungsdaten an den Entwickler
  oder an Dritte.
- Keine Analyse, keine Werbung, keine Profile.
- Kein Zugriff auf Dateien, Kamera, Mikrofon, Standort oder Kontakte.
- Keine Weitergabe oder kein Verkauf von Daten.

## Kontakt

Fragen zum Datenschutz: <Support-Adresse eintragen>

## English summary

Eigene Widgets runs entirely on the device. It reads media metadata, system
metrics (CPU, RAM, GPU and battery) and the master volume to display them, and
it stores the desktop host position and selected values, the board's value
selection, the last update-check timestamp and local log files. The sideloaded build checks the project's
GitHub releases at most once a day for a newer MSIX (a request with its own user
agent, retried four hours after a failure); the Store build checks nothing, the
Store updates it. Nothing else is uploaded, and there is no telemetry or
advertising.
