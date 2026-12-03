# Microsoft Store

Status: **vorbereitet, nicht eingereicht.** Das Store-Paket lässt sich bauen,
die Identität wird aus Partner Center eingesetzt, die Unterlagen liegen bereit.
Es gibt noch keine Store-ID und keinen Eintrag im Store.

| | |
| --- | --- |
| Store-Paket | `artifacts\store\CustomWidgets-<Version>.appx` (unsigniert) |
| Paketversion | `1.2.8.0` (`<Version>.0`, höher als jede veröffentlichte Version) |
| Sprachen | `de-DE` (Paket und Listing) |
| Architektur | x64, Windows 11 ab Build 22621 |
| Signatur | keine lokale Signatur, der Store signiert das Paket |
| Startmenü | Eintrag vorhanden (kein `AppListEntry="none"`) |

## Was fertig ist

- `scripts\Build.ps1 -Store` packt das Store-Paket, setzt `Name`, `Publisher`
  und `PublisherDisplayName` aus `store\store.config.json` ein, lässt es
  unsigniert und schreibt `SHA256SUMS.txt`.
- `scripts\Build.ps1 -Store -Check` prüft Konfiguration, Manifest, Version,
  Sprachkonsistenz und die Identitäts-Injektion, ohne zu bauen.
- Die App erscheint im Startmenü. Ein Klick startet den Desktop-Host bzw. lässt
  einen laufenden Host acht Sekunden lang erscheinen – wichtig, weil der Store
  Headless-Pakete ohne Sonderfreigabe ablehnt.
- Listing-Texte (`store\listing.md`), Datenschutzerklärung (`store\privacy.md`),
  Freigabetext für die eingeschränkte Capability und Hinweise für die
  Zertifizierung stehen bereit.

## Was noch fehlt (manuell, in dieser Reihenfolge)

1. **Partner-Center-Konto** (Entwicklerkonto) anlegen; das geht nur im Browser
   mit dem eigenen Microsoft-Konto.
2. **Produktname reservieren** (z. B. „Eigene Widgets“) und danach die Werte in
   [`store.config.json`](store.config.json) eintragen.
3. **Store-Screenshots** in mindestens 1366 × 768 aufnehmen (siehe unten).
4. **Support-Kontakt** und **Datenschutz-URL** in `store\listing.md` bzw.
   `store\privacy.md` eintragen und die Datenschutzerklärung öffentlich hosten.
5. **Paket hochladen**, Freigabe der eingeschränkten Capability beantragen,
   Zertifizierungsnotizen eintragen und zur Zertifizierung einreichen.

## Angaben für Partner Center

| Angabe | Eintrag | Quelle |
| --- | --- | --- |
| Produktname | „Eigene Widgets“ (muss reserviert und eindeutig sein) | Partner Center |
| `Package/Identity/Name` | `identityName` | `store\store.config.json` |
| `Package/Identity/Publisher` | `publisher` (`CN=<GUID>`) | `store\store.config.json` |
| Publisher-Anzeigename | `publisherDisplayName` | `store\store.config.json` |
| Store-ID (Product ID) | `storeId` (12 Zeichen, beginnt mit `9`) | `store\store.config.json` |
| Support-Kontakt | Adresse oder URL | `store\listing.md` |
| Datenschutz-URL | öffentliche URL zu `store\privacy.md` | `store\listing.md` |
| Copyright | © 2026 Noah (github.com/NHoart) | `store\listing.md` |
| Website | Repository | https://github.com/NHoart/WinWidget |

Weicht der reservierte Produktname vom `DisplayName` im Manifest ab, beide
angleichen („Eigene Widgets“), damit Store-Seite und App gleich heißen.

## Store-Paket bauen

```powershell
# Prüfen, ohne zu bauen
powershell -ExecutionPolicy Bypass -File .\scripts\Build.ps1 -Store -Check

# Paket bauen (unsigniert) + SHA256SUMS.txt
powershell -ExecutionPolicy Bypass -File .\scripts\Build.ps1 -Store
```

Das Skript bricht ab, wenn Identität oder Anzeigename fehlen, die Version nicht
auf `.0` endet, das Paket headless wäre oder eine Paketsprache kein Listing hat.
Nur zum Testen der Verpackung gibt es `-AllowPlaceholderIdentity`: Das Paket
heißt dann `CustomWidgets-test-<Version>.appx` und darf **nie** eingereicht
werden.

Regeln für die Version: vier Teile, der vierte ist `0`, und jede neue Einreichung
muss höher sein als die zuletzt veröffentlichte Version. Für die erste
Einreichung ist `1.2.8.0` gültig.

## Zertifizierungs-Checkliste

**Pakete**

- [ ] Altes Paket in der Einreichung entfernen, dann das neue hochladen.
- [ ] Keine eigene Signatur am Paket.
- [ ] Unter „Sprachen, die in Paketen unterstützt werden“ steht `de-DE`.

**Store-Listing (Deutsch)**

- [ ] Kurzbeschreibung, Beschreibung, Features, Keywords aus `store\listing.md`.
- [ ] „Was ist neu in dieser Version“ aus `store\listing.md`.
- [ ] Screenshots (mindestens einer, mindestens 1366 × 768).
- [ ] Copyright, Support-Kontakt, Datenschutz-URL, ggf. Website.

**Eigenschaften und Altersfreigabe**

- [ ] Kategorie: „Dienstprogramme und Tools“.
- [ ] Altersfreigabe: keine nutzergenerierten Inhalte, keine Werbung, keine
      Käufe, keine Datensammlung, keine Online-Interaktion.
- [ ] Preis: kostenlos; Verfügbarkeit nach Wunsch (Listing nur auf Deutsch).

**Einreichungsoptionen**

- [ ] Eingeschränkte Capability `globalMediaControl` begründen (Text unten).
- [ ] Hinweise für die Zertifizierung eintragen (Text unten).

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
> 4. "System" shows CPU, RAM and battery; the battery tile is hidden on devices
>    without a battery.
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

## Screenshots

Anforderungen: mindestens ein Screenshot, mindestens 1366 × 768, PNG, keine
Fensterrahmen fremder Apps oder anderer Betriebssysteme, deutsche Oberfläche.

Motivplan:

1. Widgets-Board mit „Jetzt läuft“ und „System“
2. „Jetzt läuft“ in mittlerer Größe mit Cover, Titel und Interpret
3. „System“ in mittlerer Größe mit CPU, RAM und Akku
4. Sperrbildschirm-Einstellungen mit hinzugefügtem Widget
5. Desktop-Host mit Wiedergabe- und Systemkarte
6. Lautstärkeregler mit Prozentwert, Gerätenamen und Stummschaltung

Offen: Die Bilder müssen von der installierten App auf Windows aufgenommen
werden. Die Picker-Bilder aus `Assets\*Screenshot*.png` sind 300 × 304 groß und
damit zu klein für das Store-Listing. Aufnehmen: App installieren, Fenster
passend anordnen, mit einem Screenshot-Werkzeug mindestens 1366 × 768 aufnehmen
und unter `store/screenshots/` ablegen.

## Datenschutz

Die Erklärung steht in [`privacy.md`](privacy.md). Sie muss unter einer
öffentlichen URL erreichbar sein; diese URL ist im Listing einzutragen und darf
nicht auf eine lokale Datei zeigen.

## Versionen und Sprachen

- Paketversion: `<major>.<minor>.<build>.0`; nach der ersten Veröffentlichung
  jede neue Version höher als die im Store aktive.
- Paketsprachen: `de-DE`. Die Oberfläche ist durchgehend deutsch; ein englisches
  Listing gehört erst zu einer Version mit englischer Oberfläche, dann
  `en-US` im Manifest, in `listingLanguages` und als Listing ergänzen.

## Offene Punkte

| Punkt | Blockiert die Einreichung | Erledigt von |
| --- | --- | --- |
| Partner-Center-Konto und Produktname | ja | du (Browser) |
| `store.config.json` mit Identität, Anzeigename, Store-ID | ja | du / ich nach Eingabe |
| Store-Screenshots (≥ 1366 × 768) | ja | du (installierte App) |
| Support-Kontakt und Datenschutz-URL | ja | du |
| Freigabe `globalMediaControl` | ja (Zertifizierung) | du (Partner Center) |
| Store-Paket bauen | nein | `Build.ps1 -Store` |
| Listing-Texte und Zertifizierungsnotizen | nein | fertig |

## Historie

| Datum | Änderung |
| --- | --- |
| 2026-12-03 | Store-Build mit Identitäts-Injektion, Startmenü-Eintrag statt Headless, Sprachkonsistenz `de-DE`, Listing-, Datenschutz- und Zertifizierungsunterlagen angelegt. |
