# Microsoft Store

Status: **vorbereitet, nicht eingereicht.** Build, Identitäts-Injektion,
Unterlagen und Prüfskripte sind fertig; es gibt noch keine Store-ID und keinen
Eintrag im Store.

| | |
| --- | --- |
| Paketversion | 1.2.9.0 |
| Store-Paket | `artifacts\store\CustomWidgets-<Version>.appx` (unsigniert) |
| Test-Paket | `artifacts\store\CustomWidgets-test-<Version>.appx` (nur zum Testen) |
| Artefakt | `CustomWidgets-appx` bzw. `CustomWidgets-appx-test` (30 Tage) |
| Sprachen | `de-DE` (Paket und Listing) |
| Architektur | x64, Windows 11 ab Build 22621 |
| Signatur | keine lokale Signatur, der Store signiert das Paket |
| Startmenü | Eintrag vorhanden (kein `AppListEntry="none"`) |
| Workflow | [`.github/workflows/windows-store.yml`](../.github/workflows/windows-store.yml) |
| Release Notes | [`.github/windows-release-notes.md`](../.github/windows-release-notes.md) |

## So unterscheidet sich die Store-Fassung

| | Sideloading | Store (MSIX) |
| --- | --- | --- |
| Signatur | selbstsigniertes Entwicklungszertifikat | der Store signiert |
| Updates | eigener Updater: tägliche GitHub-Release-Prüfung, Angebot im Desktop-Host | automatisch über den Store |
| Identität | `CN=CustomWidgets Development` | Partner Center (`CN=<GUID>`) |
| Start mit Windows | StartupTask | StartupTask (unverändert) |
| Logs | `%LOCALAPPDATA%\CustomWidgets\logs` | gleicher Pfad, im paketierten LocalCache |
| Startmenü | Eintrag vorhanden | Eintrag vorhanden |

Die Store-Fassung hat keinen Selbstupdater und keine Updates-Oberfläche:
Der Store-Build kompiliert Update-Prüfung und Installer aus (`STORE_BUILD`,
gesetzt von `Build.ps1 -Store`) und erzeugt das Fenster-XAML ohne Banner aus
`DesktopHostWindow.xaml`; `Verify-Appx.ps1` prüft, dass das Paket weder
`api.github.com` noch `UpdateBanner`/`Update verfügbar` enthält.
`globalMediaControl` ist eine eingeschränkte Capability und wird bei der
Einreichung begründet.

## Angaben für Partner Center

| Angabe | Eintrag | Quelle |
| --- | --- | --- |
| Produktname | „Eigene Widgets“ (reservieren, muss eindeutig sein) | Partner Center |
| `Package/Identity/Name` | `identityName` | `store\store.config.json` |
| `Package/Identity/Publisher` | `publisher` (`CN=<GUID>`) | `store\store.config.json` |
| Publisher-Anzeigename | `publisherDisplayName` | `store\store.config.json` |
| Store-ID (Product ID) | `storeId` (12 Zeichen, beginnt mit `9`) | `store\store.config.json` |
| Support-Kontakt | Adresse oder URL | `store\listing.md` |
| Datenschutz-URL | öffentliche URL zu `store\privacy.md` | `store\listing.md` |
| Copyright | © 2026 Noah (github.com/NHoart) | `store\listing.md` |
| Website | https://github.com/NHoart/WinWidget | `store\listing.md` |

Weicht der reservierte Produktname vom `DisplayName` im Manifest ab, beide
angleichen („Eigene Widgets“), damit Store-Seite und App gleich heißen.

## Automatischer Build

| Auslöser | Identität | Ergebnis |
| --- | --- | --- |
| Tag `v<Version>` | echt, aus `store.config.json` | `CustomWidgets-appx` |
| Pull Request, manueller Lauf | Test-Identität (`-test`) | `CustomWidgets-appx-test` |

Der Workflow prüft zuerst Versionsquellen und Release Notes, dann die
Store-Konfiguration (mit `-AllowPlaceholderIdentity` außerhalb von Tags), baut
das Paket, prüft Manifest und Signatur im Paket und lädt es als Artefakt hoch.
Store-Pakete werden **nie** an ein GitHub-Release gehängt; dort liegt nur das
signierte Sideloading-MSIX für den Updater. Gebaut und veröffentlicht wird es
von [`.github/workflows/windows-release.yml`](../.github/workflows/windows-release.yml)
bei einem Tag (Signaturschlüssel aus den Repository-Secrets).
Ein Tag ohne echte Identität oder ohne Release Notes bricht ab; dann entsteht kein Store-Paket.

## Store-Paket lokal bauen

```powershell
# Prüfen, ohne zu bauen
powershell -ExecutionPolicy Bypass -File .\scripts\Build.ps1 -Store -Check

# Paket bauen (unsigniert) + SHA256SUMS.txt
powershell -ExecutionPolicy Bypass -File .\scripts\Build.ps1 -Store
```

Das Skript bricht ab, wenn Identität oder Anzeigename fehlen, die Version nicht
auf `.0` endet, das Paket headless wäre oder eine Paketsprache kein Listing hat.
Nur zum Testen der Verpackung gibt es `-AllowPlaceholderIdentity` (oder
`ALLOW_STORE_PLACEHOLDER=1`): Das Paket heißt dann
`CustomWidgets-test-<Version>.appx` und darf **nie** eingereicht werden.

## Versionen und Release Notes

- Die Version steht im Manifest und in der Tabelle oben („Paketversion“); die
  README-Tabelle „App-Paket“ nennt dieselbe Version.
- `scripts\Bump-Version.ps1 1.3.0` hebt alle Quellen gemeinsam an;
  `-Check` prüft sie, `-Check -Tag v1.3.0` zusätzlich den Release-Tag.
- Regeln: vier Teile, der vierte ist `0`, und jede neue Einreichung muss höher
  sein als die im Store aktive Version. Für die erste Einreichung ist
  `1.2.9.0` gültig.
- Jede Version braucht in `.github\windows-release-notes.md` einen Abschnitt
  `### Neu in <major>.<minor>.<build>` mit mindestens einem Punkt;
  `scripts\Check-ReleaseNotes.ps1` prüft das, der Store-Build und der Workflow
  brechen sonst ab. Die Store-Texte „Was ist neu“ werden daraus abgeleitet.

## Prüfungen der Skripte

- `Build.ps1 -Store -Check`: Identität, Anzeigename, Store-ID-Format, Version,
  Sprachkonsistenz, `runFullTrust`, Hinweis auf `globalMediaControl`,
  Identitäts-Injektion in einer Manifest-Kopie.
- `Verify-Appx.ps1`: gepacktes `AppxManifest.xml` (Version, x64, `de-DE`, kein
  `AppListEntry="none"`, `runFullTrust`, Identität), unsigniertes Paket; das
  Sideloading-Paket muss Updater-Endpunkt/Updates-Banner enthalten, das
  Store-Paket darf beides nicht enthalten; gibt Größe und SHA256 aus.
- `Verify-Msix.ps1`: Sideloading-Paket gegen das Manifest (Identität, Publisher,
  Version, Tag), gültige Signatur und Übereinstimmung mit dem committeten
  Vertrauensanker `.github\sideload-signing.cer`, Updater-Endpunkt; gibt Größe
  und SHA256 aus.
- `Check-ReleaseNotes.ps1` und `CheckStoreScreenshots.ps1` wie oben.
- Der Store-Build erzeugt das Fenster-XAML ohne Updates-Banner aus
  `DesktopHostWindow.xaml` (`scripts\New-StoreWindowXaml.ps1`, Target vor dem
  XAML-Compiler); der Sideload-Build kompiliert die Quelle unverändert.

## Geprüfte Pakete

Prüfkopien sind temporär und werden nach der Prüfung gelöscht; sie werden nicht
als Einreichung dokumentiert. Für das Store-Paket werden Dateiname, SHA256,
Workflow-Lauf, Commit und Datum bei der Einreichung in der Tabelle unten
festgehalten; die Quellen sind dann das Workflow-Artefakt (30 Tage) und das bei
Partner Center hochgeladene Paket.

## Store-Einreichungen

| Version | Einreichung | Paket | Datum | Status |
| --- | --- | --- | --- | --- |
| — | — | — | — | noch keine Einreichung |
| 1.2.9.0 | — | Testpaket 1.2.9.0 (114,9 MB), verifiziert und gelöscht, nicht eingereicht | 2026-12-03 | nur Test |

## Historie

| Datum | Änderung |
| --- | --- |
| 2026-12-03 | Store-Workflow, Version-Bump, Release-Notes-Prüfung, Paket-Verifikation und Screenshot-Checker angelegt; Testpaket gebaut, geprüft und gelöscht. |
| 2026-12-03 | Release-Workflow für das signierte Sideloading-MSIX angelegt; `Verify-Msix.ps1` und `New-SigningCertificate.ps1` ergänzt. |
| 2026-12-03 | Release 1.2.9: Sideloading-Updater nur im Sideload-Build, Store-Paket ohne Updater und ohne Updates-Banner, Startmenü-Klick zeigt den Host acht Sekunden. |

## Was ist neu

Die Texte stehen in `store\listing.md` und werden aus
`.github\windows-release-notes.md` abgeleitet:

- Deutsch: „Erste Store-Version (1.2.9.0): Widgets „Jetzt läuft“ und „System“ …“

## Screenshots

Anforderungen: mindestens ein Screenshot, mindestens 1366 × 768, PNG, deutsche
Oberfläche, keine Fensterrahmen anderer Apps oder Betriebssysteme.

Ablage: `store\screenshots\<sprache>\<sprache>-<NN>-<motiv>.png`, sechs Motive
je Sprache (Details und Aufnahme in
[`screenshots/README.md`](screenshots/README.md)). Die Picker-Bilder aus
`Assets\*Screenshot*.png` sind 300 × 304 groß und damit zu klein für das
Store-Listing.

Prüfen: `powershell -ExecutionPolicy Bypass -File .\scripts\CheckStoreScreenshots.ps1`
(mit `-StoreId 9…` zusätzlich gegen das Live-Listing).

## Freigabetext für die eingeschränkte Capability

Englisch:

> The app shows the currently playing media in a Windows widget and controls it
> with the media controls Windows provides. It uses
> GlobalSystemMediaTransportControlsSessionManager to read the title, artist,
> album and playback status of the active session and to send previous,
> play/pause and next to that same session. The capability is used only for
> that: no data is stored, no data is transmitted, no other media content is
> read, and there is no background monitoring without a pinned widget.

Deutsch:

> Die App zeigt die aktuell laufende Medienwiedergabe in einem Windows-Widget
> und steuert sie über die von Windows bereitgestellten Mediensteuerungen. Dafür
> liest sie über GlobalSystemMediaTransportControlsSessionManager Titel,
> Interpret, Album und Wiedergabestatus der aktiven Sitzung und sendet Zurück,
> Play/Pause und Weiter an dieselbe Sitzung. Die Capability wird ausschließlich
> dafür verwendet: Es werden keine Daten gespeichert oder übertragen und keine
> anderen Medieninhalte gelesen.

## Hinweise für die Zertifizierung

> Eigene Widgets is a Windows 11 widget provider with an optional desktop host.
> It has no main window and no sign-in.
>
> 1. Install the app and open the Widgets Board with Win+W.
> 2. Choose "Widgets hinzufügen" (+) at the top, open "Eigene Widgets" and add
>    "Jetzt läuft" and "System". Both support the small and medium size; the
>    lock screen only accepts the small size.
> 3. Start playback in an app that uses the system media controls (Spotify,
>    Windows Media Player or Edge). "Jetzt läuft" shows title, artist, album and
>    cover, and its buttons control playback.
> 4. "System" shows CPU, RAM, GPU utilization and battery; the battery tile is hidden on devices
>    without a battery and the GPU tile when no GPU counters are available.
> 5. The desktop host starts at sign-in. It is visible only while the desktop is
>    in the foreground and hides behind normal windows by design; press Win+D or
>    click the desktop to see it. The app entry in the Start menu also shows it
>    for eight seconds.
> 6. Drag the host on an empty card area to move it. The volume slider sets the
>    system master volume, the speaker icon mutes, and the name under the slider
>    is the active output device.
> 7. No account, network access, telemetry, advertising or in-app purchases;
>    everything stays local.
> 8. The globalMediaControl capability is used only to read the current media
>    session and to send previous/play-pause/next to that same session.

## Offene Punkte

| Punkt | Blockiert die Einreichung | Erledigt von |
| --- | --- | --- |
| Partner-Center-Konto und Produktname | ja | du (Browser) |
| `store.config.json` mit Identität, Anzeigename, Store-ID | ja | du / ich nach Eingabe |
| Store-Screenshots (≥ 1366 × 768) | ja | du (installierte App) |
| Support-Kontakt und Datenschutz-URL | ja | du |
| Freigabe `globalMediaControl` | ja (Zertifizierung) | du (Partner Center) |
| Store-Paket bauen | nein | `Build.ps1 -Store` |
| Listing-Texte, Release Notes, Zertifizierungsnotizen | nein | fertig |

## Checkliste

- [ ] Partner-Center-Identität in `store.config.json`, `-Store -Check` ohne
      Platzhalter läuft durch.
- [ ] Store-Paket gebaut und `Verify-Appx.ps1` ohne `-TestIdentity` geprüft.
- [ ] `Bump-Version.ps1 -Check` und `Check-ReleaseNotes.ps1` laufen durch.
- [ ] Altes Paket in der Einreichung entfernen, dann das neue hochladen.
- [ ] Unter „Sprachen, die in Paketen unterstützt werden“ steht `de-DE`.
- [ ] Listing aus `store\listing.md`, Screenshots und „Was ist neu“ eingetragen.
- [ ] `CheckStoreScreenshots.ps1` läuft durch (ggf. mit `-StoreId`).
- [ ] Nach der Zertifizierung die Live-Version mit `Get-StoreVersion.ps1
      -StoreId <Store-ID>` lesen und hier festhalten.
- [ ] Freigabetext für `globalMediaControl` und Zertifizierungsnotizen
      eingetragen.
- [ ] Alte Prüfkopien von Paketen gelöscht, SHA256 im Store-Dokument notiert.
