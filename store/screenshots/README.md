# Store-Screenshots

Ablage: `store\screenshots\<sprache>\<sprache>-<NN>-<motiv>.png`, zum Beispiel
`store\screenshots\de\de-01-board.png`.

Anforderungen: PNG, mindestens 1366 × 768, deutsche Oberfläche, keine Fenster
anderer Apps oder anderer Betriebssysteme, mindestens ein Bild. Die Bilder aus
`Assets\*Screenshot*.png` (Widget-Picker, 300 × 304) sind zu klein für das
Store-Listing und zählen nicht.

## Motive (sechs je Sprache)

| Datei | Motiv |
| --- | --- |
| `de-01-board.png` | Widgets-Board mit „Jetzt läuft“ und „System“ |
| `de-02-jetzt-laeuft.png` | „Jetzt läuft“ mittel mit Cover, Titel, Interpret |
| `de-03-system.png` | „System“ mittel mit CPU, RAM, GPU und Akku |
| `de-04-sperrbildschirm.png` | Sperrbildschirm-Einstellungen mit hinzugefügtem Widget |
| `de-05-desktop-host.png` | Desktop-Host mit Wiedergabe- und Systemkarte |
| `de-06-lautstaerke.png` | Lautstärkeregler mit Prozentwert, Gerätenamen, Stumm |

## Aufnehmen

1. Store-Paket bauen (`Build.ps1 -Store`), installieren und anmelden; für das
   Listing muss die installierte Fassung der Einreichung entsprechen.
2. Screenshot-Werkzeug auf ein Fenster oder einen Bereich von mindestens
   1366 × 768 einstellen (z. B. Snipping Tool im Rechteckmodus).
3. Motive 1–3: **Win+W**, beide Widgets hinzufügen, Größen wie oben, aufnehmen.
4. Motiv 4: **Einstellungen → Personalisierung → Sperrbildschirm → Widgets**.
5. Motive 5–6: Desktop anzeigen, den Host wie gewünscht verschieben, Lautstärke
   über den Regler ändern; für „Stumm“ das Lautsprecher-Symbol nutzen.
6. Bilder unter den Namen oben ablegen und prüfen:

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
