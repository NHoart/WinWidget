# Store-Screenshots

Ablage: `store\screenshots\<sprache>\<sprache>-<NN>-<motiv>.png`, zum Beispiel
`store\screenshots\de\de-01-board.png`.

Anforderungen des Store: mindestens ein Screenshot, höchstens zehn, PNG,
1366 × 768 bis 3840 × 2160, maximal 50 MB, deutsche Oberfläche. Keine
Fensterrahmen anderer Apps oder Betriebssysteme, keine zusätzlichen Logos,
Icons oder Werbetexte im Bild, und nur die aktuelle Version zeigen. Empfohlen
sind vier bis sechs; dieser Plan liefert sechs. `CheckStoreScreenshots.ps1`
verlangt standardmäßig alle sechs Motive.

Die vier Aufnahmen mit sichtbarer System-Karte (`de-01`, `de-03`, `de-05`,
`de-06`) wurden am 6. Dezember 2026 mit der Sideloading-Fassung 1.3.2.0
ersetzt und mit `CheckStoreScreenshots.ps1` geprüft. Sie enthalten keine
Temperatur-Kachel mehr. `de-01` ist ein 1366 × 768-Ausschnitt des geöffneten
Boards mit beiden eigenen Karten (System und „Jetzt läuft“) und ohne
Fremd-Feeds; `de-03` ist das vollständige Board (1920 × 1032) mit der
System-Karte. `de-05` ist der vollständige Desktop-Host (1920 × 1032) bei
4 %, `de-06` ein 1366 × 768-Ausschnitt desselben Hosts bei 50 %. Die
bestehenden Aufnahmen `de-02` („Jetzt läuft“) und `de-04`
(Sperrbildschirm-Einstellungen) zeigen die System-Karte nicht und blieben
unverändert.

Die Tachoringe sind in allen vier System-Aufnahmen zu sehen: Jede Kennzahl
steht in einem Ring mit dem Wert als Text darin; die Bogenlänge zeigt den Wert
an (bei 0 % null). Submission 1 trägt seit dem 6. Dezember 2026 diesen Satz in
der Reihenfolge `de-01` bis `de-06`; die sechs Bildinhalte wurden nach dem
Neuladen per SHA256 bestätigt. Der aktuelle Stand steht unten, der ältere
Upload im [Beleg vom 5. Dezember](../cleanvm/2026-12-05-upload.md).

Die Bilder aus `Assets\*Screenshot*.png` (Widget-Picker, 300 × 304) sind zu
klein für das Store-Listing und zählen nicht.

## Stand nach dem Upload (6. Dezember 2026) und Veröffentlichung (7. Dezember 2026)

Submission 1 (`1152921505702597734`) trägt in `DesktopScreenshot1` bis
`DesktopScreenshot6` seit dem 6. Dezember 2026 den lokalen Satz in der
Reihenfolge `de-01` bis `de-06`. Eingereicht wird 1.3.2.0; die Listing-Seite
wurde nach dem Speichern neu geladen; die sechs angezeigten PNGs wurden aus den Data-URLs dekodiert und
byteweise gegen die lokalen Dateien geprüft. Alle sechs SHA256-Werte stimmten
überein.

| Slot | Lokale Datei | Bytes | SHA256 |
| --- | --- | ---: | --- |
| 1 | `de-01-board.png` | 366.727 | `458fb1484223e5d3ef97f3190e1278f7441f2f6908d010a22356b67aaf9820cd` |
| 2 | `de-02-jetzt-laeuft.png` | 1.198.332 | `960f32aa5a785a29c5b31aa92bf006122058e1d5b8104986d9bc4eb5572dddc6` |
| 3 | `de-03-system.png` | 1.114.245 | `2c2756cad44ec6364e96b28ccd553e41e48c0aee2bf2caeecca311f1a9d23750` |
| 4 | `de-04-sperrbildschirm.png` | 120.940 | `4f3dfeeb38d924b182399b675ea26c407efd6cedc63a34e8c3cf9e0e3c9c3666` |
| 5 | `de-05-desktop-host.png` | 1.765.700 | `e92d8d636399eed3354ded3843d55ce54eee22c1ab586f5cd8252192064d9c37` |
| 6 | `de-06-lautstaerke.png` | 873.068 | `ec0e48c126ddd9391fc1744fc6e26a05ed3227ed2982fc0f94cad65b5137c81b` |

Beim ersten Tausch blieben Paket, Listing-Texte und Submission-Optionen
unverändert. Am selben Tag folgte der vollständige
[Paket-Tausch auf 1.3.2.0](../cleanvm/2026-12-06-1.3.2.0-upload.md): Das Paket
wurde 1.3.2.0, Beschreibung und Features verloren die Temperatur, die sechs
Bilder blieben unverändert. Submission 1 wurde erneut übermittelt; die
Zertifizierung ist bestanden, und 1.3.2.0 ist seit dem 7. Dezember 2026
ca. 19:02 im Microsoft Store live (Last modified `12/07/2026`;
[Veröffentlichung](../README.md#veröffentlichung)).

Hinweis: Die Bilder zeigen die 1.3.2.0-Oberfläche ohne Temperatur-Kachel. Paket
und Listing sind inzwischen ebenfalls auf 1.3.2.0 beziehungsweise ohne
Temperatur; die sechs Screenshots sind unverändert der eingereichte Satz.

## Abgleich vor der Korrektur (5. Dezember 2026, historisch)

Die sechs Assets aus Submission 1 (`1152921505702597734`) wurden am
5. Dezember 2026 read-only über die `listingassets`-URLs des Exports von 17:28
geladen; die Original-Bytes liegen in
[`../cleanvm/partner-center-2026-12-05/`](../cleanvm/partner-center-2026-12-05/),
Ablauf und vollständige Hashes in
[`../cleanvm/2026-12-05-partner-center-vergleich.md`](../cleanvm/2026-12-05-partner-center-vergleich.md).
Verglichen wurde byteweise (SHA256) und pixelweise. Es wurde nichts geändert und
nichts hochgeladen. Die damaligen lokalen Dateien stammten vom 5. Dezember 2026:
`de-01`, `de-03`, `de-05` und `de-06` wurden um 19:28–19:29 geschrieben,
`de-02` um 14:51 und `de-04` um 14:43; dieser Stand wurde verglichen.

| Slot | Asset-ID | Upload | Lokale Datei | Ergebnis |
| --- | --- | --- | --- | --- |
| 1 | `3056413172809088682` | 1920 × 1080, SHA256 `9a8cff29…` | `de-01-board.png` (1920 × 1080, `c65f3687…`) | war ein anderes Bild; 100,00 % der Pixel wichen ab |
| 2 | `3019017212576722300` | 1366 × 900, SHA256 `4f3dfeeb…` | `de-02-jetzt-laeuft.png` (1920 × 1080, `960f32aa…`) | **falsches Motiv**: war byte-identisch mit Slot 4, also `de-04`; die lokale `de-02` war nicht eingereicht |
| 3 | `3047467795406947142` | 1920 × 1080, SHA256 `ba9ac6ca…` | `de-03-system.png` (1920 × 1080, `e9c4c3a9…`) | war ein anderes Bild; 2 Pixel gleich (99,9999 % abweichend) |
| 4 | `3002250068129712789` | 1366 × 900, SHA256 `4f3dfeeb…` | `de-04-sperrbildschirm.png` (1366 × 900, `4f3dfeeb…`) | **war byte- und pixelgleich** |
| 5 | `3017646823999482745` | 1920 × 1032, SHA256 `798e5959…` | `de-05-desktop-host.png` (1920 × 1032, `1fa8f55b…`) | war ein anderes Bild; 2 Pixel gleich (99,9999 % abweichend) |
| 6 | `3062620960138045454` | 1920 × 1032, SHA256 `6b095a2c…` | `de-06-lautstaerke.png` (1920 × 1032, `3702056e…`) | war ein anderes Bild; 2 Pixel gleich (99,9999 % abweichend) |

Damit enthielt Submission 1 zu diesem Zeitpunkt nicht den lokalen Satz in der
Reihenfolge `de-01` bis `de-06`: Slot 2 zeigte die Sperrbildschirm-Einstellungen
statt „Jetzt läuft“, die lokale `de-02` war nicht eingereicht, und fünf der
sechs Uploads entsprachen nicht der für ihren Slot vorgesehenen lokalen Datei.
Nach der Freigabe wurde der vollständige Satz am 5. Dezember 2026 hochgeladen
und Submission 1 erneut eingereicht; siehe
[`../cleanvm/2026-12-05-upload.md`](../cleanvm/2026-12-05-upload.md).

## Aufnahmegerät (geprüft am 5. Dezember 2026)

| | |
| --- | --- |
| Monitor | 1 × 1920 × 1080 (primär) |
| Skalierung | 100 % (96 DPI) |
| Arbeitsfläche | 1920 × 1080; Taskleiste im Bild nicht sichtbar (vom Board verdeckt bzw. unten weggeschnitten) |
| Design | dunkel (Windows und Apps) |
| Windows | 11, Build 26300.9974 (26H2) |
| Desktopsymbole | für die Aufnahme ausgeblendet, danach wieder eingeblendet |

Daraus folgt für die Aufnahme:

- **An Auflösung und Skalierung nichts ändern.** 1920 × 1080 bei 100 % erfüllt
  die Vorgabe und liefert scharfe Bilder. Nicht nachträglich skalieren, auch
  nicht „auf 1366 × 768 verkleinern“.
- **Vollbild ist 1920 × 1080** und damit mitten im erlaubten Bereich. Ausschnitte
  müssen mindestens 1366 × 768 Bildpunkte groß sein.
- **Board und Host belegen nur einen Teil des Bildschirms.** Ein Ausschnitt nur
  darum bleibt leicht unter 1366 px; deshalb die Desktopfläche daneben mit ins
  Bild nehmen, sonst reißt der Checker die Mindestgröße.
- **Die Taskleiste ist normalerweise sichtbar und 48 px hoch.** Für die Aufnahme die
  automatische Ausblendung einschalten (Einstellungen → Personalisierung →
  Taskleiste → Taskleistenverhalten → Taskleiste automatisch ausblenden) und
  danach zurückstellen; dann sind Vollbilder 1920 × 1080 ohne Leiste. Wer nichts
  umstellen will, schneidet unten 48 px weg; 1920 × 1032 bleibt gültig.
- **Desktopsymbole sind normalerweise sichtbar.** Für alle Motive ausblenden
  (Rechtsklick auf den Desktop → Ansicht → Desktopsymbole anzeigen), danach
  wieder einschalten.
  Fremde App-Symbole im Bild sind vermeidbare Marken und wirken unruhig.
- **Das Hintergrundbild ist ein Unsplash-Foto (optional).** Ein einfarbig
  dunkles Hintergrundbild hält die Bilder ruhiger und vermeidet fremde Motive;
  danach zurückstellen. Der Austausch ist nicht nötig, nur eine Empfehlung.
- **Sperrbildschirm-Widgets sind ab diesem Build verfügbar** (höchstens vier).
  Ob die Einstellungsseite den Abschnitt „Widgets“ zeigt, entscheidet über
  Motiv 4; sonst `-SkipLockScreen` verwenden und fünf Bilder hochladen.

Auf einem anderen Rechner vorher prüfen, ob mindestens 1366 × 768 bei 100 %
eingestellt sind; die Schritte gelten entsprechend.

## Motive (sechs je Sprache)

| Datei | Motiv | Bildbereich |
| --- | --- | --- |
| `de-01-board.png` | Widgets-Board mit beiden eigenen Karten (System und „Jetzt läuft“), ohne Fremd-Feeds | Ausschnitt 1366 × 768 |
| `de-02-jetzt-laeuft.png` | „Jetzt läuft“ mittel mit Titel, Interpret und Album | Board plus Desktop, ≥ 1366 × 768 |
| `de-03-system.png` | „System“ mittel mit CPU, RAM und GPU (ohne Akku auf diesem Gerät) | Vollbild 1920 × 1032 |
| `de-04-sperrbildschirm.png` | Sperrbildschirm-Einstellungen mit hinzugefügtem Widget | Inhaltsbereich der Einstellungen, ≥ 1366 × 768 |
| `de-05-desktop-host.png` | Desktop-Host mit Wiedergabe- und Systemkarte | Vollbild 1920 × 1032 |
| `de-06-lautstaerke.png` | Desktop-Host mit beiden Karten bei 50 % Lautstärke (de-05 zeigt 4 %); Prozentwert und Gerätename sichtbar | Ausschnitt 1366 × 768 |

In der Reihenfolge `01` bis `06` hochladen, damit das Listing mit dem Board
beginnt. Bietet der Windows-Build keine Sperrbildschirm-Widgets, Motiv 4
weglassen; dann `CheckStoreScreenshots.ps1 -SkipLockScreen` verwenden und fünf
Bilder hochladen. Der Store verlangt nur eines.

## Reproduzierbare Aufnahme (de-01 und de-06)

Die beiden geänderten Motive werden in **einem** PowerShell-Lauf erzeugt:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Capture-StoreScreenshots.ps1
```

Das Skript blendet das Einstellungsfenster aus, verschiebt Chrome, Freebuff und
andere sichtbare App-Fenster außerhalb des Bildschirms, öffnet ein vorhandenes,
aber verstecktes Board,
entfernt fremde Feed-Karten, wartet auf beide eigenen Karten und schreibt den
1366 × 768-Ausschnitt `de-01-board.png`. Danach verschiebt es das Board außerhalb des
Bildschirms, stellt den Host auf 50 % Lautstärke, schreibt den 1366 × 768-
Ausschnitt `de-06-lautstaerke.png` und stellt die vorherige Lautstärke,
Fensterpositionen, Board-Sichtbarkeit und Desktopsymbole wieder her. Vor der
Board-Aufnahme schließt es einen offenen Picker oder ein offenes Kontextmenü.
`de-03` und `de-05` sind eingefrorene Vollbild-Referenzen: Das Skript prüft
ihre Größe (1920 × 1032), überschreibt sie aber nie.

Voraussetzungen: installierte Sideloading-Fassung 1.3.2.0, ein geöffnetes
Board mit beiden eigenen Widgets in mittlerer Größe und ein laufender
Desktop-Host. Ist das Board nicht sichtbar, öffnet das Skript es einmal per
`Win+W`; gelingt auch das nicht, bricht es mit der klaren Meldung ab, dass das
Board mit beiden Karten geöffnet werden muss. Einzelne Motive lassen sich mit
`-Mode Board` oder `-Mode Host` aufnehmen. Das Skript signiert nichts, führt
keinen WACK-Lauf aus und lädt nichts hoch.

## Aufnehmen

Für die beiden geänderten Motive ist der Skript-Aufruf oben der kanonische
Weg. Die folgenden Schritte gelten für die eingefrorenen Vollbilder `de-03`
und `de-05` sowie für manuelle Nachaufnahmen.

1. **Auf die Zielversion aktualisieren.** Die Bilder gehören zur
   1.3.2.0-Einreichung; dafür muss die installierte Version passen.
   **Nicht 1.3.1.0 für neue 1.3.2-Aufnahmen verwenden**: 1.3.1 zeigt noch die
   entfernte Temperatur-Kachel. Submission 1 enthält seit dem 2026-12-06 das
   Paket 1.3.2.0 und diesen Bildsatz; siehe Hinweis im Abschnitt „Stand nach dem
   Upload“. Ist eine ältere Version installiert, am schnellsten
   `CustomWidgets.msix` aus der
   [Release v1.3.2](https://github.com/NHoart/WinWidget/releases/tag/v1.3.2)
   herunterladen und installieren:

   ```powershell
   Add-AppxPackage -Path "$env:USERPROFILE\Downloads\CustomWidgets.msix" -ForceApplicationShutdown
   ```

   Danach prüfen:

   ```powershell
   Get-AppxPackage CustomWidgets.WidgetProvider | Select-Object Name, Version, Status
   ```

   Erwartet: `1.3.2.0`, `Ok`. Danach den
   Desktop-Host über das Startmenü neu starten und das Widgets-Board einmal
   schließen und wieder öffnen, damit die Widgets die neue Fassung laden. Die
   Sideloading-Fassung zeigt dieselbe Oberfläche wie das Store-Paket, das ohne
   lokale Testsigatur nicht installierbar ist.

2. **Störungen ausschalten.** Benachrichtigungen stummschalten (Einstellungen →
   System → Benachrichtigungen → Nicht stören), fremde Fenster schließen und
   Desktopsymbole ausblenden; wer mag, setzt für die Aufnahme ein ruhiges,
   dunkles Hintergrundbild.

3. **Aufnehmen.** Vollbilder mit `Win+PrtScn`; das speichert ein PNG mit
   1920 × 1080 unter `C:\Users\<Name>\Pictures\Screenshots` und ändert den
   Fokus nicht. Bei ausgeblendeter Taskleiste die Maus von der unteren Kante
   wegbewegen, sonst klappt sie ins Bild. `Win+Shift+S` nimmt den Fokus und
   lässt Board und Host verschwinden; deshalb nur für Motiv 4 (Einstellungen)
   verwenden und den Ausschnitt im Snipping Tool als PNG speichern. Bei 100 %
   entspricht der Rahmen genau den Bildpunkten im fertigen Bild.

4. **Motive 1–3.** `Win+W` öffnen, über „Widgets hinzufügen“ (+) beide eigenen
   Widgets anheften und fremde Karten über „…“ (Weitere Optionen) entfernen:
   **Widget lösen** bei angehefteten Karten, **Widget ausblenden** bei festen
   Karten wie Wetter. Beide in mittlerer Größe („…“ → Größe → Mittel). Falls das
   Board Feeds zeigt, über das Zahnrad die Feed-Anzeige ausschalten, damit keine
   fremden Nachrichten im Bild stehen.
   Motiv 1 als 1366 × 768-Ausschnitt mit beiden Karten. Für Motiv 2 die
   System-Karte lösen und nur „Jetzt läuft“ stehen lassen, für Motiv 3
   umgekehrt und das Board als Vollbild (1920 × 1032) aufnehmen; so steht die
   jeweilige Karte im Mittelpunkt. Der Bildbereich bleibt mindestens
   1366 × 768 groß.

5. **Motiv 4.** Einstellungen → Personalisierung → Sperrbildschirm → Widgets;
   „Eigene Widgets“ in kleiner Größe hinzufügen. Das Fenster maximieren und nur
   den Inhaltsbereich ohne Titelleiste aufnehmen. Fehlt der Abschnitt „Widgets“,
   Motiv 4 überspringen.

6. **Motive 5–6.** Desktop anzeigen und den Host einblenden (Startmenü-Eintrag
   „Eigene Widgets“ zeigt ihn acht Sekunden, sonst Autostart abwarten). Host
   dorthin ziehen, wo die Karten vollständig zu sehen sind. Motiv 5 als
   Vollbild bei 4 % aufnehmen. Für Motiv 6 die Lautstärke auf 50 % stellen
   (oder stumm schalten) und einen 1366 × 768-Ausschnitt mit der Lautstärkezeile
   wählen; der Zustand muss sich klar von Motiv 5 unterscheiden. Die Taskleiste
   ist im Bild nicht sichtbar oder wird unten weggeschnitten.

7. **Zuschneiden.** In Paint oder im Snipping Tool nur **zuschneiden**, nicht
   „Größe ändern“. Als PNG speichern; ein umbenanntes JPEG erkennt der Checker
   nicht als PNG.

8. **Ablegen und prüfen.** Dateien unter den Namen oben in
   `store\screenshots\de\` speichern, dann:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\CheckStoreScreenshots.ps1
   ```

   Erwartete Ausgabe:

   ```text
   Store screenshots: ok (1 languages x 6 motifs, 1366x768 to 3840x2160, max 50 MB).
   ```

Stand der Aufnahmen: 6. Dezember 2026. Nach einer neuen Einreichung zusätzlich
gegen das Live-Listing prüfen:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\CheckStoreScreenshots.ps1 -StoreId 9XXXXXXXXXX
```

## Wenn der Checker meckert

| Meldung | Ursache und Abhilfe |
| --- | --- |
| `Missing folder ...\de` | Ordner fehlt (etwa in einem frischen Klon); `store\screenshots\de` anlegen. |
| `Missing screenshot ...` | Motiv fehlt oder heißt anders; Namen aus der Tabelle verwenden. |
| `... is 1280x720; the Store needs at least 1366x768` | Ausschnitt zu klein; größer aufnehmen, nicht hochskalieren. |
| `... is 3841x2160; the Store accepts at most 3840x2160` | Zu groß; bei 1920 × 1080 kann das nur durch Skalieren entstehen. |
| `Not a PNG file` | JPEG oder anderes Format; als PNG speichern. |

Immer den kompletten Satz aller Sprachen hochladen, nie eine Mischung; das
Listing zeigt die alten Bilder, bis die Einreichung zertifiziert und
veröffentlicht ist.
