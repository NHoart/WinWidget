# Windows Release Notes

Diese Datei ist die Quelle für „Was ist neu“ im Store-Listing. Jede Version
braucht hier einen Abschnitt `### Neu in <major>.<minor>.<build>` mit mindestens
einem Punkt. `scripts\Check-ReleaseNotes.ps1` prüft das; der Store-Build und der
Workflow brechen ab, wenn der Abschnitt fehlt oder leer ist.

### Neu in 1.2.9

- Auf Geräten ohne Akku verschwindet die Akku-Anzeige vollständig; CPU und
  Arbeitsspeicher nutzen die freie Breite.
- Im Desktop-Host lassen sich CPU, Arbeitsspeicher und Akkustand einzeln
  ein- und ausblenden; die Auswahl wird gespeichert.
- Ein Start über das Startmenü zeigt den laufenden Desktop-Host acht Sekunden
  lang.
- Die Sideloading-Fassung prüft täglich GitHub-Releases und bietet neue
  Versionen im Desktop-Host zur Installation an; die Store-Fassung aktualisiert
  weiterhin der Store.

### Neu in 1.2.8

- Erste Store-Version: die Widgets „Jetzt läuft“ und „System“ für das
  Widgets-Board und – wo Windows es anbietet – den Sperrbildschirm.
- Desktop-Host mit Zurück, Play/Pause und Weiter, Cover sowie einem
  Lautstärkeregler mit Prozentwert, Gerätenamen und Stummschaltung.
- Keine Konten, keine Cloud, keine Telemetrie, keine Werbung: alles bleibt
  auf dem Gerät.
