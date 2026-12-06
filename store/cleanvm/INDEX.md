# Belege (Stand 2026-12-06)

Zugeordnet zu den Abschnitten [„Sauberes Gerät: Laufzeitnachweis“](../README.md#sauberes-gerät-laufzeitnachweis-2026-12-05) und [„Auftragsstand: fünf Punkte“](../README.md#auftragsstand-fünf-punkte).

| Datei | Belegt |
| --- | --- |
| `2026-12-05-blocked-run.txt` | Start blockiert: 207 Fehler `0x800711C7`, „Anwendungssteuerungsrichtlinie hat diese Datei blockiert“. |
| `2026-12-05-phase-a.txt` | Smart App Control aktiv: `VerifiedAndReputablePolicyState : 1`. |
| `2026-12-05-sac-policy.txt` | Blockierende Richtlinie 3077 `{0283ac0f-fff1-49ae-ada1-8a933130cad6}`, `WebExperience: NOT INSTALLED`. |
| `2026-12-05-phase-b.txt` | Lauf nach dem Abschalten: Prozess 7228, `provider.log`, COM `0x80040154`. |
| `2026-12-05-sandbox-desktop.jpg` | Gerenderte Karten im Bild: CPU 5 %, RAM 46 %, GPU 0 %. |
| `2026-12-05-deleted-copies.txt` | Alte Prüfkopien entfernt: `Test-Path` = False für `artifacts\release-1.2.9` und `artifacts\store\CustomWidgets-1.3.0.0.appx`. |
| `2026-12-05-status-check.txt` | Rohausgaben des Prüflaufs vom 2026-12-05: Prüfskripte, read-only Store-Abfrage, Löschpfade, Capability, Paket-Hash. |
| `2026-12-05-listing-export.csv` | Submission 1, Stand **vor** der Korrektur: sechs `DesktopScreenshot`-Felder mit sechs eindeutigen Asset-IDs (Export 17:28); durch `2026-12-05-listing-export-nach-upload.csv` überholt. |
| `2026-12-05-partner-center-vergleich.md` (Originale in `partner-center-2026-12-05/`) | Read-only-Abruf der sechs Assets aus Submission 1 (2026-12-05 19:36), Stand **vor** der Korrektur: Feld 2 und Feld 4 waren byte-identisch (1366 × 900, SHA256 `4f3dfeeb…`), der eigene Jetzt-läuft-Screenshot fehlte; nur Feld 4 entsprach der lokalen Datei, Felder 1/3/5/6 wichen damals ab. Durch `2026-12-05-upload.md` überholt. |
| `2026-12-05-upload.md` | Screenshot-Korrektur: Zertifizierung abgebrochen, sechs Slots ersetzt, Export und sechs Asset-Hashes geprüft, Submission 1 erneut übermittelt (`In certification`, Stand 2026-12-05); durch den Upload vom 2026-12-06 überholt. |
| `2026-12-06-upload.md` | Screenshot-Tausch: sechs alte Bilder entfernt, `de-01` bis `de-06` hochgeladen, gespeichert, nach dem Neuladen sechs SHA256-Abgleiche; Submission 1 erneut übermittelt (`In certification`, Stand 2026-12-06). |
| `2026-12-05-listing-export-nach-upload.csv` | Export nach dem Upload: `DesktopScreenshot1`–`6` mit sechs neuen Asset-IDs in der Reihenfolge der lokalen Dateien. |
| `2026-12-05-listing-export-nach-submit.csv` | Export nach der Übermittlung (20:36), byte-identisch mit dem Export nach dem Upload: die neuen Asset-IDs sind Teil von Submission 1. |
| [`../../scripts/Compare-StoreScreenshots.ps1`](../../scripts/Compare-StoreScreenshots.ps1) | Reproduziert den read-only Byte-/Pixelvergleich der sechs gespeicherten Partner-Center-Originale mit dem lokalen Satz; erwartet 6/6 wie dokumentiert, schreibt und lädt nichts hoch. |
