# Store-Listing (Deutsch)

Diese Texte werden in Partner Center unter **Store-Listing → Deutsch (Deutschland)**
eingetragen. Das Paket deklariert nur `de-DE`; ein englisches Listing gehört zu
einer späteren Version mit englischer Oberfläche.

Die Felder sind als reiner Text vorbereitet: keine Markdown-Zeichen, keine
Nummerierung und keine Aufzählungszeichen. Absätze sind im Beschreibungsfeld
erlaubt; Features, Keywords und Anforderungen zeilenweise einfügen.

## Produktname

Eigene Widgets

> Der Name muss in Partner Center reserviert sein und eindeutig sein. Weicht der
> reservierte Name ab, auch das `DisplayName` im Manifest und den Namen unten
> anpassen – Store-Seite und App sollen gleich heißen.

## Kurzbeschreibung (max. 270 Zeichen)

Zwei eigene Widgets für Windows 11: „Jetzt läuft“ zeigt Titel, Interpret und
Cover der Wiedergabe, „System“ zeigt CPU, Arbeitsspeicher, GPU (mittlere Größe)
und Akku. Dazu ein schlanker Desktop-Host mit Wiedergabesteuerung und
Lautstärkeregler.

## Beschreibung

Eigene Widgets bringt zwei schlanke Widgets auf das Windows-11-Widgets-Board und – sofern die installierte Windows-Version es anbietet – auf den Sperrbildschirm.

Jetzt läuft:
Titel, Interpret, Album und Cover der gerade laufenden Wiedergabe. Die Daten kommen über die System-Mediensteuerung (GSMTC); das Cover wird direkt im Widget eingebettet. Es gibt keinen Server und keinen Upload; die Store-Fassung enthält keinen Netzwerkcode und keinen Updater.

System:
CPU-Auslastung, belegter und gesamter Arbeitsspeicher, in der mittleren Größe die GPU-Auslastung mit belegtem Grafikspeicher sowie der Akkustand mit Ladezustand und Netzbetrieb. Auf Geräten ohne Akku entfällt die Akku-Zeile automatisch.

Beide Widgets unterstützen die kleine Größe und sind damit für den Sperrbildschirm geeignet, wenn Windows dort Widgets anbietet. Sie passen sich automatisch an das helle oder dunkle Systemdesign an.

Einstellungen:
Das Zahnrad im System-Widget blendet CPU, Arbeitsspeicher, GPU (mittlere Größe) und Akku einzeln ein und wieder aus; die Auswahl wird gespeichert. Im Desktop-Host öffnet dasselbe Zahnrad zusätzlich die Design-Auswahl.

Desktop-Host:
Derselbe Host zeigt die Karten optional direkt auf dem Desktop: Wiedergabe mit Zurück, Play/Pause und Weiter, Cover und Metadaten sowie ein Lautstärkeregler mit Prozentwert, dem Namen des aktiven Ausgabegeräts und Stummschaltung. Der Host ist randlos, ohne Taskleisten- oder Alt-Tab-Eintrag, lässt sich ziehen, rastet nahe der Bildschirmmitte ein und erscheint nur, solange der Desktop im Vordergrund ist.

Sprache:
Die Oberfläche ist derzeit deutsch.

Datenschutz:
Alles bleibt auf dem Gerät: keine Konten, keine Cloud, keine Telemetrie, keine Werbung und keine Netzwerkzugriffe. Medienmetadaten, Systemwerte und Lautstärkepegel werden ausschließlich lokal gelesen und angezeigt.

## Features (max. 20, je max. 200 Zeichen)

> Eine Zeile pro Feature einfügen; keine Nummerierung oder Aufzählungszeichen.

Widget „Jetzt läuft“ für das Windows-11-Widgets-Board
Titel, Interpret und Album der laufenden Wiedergabe
Cover direkt im Widget, ohne Netzwerkzugriff
Widget „System“ mit CPU-, RAM- und GPU-Auslastung (mittlere Größe)
Akkustand mit Ladezustand und Netzbetrieb
Ohne Akku entfällt die Akku-Zeile automatisch
Beide Widgets in klein und mittel, klein ist sperrbildschirm-tauglich
Passt sich an helles und dunkles Systemdesign an
Desktop-Host mit derselben Wiedergabe-Karte
Wiedergabesteuerung: Zurück, Play/Pause, Weiter
Lautstärkeregler mit Prozentwert und Stummschaltung
Anzeige des aktiven Ausgabegeräts
Host frei positionierbar, rastet an der Bildschirmmitte ein
Ereignisgesteuerte Medienaktualisierung statt Sekunden-Polling
Systemwerte nur bei sichtbarem Desktop, sonst pausiert der Timer
Keine Konten, keine Cloud, keine Telemetrie, keine Werbung
GPU-Auslastung (mittlere Größe) mit belegtem Grafikspeicher
Einstellungssymbol: CPU, RAM, GPU und Akku einzeln ein- und ausblenden, im Desktop-Host zusätzlich das Design wählen; beide merken sich ihre Auswahl getrennt
Randlos ohne Taskleisten- und Alt-Tab-Eintrag; Klicks bedienen die Widgets ohne Fokuswechsel
Sauberer Leerzustand „Keine Wiedergabe“, wenn kein Player läuft

## Keywords (max. 7, je max. 40 Zeichen)

> Eine Zeile pro Keyword einfügen; keine Nummerierung.

Widget
Widgets
Windows 11
Sperrbildschirm
Wiedergabe
Systemwerte
Lautstärke

## Was ist neu in dieser Version

> Bei der ersten Einreichung bleibt dieses Feld in Partner Center leer. Ab dem
> ersten Update steht hier der Text aus `.github\windows-release-notes.md`
> (Abschnitt `### Neu in <version>`), höchstens 1.500 Zeichen. Für die erste
> Einreichung (1.3.1) gibt es deshalb keinen Text.
>
> Für die nächste Einreichung (1.3.2) diesen Text einfügen:
>
> Im Desktop-Host lässt sich das gewählte Design optional auf die Karten im
> Windows-Board und auf dem Sperrbildschirm übertragen; standardmäßig bleiben
> dort das Systemdesign und das bisherige Verhalten erhalten. Bei vier
> sichtbaren Systemwerten bleiben die Beschriftungen im Board einzeilig:
> „Arbeitsspeicher“ wird zu „RAM“. Im Board wechseln die Detailzeilen von CPU
> und Arbeitsspeicher ab drei sichtbaren Werten auf ihre kurze Form, die
> GPU-Zeile lässt bei vier Werten „VRAM“ weg. Die Temperaturanzeige wurde
> entfernt: Das System-Widget und der Desktop-Host zeigen keine Temperatur
> mehr; die ACPI-Thermalzone war kein verlässlicher Messwert für die CPU. Für 1.3.2 wird der
> Abschnitt `### Neu in 1.3.2` aus den Release Notes eingefügt.

## Zusätzliche Systemanforderungen

> Eine Zeile pro Anforderung einfügen; keine Aufzählungszeichen.

Windows 11, Build 22621 (22H2) oder neuer
x64-Prozessor
Windows-11-Widgets-Board (Win+W); Sperrbildschirm-Widgets nur, wenn die installierte Windows-Version sie anbietet
Für „Jetzt läuft“: ein Player mit System-Mediensteuerung (z. B. Spotify, Windows Media Player, Edge)

## Copyright und Markenhinweise

© 2026 Noah (github.com/NHoart). Alle Rechte vorbehalten.

## Support-Kontakt

https://github.com/NHoart/WinWidget/issues

## Website

https://github.com/NHoart/WinWidget

## Datenschutzrichtlinie

https://github.com/NHoart/WinWidget/blob/main/store/privacy.md
