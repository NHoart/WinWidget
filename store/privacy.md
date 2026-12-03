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
  Arbeitsspeicher und Akkustand über die Windows-Systemabfragen.
- **Audioausgabe** (Desktop-Host): Master-Lautstärke, Stummschaltung und Name
  des aktiven Ausgabegeräts über die Windows-Core-Audio-Schnittstelle.

## Was gespeichert wird

- Die zuletzt gewählte Position des Desktop-Hosts in
  `%LOCALAPPDATA%\CustomWidgets\desktop-host.json`.
- Technische Protokolldateien in `%LOCALAPPDATA%\CustomWidgets\logs` bzw. im
  paketierten LocalCache-Verzeichnis der App, damit Fehler nachvollziehbar sind.

Beides verlässt das Gerät nicht und kann jederzeit gelöscht werden.

## Was nicht passiert

- Keine Übertragung von Daten an den Entwickler oder an Dritte.
- Keine Netzwerkverbindung, keine Analyse, keine Werbung, keine Profile.
- Kein Zugriff auf Dateien, Kamera, Mikrofon, Standort oder Kontakte.
- Keine Weitergabe oder kein Verkauf von Daten.

## Kontakt

Fragen zum Datenschutz: <Support-Adresse eintragen>

## English summary

Eigene Widgets runs entirely on the device. It reads media metadata, system
metrics and the master volume to display them, and it stores only the desktop
host position and local log files. Nothing is uploaded, and there is no
telemetry, advertising or network access.
