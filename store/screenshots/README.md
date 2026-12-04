# Store-Screenshots

Ablage: `store\screenshots\<sprache>\<sprache>-<NN>-<motiv>.png`, zum Beispiel
`store\screenshots\de\de-01-board.png`.

Anforderungen des Store: mindestens ein Screenshot, höchstens zehn, PNG,
1366 × 768 bis 3840 × 2160, maximal 50 MB, deutsche Oberfläche. Keine
Fensterrahmen anderer Apps oder Betriebssysteme, keine zusätzlichen Logos,
Icons oder Werbetexte im Bild, und nur die aktuelle Version zeigen. Empfohlen
sind vier bis sechs; dieser Plan liefert sechs. `CheckStoreScreenshots.ps1`
verlangt standardmäßig alle sechs Motive.

Die Bilder aus `Assets\*Screenshot*.png` (Widget-Picker, 300 × 304) sind zu
klein für das Store-Listing und zählen nicht.

## Motive (sechs je Sprache)

| Datei | Motiv |
| --- | --- |
| `de-01-board.png` | Widgets-Board mit „Jetzt läuft“ und „System“ |
| `de-02-jetzt-laeuft.png` | „Jetzt läuft“ mittel mit Cover, Titel, Interpret |
| `de-03-system.png` | „System“ mittel mit CPU, RAM, GPU und, falls vorhanden, Akku |
| `de-04-sperrbildschirm.png` | Sperrbildschirm-Einstellungen mit hinzugefügtem Widget |
| `de-05-desktop-host.png` | Desktop-Host mit Wiedergabe- und Systemkarte |
| `de-06-lautstaerke.png` | Lautstärkeregler mit Prozentwert, Gerätenamen, Stumm |

In der Reihenfolge `01` bis `06` hochladen, damit das Listing mit dem Board
beginnt. Bietet der Windows-Build keine Sperrbildschirm-Widgets, Motiv 4
weglassen; dann `CheckStoreScreenshots.ps1 -SkipLockScreen` verwenden und fünf
Bilder hochladen. Der Store verlangt nur eines.

## Aufnehmen

1. Die **Sideloading-Fassung** derselben Version bauen und installieren
   (`Build.ps1`, danach `Install.ps1` als Administrator). Das Store-Paket ist
   unsigniert und lässt sich ohne lokale Testsigatur nicht installieren; die
   Oberfläche ist identisch. Der Update-Banner darf nicht im Bild sein – die
   installierte Version muss die neueste sein, sonst vorher aktualisieren.
2. Bildschirmauflösung mindestens 1366 × 768, besser 1920 × 1080; Skalierung
   100 %, damit die Bilder scharf sind.
3. Screenshot-Werkzeug auf ein Fenster oder einen Bereich von mindestens
   1366 × 768 einstellen (z. B. Snipping Tool im Rechteckmodus).
4. Motive 1–3: **Win+W**, beide Widgets hinzufügen, Größen wie oben, aufnehmen.
   Für Motiv 1 das Board möglichst nur mit diesen beiden Widgets zeigen.
5. Motiv 4: **Einstellungen → Personalisierung → Sperrbildschirm → Widgets**.
6. Motive 5–6: Desktop anzeigen, den Host wie gewünscht verschieben, Lautstärke
   über den Regler ändern; für „Stumm“ das Lautsprecher-Symbol nutzen.
7. Bilder unter den Namen oben ablegen und prüfen:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\CheckStoreScreenshots.ps1
```

Nach einer neuen Einreichung zusätzlich gegen das Live-Listing prüfen:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\CheckStoreScreenshots.ps1 -StoreId 9XXXXXXXXXX
```

Immer den kompletten Satz aller Sprachen hochladen, nie eine Mischung; das
Listing zeigt die alten Bilder, bis die Einreichung zertifiziert und
veröffentlicht ist.
