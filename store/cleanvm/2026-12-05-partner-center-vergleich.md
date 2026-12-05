# Partner-Center-Screenshots: read-only Abruf und Vergleich (2026-12-05 19:36)

**Historischer Beleg:** Dieser Vergleich beschreibt den Stand **vor** der
Screenshot-Korrektur. Der korrigierte Upload und die erneute Einreichung stehen
in [`2026-12-05-upload.md`](2026-12-05-upload.md); der aktuelle Status steht
ausschließlich im
[Auftragsstand](../README.md#auftragsstand-fünf-punkte).

Read-only-Abruf der sechs Screenshot-Assets aus Submission 1
(`1152921505702597734`, Listing `1152922700031276661`) über die im Export
`2026-12-05-listing-export.csv` verzeichneten `listingassets`-IDs. Abruf mit der
angemeldeten Browser-Sitzung, ausschließlich GET; die gespeicherten Bytes wurden
anschließend mit `cache: no-store` erneut geladen und waren identisch. Es wurde
nichts hochgeladen, geändert oder gelöscht. Die abgerufenen Original-Bytes
liegen unverändert in `partner-center-2026-12-05/`.

## Abruf

| Feld | Asset-ID | Bytes | Maße | SHA256 | Abruf |
| --- | --- | --- | --- | --- | --- |
| `DesktopScreenshot1` | 3056413172809088682 | 1.204.035 | 1920×1080 | `9a8cff29b639db74f54aad2607228302378ed6d0c8099a7cd79438fd14d78451` | 200, `image/png` |
| `DesktopScreenshot2` | 3019017212576722300 | 120.940 | 1366×900 | `4f3dfeeb38d924b182399b675ea26c407efd6cedc63a34e8c3cf9e0e3c9c3666` | 200, `image/png` |
| `DesktopScreenshot3` | 3047467795406947142 | 1.202.149 | 1920×1080 | `ba9ac6ca9215cadfbc8615166fecded64d952d6bb00d9f7feb0b6f5ab5e3243d` | 200, `image/png` |
| `DesktopScreenshot4` | 3002250068129712789 | 120.940 | 1366×900 | `4f3dfeeb38d924b182399b675ea26c407efd6cedc63a34e8c3cf9e0e3c9c3666` | 200, `image/png` |
| `DesktopScreenshot5` | 3017646823999482745 | 1.765.905 | 1920×1032 | `798e5959984dc541db8589f3efd57636d3f4352233177fe8e696fa2bb0c426b1` | 200, `image/png` |
| `DesktopScreenshot6` | 3062620960138045454 | 1.765.992 | 1920×1032 | `6b095a2c53bef312c22d1aabc7273fa3dcf58b4c07c1d0441ed1d54dba1a0956` | 200, `image/png` |

## Vergleich mit `store\screenshots\de`

Vergleich byteweise (SHA256) und pixelweise (RGB, 0–255, bei gleichen Maßen;
Anteil gleicher bzw. abweichender Pixel). Reproduzierbar mit
[`../../scripts/Compare-StoreScreenshots.ps1`](../../scripts/Compare-StoreScreenshots.ps1):
read-only, prüft SHA256 und RGB-Pixel und erwartet das dokumentierte Ergebnis
(6/6).

| Feld | Lokale Datei | Lokal Bytes | Lokal Maße | Lokal SHA256 | Gleich | Abweichende Pixel |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `de-01-board.png` | 208.808 | 1920×1080 | `c65f36870274495189fd763bf567cb4436cd800964be08e523cfe1c775db298d` | nein | 100,00 % (kein gleiches Pixelpaar) |
| 2 | `de-02-jetzt-laeuft.png` | 1.198.332 | 1920×1080 | `960f32aa5a785a29c5b31aa92bf006122058e1d5b8104986d9bc4eb5572dddc6` | nein | Maße abweichend (1366×900) |
| 3 | `de-03-system.png` | 268.619 | 1920×1080 | `e9c4c3a918aafd1d736b99a83fa329e5512cb0007ba2a7c0b1e8d3eba6577bfe` | nein | 99,9999 % (2 Pixel gleich) |
| 4 | `de-04-sperrbildschirm.png` | 120.940 | 1366×900 | `4f3dfeeb38d924b182399b675ea26c407efd6cedc63a34e8c3cf9e0e3c9c3666` | **ja** | 0,00 % |
| 5 | `de-05-desktop-host.png` | 130.269 | 1920×1032 | `1fa8f55b06b3c073986c6c1b269cb2367a10b952981b6d1015ca05b2d4beb0b3` | nein | 99,9999 % (2 Pixel gleich) |
| 6 | `de-06-lautstaerke.png` | 129.447 | 1920×1032 | `3702056e0a440e95c003b976ee1b5bbf24e688b1856d18b644b1f057dabeb517` | nein | 99,9999 % (2 Pixel gleich) |

## Befund (Stand vor der Korrektur)

- **Feld 2 und Feld 4 waren byte-identisch** (gleiche Asset-Bytes, SHA256
  `4f3dfeeb…`, 1366×900). Beide zeigten „Personalisierung › Sperrbildschirm“;
  der eigene Screenshot des Widgets „Jetzt läuft“ fehlte dadurch im damals
  eingereichten Satz, „Sperrbildschirm“ war doppelt.
- Nur Feld 4 entsprach der lokalen Datei. Felder 1, 3, 5 und 6 zeigten andere
  Aufnahmen als die lokalen Dateien; 99,9999 % der Pixel unterschieden sich
  (gerundet 100,00 %), es waren also nicht dieselben Bilder in anderer
  Komprimierung. Slot 1 hatte kein gleiches Pixelpaar.
- Feld 2 (1366×900) konnte schon von den Maßen her nicht die lokale
  `de-02-jetzt-laeuft.png` (1920×1080) sein.
- Die lokalen Dateien waren der zuletzt aufgenommene Satz aus dem Arbeitsbaum
  (`de-01`, `de-03`, `de-05`, `de-06` geschrieben 19:28–19:29, `de-02` 14:51,
  `de-04` 14:43); der eingereichte Satz entsprach nicht dem damaligen lokalen
  Stand (Upload-Zeitpunkt nicht gemessen).
- Die frühere Angabe „keine fehlende oder doppelte Datei“ (Listing-API) war
  damit **widerlegt**: sechs Felder waren belegt, aber nur fünf verschiedene
  Motive; die Reihenfolge `de-01` bis `de-06` war nicht eingehalten.

## Grenzen

- Abruf erfolgte über die angemeldete Browser-Sitzung auf
  `partner.microsoft.com`; ein Partner-Center-API-Token liegt nicht vor.
- Die Store-Seite war zum Abrufzeitpunkt nicht öffentlich (`In certification`);
  der Live-Abgleich nach der Veröffentlichung bleibt offen.
- Es wurde nichts hochgeladen oder korrigiert (Auftrag: read-only).
