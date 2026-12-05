# Store-Screenshots

Ablage: `store\screenshots\<sprache>\<sprache>-<NN>-<motiv>.png`, zum Beispiel
`store\screenshots\de\de-01-board.png`.

Anforderungen des Store: mindestens ein Screenshot, höchstens zehn, PNG,
1366 × 768 bis 3840 × 2160, maximal 50 MB, deutsche Oberfläche. Keine
Fensterrahmen anderer Apps oder Betriebssysteme, keine zusätzlichen Logos,
Icons oder Werbetexte im Bild, und nur die aktuelle Version zeigen. Empfohlen
sind vier bis sechs; dieser Plan liefert sechs. `CheckStoreScreenshots.ps1`
verlangt standardmäßig alle sechs Motive.

Die sechs Aufnahmen wurden am 5. Dezember 2026 mit der Sideloading-Fassung
1.3.1.0 neu aufgenommen und mit `CheckStoreScreenshots.ps1` geprüft. Sie zeigen
die Temperatur-Kachel und das Zahnrad-Menü. Den Stand nach Upload und erneuter
Übermittlung beschreibt
[Stand nach der Korrektur](#stand-nach-der-korrektur-5-dezember-2026); Beleg
und Status stehen im [Upload-Beleg](../cleanvm/2026-12-05-upload.md) und im
[Auftragsstand](../README.md#auftragsstand-fünf-punkte). Der Abgleich unten
beschreibt den Stand **vor** der Korrektur und ist historisch.

Die Tachoringe sind in allen vier Aufnahmen mit sichtbarer System-Karte
(`de-01`, `de-03`, `de-05`, `de-06`) zu sehen: Jede Kennzahl steht in einem
Ring mit dem Wert als Text darin; die Bogenlänge zeigt den Wert an (bei 0 %
null). Für die Ringdarstellung sind diese vier Bilder damit nicht neu
aufzunehmen. Die abgelegten PNGs zeigen in der System-Karte allerdings noch
`TEMP` (in `de-01-board.png` zum Beispiel CPU 4 %, RAM 46 %, GPU 0 % und
`TEMP 17 °C`): Sie stammen von der Aufnahme am 5. Dezember 2026, die App
beschriftet seit dem Commit der Temperatur-Quelle `ACPI °C`. Submission 1
trägt deshalb noch `TEMP`; vor der nächsten Submission die vier Aufnahmen mit
sichtbarer System-Karte (`de-01`, `de-03`, `de-05`, `de-06`) neu aufnehmen
und mit `CheckStoreScreenshots.ps1` prüfen. `de-02` zeigt nur „Jetzt
läuft“; `de-04` zeigt die Sperrbildschirm-Einstellungen mit „Jetzt läuft“.
Beide zeigen die System-Karte nicht und bleiben von der Ringänderung
unberührt. Soll das Listing die System-Ringe auf dem Sperrbildschirm zeigen,
wäre `de-04` mit dem System-Widget statt „Jetzt läuft“ neu aufzunehmen; das
wäre eine spätere Aufnahme und Einreichung, nicht Teil der Korrektur vom
5. Dezember 2026.

Die Bilder aus `Assets\*Screenshot*.png` (Widget-Picker, 300 × 304) sind zu
klein für das Store-Listing und zählen nicht.

## Stand nach der Korrektur (5. Dezember 2026)

Submission 1 (`1152921505702597734`) trägt in `DesktopScreenshot1` bis
`DesktopScreenshot6` die lokalen Dateien in der Reihenfolge `de-01` bis
`de-06`; alle sechs Felder sind byte- und hashgleich (SHA256) mit den lokalen
Dateien. Nach dem Upload wurden die sechs Assets erneut abgerufen (HTTP 200)
und byteweise geprüft. Die neuen IDs der `listingassets`-URLs:

| Slot | Lokale Datei | Asset-ID im Export |
| --- | --- | --- |
| 1 | `de-01-board.png` | `3014206702902661881` |
| 2 | `de-02-jetzt-laeuft.png` | `3041854711610226281` |
| 3 | `de-03-system.png` | `3047629204228515579` |
| 4 | `de-04-sperrbildschirm.png` | `3010352445356449237` |
| 5 | `de-05-desktop-host.png` | `3010216903243715090` |
| 6 | `de-06-lautstaerke.png` | `3042793694233338925` |

Die sechs früheren IDs sind nicht mehr im Export enthalten. Beim Ersetzen
blieben Paket, Listing-Texte und Submission-Optionen unverändert; danach wurde
Submission 1 erneut übermittelt und steht wieder auf `In certification`.
Ablauf, Vollhashes und Export-Dateien stehen im
[Upload-Beleg](../cleanvm/2026-12-05-upload.md).

## Abgleich vor der Korrektur (5. Dezember 2026, historisch)

Die sechs Assets aus Submission 1 (`1152921505702597734`) wurden am
5. Dezember 2026 read-only über die `listingassets`-URLs des Exports von 17:28
geladen; die Original-Bytes liegen in
[`../cleanvm/partner-center-2026-12-05/`](../cleanvm/partner-center-2026-12-05/),
Ablauf und vollständige Hashes in
[`../cleanvm/2026-12-05-partner-center-vergleich.md`](../cleanvm/2026-12-05-partner-center-vergleich.md).
Verglichen wurde byteweise (SHA256) und pixelweise. Es wurde nichts geändert und
nichts hochgeladen. Die lokalen Dateien stammen vom 5. Dezember 2026:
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
| Arbeitsfläche | 1920 × 1080; Taskleiste für die Aufnahme ausgeblendet, danach wieder eingeblendet |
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
| `de-01-board.png` | Widgets-Board mit „Jetzt läuft“ und „System“ | Vollbild 1920 × 1080 |
| `de-02-jetzt-laeuft.png` | „Jetzt läuft“ mittel mit Titel, Interpret und Album | Board plus Desktop, ≥ 1366 × 768 |
| `de-03-system.png` | „System“ mittel mit CPU, RAM, GPU, ACPI und, falls vorhanden, Akku | Board plus Desktop, ≥ 1366 × 768 |
| `de-04-sperrbildschirm.png` | Sperrbildschirm-Einstellungen mit hinzugefügtem Widget | Inhaltsbereich der Einstellungen, ≥ 1366 × 768 |
| `de-05-desktop-host.png` | Desktop-Host mit Wiedergabe- und Systemkarte | Vollbild 1920 × 1032 |
| `de-06-lautstaerke.png` | Lautstärkeregler mit Prozentwert, Gerätenamen, Stumm; Desktop-Host mit beiden Karten | Vollbild, bei Bedarf zugeschnitten |

In der Reihenfolge `01` bis `06` hochladen, damit das Listing mit dem Board
beginnt. Bietet der Windows-Build keine Sperrbildschirm-Widgets, Motiv 4
weglassen; dann `CheckStoreScreenshots.ps1 -SkipLockScreen` verwenden und fünf
Bilder hochladen. Der Store verlangt nur eines.

## Aufnehmen

1. **Auf die Einreichungsversion aktualisieren.** Eingereicht wird 1.3.1.0;
   die installierte Version muss dazu passen. Ist eine ältere Version
   installiert, am schnellsten `CustomWidgets.msix` aus der
   [Release v1.3.1](https://github.com/NHoart/WinWidget/releases/tag/v1.3.1)
   herunterladen und installieren (das Release entsteht erst mit dem Tag
   `v1.3.1`; bis dahin das lokal gebaute `CustomWidgets.msix` verwenden):

   ```powershell
   Add-AppxPackage -Path "$env:USERPROFILE\Downloads\CustomWidgets.msix" -ForceApplicationShutdown
   ```

   Das Release-Zertifikat ist bereits vertraut. Alternativ bietet der
   Desktop-Host das Update im Banner an, sobald die tägliche Prüfung fällig ist;
   der Zeitpunkt der letzten Prüfung überlebt einen Neustart, das kann also bis
   zu 24 Stunden dauern. Danach prüfen:

   ```powershell
   Get-AppxPackage CustomWidgets.WidgetProvider | Select-Object Name, Version, Status
   ```

   Erwartet: `1.3.1.0`, `Ok`. Der Update-Banner muss danach verschwunden sein;
   erscheint er weiterhin, ist die Installation nicht durchgelaufen und die
   Bilder wären veraltet. Danach den Desktop-Host über das Startmenü neu starten
   und das Widgets-Board einmal schließen und wieder öffnen, damit die Widgets
   die neue Fassung laden. Die Sideloading-Fassung zeigt dieselbe Oberfläche wie
   das Store-Paket, das ohne lokale Testsigatur nicht installierbar ist.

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
   Motiv 1 als Vollbild mit beiden Karten. Für Motiv 2 die System-Karte lösen
   und nur „Jetzt läuft“ stehen lassen, für Motiv 3 umgekehrt; so steht die
   jeweilige Karte im Mittelpunkt. Der Bildbereich bleibt mindestens
   1366 × 768 groß.

5. **Motiv 4.** Einstellungen → Personalisierung → Sperrbildschirm → Widgets;
   „Eigene Widgets“ in kleiner Größe hinzufügen. Das Fenster maximieren und nur
   den Inhaltsbereich ohne Titelleiste aufnehmen. Fehlt der Abschnitt „Widgets“,
   Motiv 4 überspringen.

6. **Motive 5–6.** Desktop anzeigen und den Host einblenden (Startmenü-Eintrag
   „Eigene Widgets“ zeigt ihn acht Sekunden, sonst Autostart abwarten). Host
   dorthin ziehen, wo die Karten vollständig zu sehen sind. Für Motiv 6 die
   Lautstärke über den Regler ändern; für „Stumm“ das Lautsprechersymbol
   verwenden. Als Vollbild aufnehmen; die Taskleiste ist dann ausgeblendet oder
   wird unten weggeschnitten.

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

Stand der Aufnahmen: 5. Dezember 2026. Nach einer neuen Einreichung zusätzlich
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
