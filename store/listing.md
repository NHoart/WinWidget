# Store-Listings (Deutsch und Englisch)

Die Texte werden in Partner Center unter **Store-Listing** eingetragen. Das
deutsche Listing (**Deutsch (Deutschland)**) heißt „Eigene Widgets“. Das
englische Listing (**Englisch (Vereinigte Staaten)**) ist eine zusätzliche
Listing-Sprache und heißt „Custom Widgets“; das Paket deklariert weiter nur
`de-DE`, und die Oberfläche bleibt deutsch. Die Namen stehen in
`store\store.config.json` (`productNames`); die Partner-Center-Schritte und der
Stand stehen in [README.md](README.md#englischer-store-name-custom-widgets).

Die Felder sind als reiner Text vorbereitet: keine Markdown-Zeichen, keine
Nummerierung und keine Aufzählungszeichen. Absätze sind im Beschreibungsfeld
erlaubt; Features, Keywords und Anforderungen zeilenweise einfügen.

Support-Kontakt, Website und Datenschutzrichtlinie stehen in Partner Center auf
der Eigenschaften-Seite und gelten für alle Sprachen; die Copyright-Zeile
gehört zum jeweiligen Listing.

## Deutsch (Deutschland)

### Produktname

Eigene Widgets

> Der Name muss in Partner Center reserviert sein und eindeutig sein. Für das
> deutsche Listing muss der reservierte Name zum `DisplayName` im Manifest
> passen, damit Store-Seite und App gleich heißen.

### Kurzbeschreibung (max. 270 Zeichen)

Zwei eigene Widgets für Windows 11: „Jetzt läuft“ zeigt Titel, Interpret und
Cover der Wiedergabe, „System“ zeigt CPU, Arbeitsspeicher, GPU (mittlere Größe)
und Akku. Dazu ein schlanker Desktop-Host mit Wiedergabesteuerung und
Lautstärkeregler.

### Beschreibung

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

### Features (max. 20, je max. 200 Zeichen)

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

### Keywords (max. 7, je max. 40 Zeichen)

> Eine Zeile pro Keyword einfügen; keine Nummerierung.

Widget
Widgets
Windows 11
Sperrbildschirm
Wiedergabe
Systemwerte
Lautstärke

### Was ist neu in dieser Version

> Bei der ersten Einreichung bleibt dieses Feld in Partner Center leer. Ab dem
> ersten Update steht hier der Text aus `.github\windows-release-notes.md`
> (Abschnitt `### Neu in <version>`), höchstens 1.500 Zeichen. Für die erste Einreichung (1.3.1) gibt es keinen Text. Text für `de-DE` in der nächsten Einreichung (1.3.5.0):
>
> Karten ein- und ausblenden: In den Einstellungen des Desktop-Hosts lassen sich die beiden Karten „Jetzt läuft“ und „System“ einzeln ein- und ausblenden. Die Auswahl wird gespeichert und bleibt nach einem Neustart erhalten; beide Karten dürfen aus sein.
> Eine ausgeblendete Karte behält ihren Platz, die andere Karte behält Größe und Position. „Format zurücksetzen“ setzt weiterhin nur Größe und Position zurück.
>
> In Submission 3 (1.3.4.0, 2026-12-20) gespeicherter Text für `de-DE`:
>
> Format zurücksetzen: In den Einstellungen des Desktop-Hosts setzen Sie die Widgets mit „Format zurücksetzen“ auf die Standardgröße und die Standardposition zurück; Ihre übrigen Einstellungen bleiben erhalten.
> Skalierung: Nach einer Remote-Desktop-Sitzung oder einer Änderung der Windows-Skalierung übernimmt der Desktop-Host die neue Skalierung und setzt Größe und Position neu, damit die Karten nicht mehr zusammengeschoben werden.
> Standardposition: Die Widgets starten jetzt mittig auf dem Hauptbildschirm – beim ersten Start, nach der Installation und nach „Format zurücksetzen“. Frei verschieben und das Einrasten an der Bildschirmmitte bleiben erhalten.

### Zusätzliche Systemanforderungen

> Eine Zeile pro Anforderung einfügen; keine Aufzählungszeichen.

Windows 11, Build 22621 (22H2) oder neuer
x64-Prozessor
Windows-11-Widgets-Board (Win+W); Sperrbildschirm-Widgets nur, wenn die installierte Windows-Version sie anbietet
Für „Jetzt läuft“: ein Player mit System-Mediensteuerung (z. B. Spotify, Windows Media Player, Edge)

### Copyright und Markenhinweise

© 2026 Noah (github.com/NHoart). Alle Rechte vorbehalten.

## Englisch (Vereinigte Staaten)

> Zusätzliche Store-Listing-Sprache, nicht im Paket: Die Oberfläche bleibt
> deutsch, das Paket deklariert nur `de-DE`. Der Produktname „Custom Widgets“
> wird in Partner Center unter **Product management → Manage app names**
> reserviert und im englischen Listing unter **Product name** gewählt (Stand
> 2026-12-15: in Submission 2 gespeichert und zur Zertifizierung übermittelt).
> Der installierte Name kommt aus dem
> Manifest und bleibt „Eigene Widgets“; der Beschreibungstext nennt das.
> Screenshots: dieselben sechs Bilder `store\screenshots\de\de-01` bis `de-06`,
> weil die Oberfläche deutsch ist.

### Product name

Custom Widgets

### Short description (max. 270 characters)

Two slim widgets for Windows 11: "Now Playing" shows the title, artist and cover of the current playback, "System" shows CPU, memory, GPU (medium size) and battery. Plus a desktop host with playback controls and a volume slider.

### Description

Custom Widgets brings two slim widgets to the Windows 11 Widgets Board and, where the installed Windows version offers them, to the lock screen.

The app interface is in German, and the app is listed in German as "Eigene Widgets": after installation it appears in the Start menu and in the widget picker as "Eigene Widgets".

Now Playing:
Title, artist, album and cover of the current playback. The data comes from the system media controls (GSMTC); the cover is embedded directly in the widget. There is no server and no upload; the Store version contains no network code and no updater.

System:
CPU usage, used and total memory, GPU usage with used graphics memory in the medium size, and the battery level with charging state and AC power. On devices without a battery the battery row hides automatically.

Both widgets support the small size and are therefore suitable for the lock screen where Windows offers widgets there. They follow the light or dark system theme automatically.

Settings:
The gear icon in the System widget shows and hides CPU, memory, GPU (medium size) and battery individually; the selection is saved. In the desktop host the same gear also opens the theme selection.

Desktop host:
The same host can show the cards directly on the desktop: playback with previous, play/pause and next, cover and metadata, and a volume slider with percentage, the name of the active output device and mute. The host is borderless, has no taskbar or Alt-Tab entry, can be dragged, snaps near the screen centre and appears only while the desktop is in the foreground.

Language:
The app interface is currently in German.

Privacy:
Everything stays on the device: no accounts, no cloud, no telemetry, no advertising and no network access. Media metadata, system values and volume levels are read and displayed locally only.

### Features (max. 20, max. 200 characters each)

> One line per feature; no numbering or bullets.

"Now Playing" widget for the Windows 11 Widgets Board
Title, artist and album of the current playback
Cover embedded directly in the widget, with no network access
"System" widget with CPU, RAM and GPU usage (medium size)
Battery level with charging state and AC power
Battery row hides automatically on devices without a battery
Both widgets in small and medium; the small size suits the lock screen
Follows the light and dark system theme
Desktop host with the same playback card
Playback controls: previous, play/pause, next
Volume slider with percentage and mute
Name of the active output device
Host freely positionable, snaps to the screen centre
Event-driven media updates instead of per-second polling
System values only while the desktop is visible; the timer pauses otherwise
No accounts, no cloud, no telemetry, no advertising
GPU usage (medium size) with used graphics memory
Settings icon: show or hide CPU, RAM, GPU and battery individually; choose the theme in the desktop host; both remember their selection separately
Borderless, with no taskbar or Alt-Tab entry; clicks operate the widgets without switching focus
Clean empty state "No playback" when no player is running

### Keywords (max. 7, max. 40 characters each)

> One line per keyword; no numbering.

Widget
Widgets
Windows 11
Lock screen
Now playing
System monitor
Volume

### What's new in this version

> Text für `en-US` in der nächsten Einreichung (1.3.5.0):
>
> Show or hide cards: In the desktop host settings, the two cards "Jetzt läuft" (Now playing) and "System" (System) can be shown or hidden separately. The choice is saved and stays after a restart; both cards may be off. A hidden card keeps its place, and the other card keeps its size and position. "Format zurücksetzen" (Reset layout) still resets only the size and position.
>
> Text gespeichert in Submission 3 (1.3.4.0, 2026-12-20) für `en-US`:
>
> Reset layout: In the desktop host settings, "Format zurücksetzen" (Reset layout) sets the widgets back to the default size and the default position; your other settings stay as they are.
> Scaling: After a Remote Desktop session or a change to the Windows display scaling, the desktop host adopts the new scaling and recalculates the size and position so the cards are no longer pushed together.
> Default position: The widgets now start centered on the primary screen - on first start, after installation and after "Format zurücksetzen". You can still drag them freely, and they still snap to the center of the screen.

### Additional system requirements

> One line per requirement; no bullets.

Windows 11, build 22621 (22H2) or later
x64 processor
Windows 11 Widgets Board (Win+W); lock screen widgets only if the installed Windows version offers them
For "Now Playing": a player that uses the system media controls (for example Spotify, Windows Media Player or Edge)

### Copyright and trademark info

© 2026 Noah (github.com/NHoart). All rights reserved.

## Support-Kontakt / Support contact

https://github.com/NHoart/WinWidget/issues

## Website

https://github.com/NHoart/WinWidget

## Datenschutzrichtlinie / Privacy policy

https://github.com/NHoart/WinWidget/blob/main/store/privacy.md
