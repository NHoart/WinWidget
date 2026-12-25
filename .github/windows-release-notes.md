# Windows Release Notes

Diese Datei ist die Quelle für „Was ist neu“ im Store-Listing. Jede Version
braucht hier einen Abschnitt `### Neu in <major>.<minor>.<build>` mit mindestens
einem Punkt. `scripts\Check-ReleaseNotes.ps1` prüft das; der Store-Build und der
Workflow brechen ab, wenn der Abschnitt fehlt oder leer ist.

### Neu in 1.3.5

- In den Einstellungen des Desktop-Hosts lassen sich die beiden Karten
  „Jetzt läuft“ und „System“ einzeln ein- und ausblenden. Die Auswahl wird
  gespeichert und bleibt nach einem Neustart erhalten; beide Karten dürfen aus
  sein.
- Eine ausgeblendete Karte behält ihren Platz, die andere Karte behält Größe
  und Position. Mit „Alle wieder einblenden“ erscheinen beide Werte wieder,
  „Format zurücksetzen“ setzt weiterhin nur Größe und Position zurück.

### Neu in 1.3.4

- Die Widgets starten jetzt mittig auf dem Hauptbildschirm – beim ersten
  Start, nach der Installation und nach **Format zurücksetzen**.
- Frei verschieben und das Einrasten an der Bildschirmmitte bleiben erhalten.

### Neu in 1.3.3

- Im Desktop-Host setzt **Format zurücksetzen** in den Einstellungen die
  Widgets auf die Standardgröße und die Standardposition oben rechts zurück;
  die übrigen Einstellungen bleiben erhalten.
- Nach einer Remote-Desktop-Sitzung oder einer Änderung der
  Windows-Skalierung übernimmt der Desktop-Host die aktuelle Skalierung und
  setzt Größe und Position neu, damit die Karten nicht mehr zusammengeschoben
  werden.

### Neu in 1.3.2

- Im Desktop-Host lässt sich das gewählte Design optional auf die Karten im
  Windows-Board und auf dem Sperrbildschirm übertragen; standardmäßig bleiben
  dort das Systemdesign und das bisherige Verhalten erhalten.
- Bei vier sichtbaren Systemwerten bleiben die Beschriftungen im Board
  einzeilig: „Arbeitsspeicher“ wird zu „RAM“.
- Im Board wechseln die Detailzeilen von CPU und Arbeitsspeicher ab drei
  sichtbaren Werten auf ihre kurze Form, die GPU-Zeile lässt bei vier Werten
  „VRAM“ weg.
- Die Temperaturanzeige wurde entfernt: Das System-Widget und der Desktop-Host
  zeigen keine Temperatur mehr; die ACPI-Thermalzone war kein verlässlicher
  Messwert für die CPU.

### Neu in 1.3.1

- Das Zahnrad ersetzt den Stift und bündelt die Einstellungen: Im System-Widget
  und im Desktop-Host lassen sich die angezeigten Werte ein- und ausblenden,
  im Desktop-Host zusätzlich das Design wählen.
- Das System-Widget zeigt zusätzlich die Temperatur der heißesten
  ACPI-Thermalzone, sofern das Gerät eine meldet; im Zahnrad-Menü lässt sie
  sich wie die übrigen Werte ein- und ausschalten, und ohne verwertbare Zone
  entfällt die Kachel.
- Der Desktop-Host ist neu gestaltet: klarere Karten, überarbeitete
  Wiedergabesteuerung und ein kompakteres Fenster.
- Für den Desktop-Host gibt es mehrere Farbdesigns; die Auswahl wird gespeichert
  und bleibt nach einem Neustart erhalten.
- Das Fenster skaliert auf Monitoren mit unterschiedlicher Skalierung korrekt
  und bleibt es auch nach dem Verschieben zwischen Bildschirmen.

### Neu in 1.3.0

- Das System-Widget zeigt in der mittleren Größe die GPU-Auslastung; gemessen
  wird die höchste Engine je Adapter, im Leerlauf erscheint 0 % statt eines
  Strichs, und die Detailzeile nennt den belegten Grafikspeicher.
- Der Stift im System-Widget und im Desktop-Host blendet CPU, Arbeitsspeicher,
  GPU und Akku einzeln ein und wieder aus; die Auswahl wird gespeichert, und
  ohne GPU oder Akku bleibt der jeweilige Schalter deaktiviert.
- Fehlgeschlagene Updates meldet der Desktop-Host nach dem Neustart und bietet
  einen erneuten Versuch an; Releases mit mehreren MSIX-Paketen lehnt der
  Updater ab.
- Sideloading-Releases werden jetzt automatisch gebaut, signiert und an das
  GitHub-Release gehängt; weil derselbe Schlüssel weiterverwendet wird,
  installieren vorhandene Kopien das Update ohne neuen Zertifikatsimport.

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

- Store-Fassung: die Widgets „Jetzt läuft“ und „System“ für das
  Widgets-Board und – wo Windows es anbietet – den Sperrbildschirm.
- Desktop-Host mit Zurück, Play/Pause und Weiter, Cover sowie einem
  Lautstärkeregler mit Prozentwert, Gerätenamen und Stummschaltung.
- Keine Konten, keine Cloud, keine Telemetrie, keine Werbung: alles bleibt
  auf dem Gerät.
