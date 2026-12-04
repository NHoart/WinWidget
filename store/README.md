# Microsoft Store

Status: **Produkt reserviert, Entwurf angelegt, nicht eingereicht.** Identität und
Store-ID stehen in `store/store.config.json`, der Store-Build-Check ist grün
(Commit `2713d70`). Submission 1 (`1152921505702597734`) enthält noch das
hochgeladene, validierte Store-Paket aus `40f4a51` (SHA256 `d5d585b1…`);
der neue lokale Build aus `2713d70` (SHA256 `1af08248…`) ist mit
`Verify-Appx.ps1` und WACK geprüft (Overall `PASS`), aber **noch nicht
hochgeladen**. Die sechs Store-Screenshots liegen lokal vor und sind geprüft;
der Upload in Partner Center ist nicht lokal verifiziert. Die deutsche
Beschreibung ist im Entwurf hinterlegt. Preise und Verfügbarkeit, Eigenschaften,
Altersfreigabe und Submission Options sind im Entwurf vollständig ausgefüllt;
„Zur Zertifizierung übermitteln“ wurde nicht ausgelöst. Die Namensreservierung
verfällt am **4. März 2027**, wenn das Produkt bis dahin nicht eingereicht ist.

Die Partner-Center-Angaben in diesem Dokument (Upload, `Validated`, Screenshots,
Listing-Felder) sind der dokumentierte Entwurfsstand; sie wurden in diesem Lauf
nicht gegen Partner Center geprüft.

| | |
| --- | --- |
| Paketversion | 1.3.0.0 |
| Store-ID | `9MXZ7T3CXJ60` |
| Store-Paket | `artifacts\store\CustomWidgets-<Version>.appx` (unsigniert) |
| Gebautes Paket | `artifacts\store\CustomWidgets-1.3.0.0.appx` (114,9 MB, SHA256 `1af08248…`, Code `2713d70`) |
| Einreichung | Submission 1 (`1152921505702597734`), Entwurf; enthält Paket aus `40f4a51` (SHA256 `d5d585b1…`), nicht übermittelt |
| WACK | `artifacts\wack\WACK-1.3.0.0-store-2713d70.xml`: Overall `PASS`, DPI `PASS`; optionale FAILs #58/#88; XML-SHA256 `08543414…` |
| Store-Screenshots | `store\screenshots\de\de-01…de-06`, sechs Motive, Checker grün; Upload in Partner Center nicht lokal verifiziert |
| Test-Paket | `artifacts\store\CustomWidgets-test-<Version>.appx` (nur zum Testen) |
| Artefakt | `CustomWidgets-appx` bzw. `CustomWidgets-appx-test` (30 Tage) |
| Sprachen | `de-DE` (Paket und Listing) |
| Architektur | x64 (bewusst; kein ARM64-Paket in 1.3.0), Windows 11 ab Build 22621 |
| Signatur | keine lokale Signatur, der Store signiert das Paket |
| Startmenü | Eintrag vorhanden (kein `AppListEntry="none"`) |
| Workflow | [`.github/workflows/windows-store.yml`](../.github/workflows/windows-store.yml) |
| Release Notes | [`.github/windows-release-notes.md`](../.github/windows-release-notes.md) |

## Architektur: x64-only in 1.3.0

**Entscheidung (2026-12-04):** Version 1.3.0 wird ausschließlich als
x64-Paket ausgeliefert. Ein zusätzliches ARM64-Paket wird für diese Version
nicht gebaut. **x64-only wird damit für 1.3.0 bewusst akzeptiert; ARM64 ist
nicht zugesagt.** Für die x64-Freigabe ist kein ARM64-Paket nötig. Ein
ARM64-Paket wäre für native ARM64-Unterstützung und eine belastbare
ARM64-Store-Zusage nötig, nicht für die x64-Freigabe.

**Warum:**

- Microsoft empfiehlt für Widget-Provider ausdrücklich explizite
  Architekturen statt AnyCPU und nennt x64 und ARM64 als Beispiele
  ([Widget-Provider-Leitfaden](https://learn.microsoft.com/windows/apps/develop/widgets/create-widget-with-copilot)).
  x64 ist damit eine gültige, dokumentierte Provider-Architektur.
- Das im Store-Entwurf liegende 1.3.0-Paket ist als x64 gebaut, mit
  `Verify-Appx.ps1` geprüft und im Entwurf validiert. Der neue lokale Build aus
  `2713d70` ist ebenfalls x64 und geprüft, aber noch nicht hochgeladen. Eine
  zusätzliche Architektur wäre eine neue Paket- und Zertifizierungsrunde,
  keine bloße Änderung am vorhandenen Paket.
- Für mehrere Architekturen braucht der Store ein Paket je Architektur oder
  ein `.msixbundle`; ein einzelnes Paket deckt genau eine Architektur ab
  ([Paketanforderungen](https://learn.microsoft.com/windows/apps/publish/publish-your-app/msix/app-package-requirements)).
- Es gibt derzeit keinen ARM64-Build- und Testpfad und kein ARM64-Testgerät.
  Windows 11 ARM64 kann x64-Apps zwar über Prism emulieren
  ([Windows App SDK Deployment](https://learn.microsoft.com/windows/apps/package-and-deploy/deploy-overview)),
  aber die COM-Aktivierung dieses Widget-Providers und der x64-Sideload auf
  ARM64 sind nicht verifiziert. Ein ungetestetes ARM64-Paket wäre kein
  besserer Zustand als eine klar dokumentierte x64-Grenze.
- Der Store ist laut Microsoft auf die zur Gerätearchitektur passende
  Paketarchitektur ausgelegt („delivers only the matching architecture“).
  Ohne ARM64-Paket gibt es keine ARM64-Store-Zusage; ob der Store das
  x64-only-Paket auf ARM64 ausliefert, ist **nicht verifiziert**. Eine
  belastbare Zusage gäbe es nur mit einem ARM64-Paket oder einem
  `.msixbundle`.

**Folgen:**

- Unterstützt und getestet ist **Windows 11 x64, Build 22621 oder neuer**.
- ARM64 ist in 1.3.0 **nicht zugesagt**: Es gibt kein ARM64-Paket und keine
  garantierte ARM64-Store-Auslieferung. Damit wird bewusst in Kauf genommen,
  dass ARM64-Nutzer die Store-Fassung von 1.3.0 möglicherweise nicht erhalten.
  Auf ARM64 kann die x64-Fassung per Sideload unter Emulation laufen; für
  diese Version ist das weder getestet noch unterstützt.
- Das Store-Listing nennt entsprechend einen x64-Prozessor; an der
  Einreichung oder am Paket 1.3.0.0 ändert diese Entscheidung nichts.

**Wann neu bewerten:** Für 1.4 oder später, sobald ein ARM64-Testgerät oder
eine belastbare ARM64-Testumgebung verfügbar ist oder Store-Daten bzw.
Nutzeranfragen ARM64-Nachfrage belegen. Die Umsetzung wäre mehr als ein
weiterer `dotnet publish`:

1. `Platforms` und `RuntimeIdentifiers` um `ARM64`/`win-arm64` erweitern und
   `Build.ps1` architekturparametrisieren; `Package.appxmanifest` bekommt
   `ProcessorArchitecture="arm64"` bzw. wird für ein Bundle erzeugt.
2. Ein x64- und ein ARM64-Paket bauen und als `.msixbundle` bündeln oder
   getrennt einreichen; `Verify-Appx.ps1` und `Verify-Msix.ps1` auf beide
   Architekturen erweitern.
3. CI, Store-Anforderungen und den Sideloading-Updater anpassen: Der Updater
   akzeptiert derzeit nur `x64`/`neutral` und muss die passende Architektur
   wählen.
4. Widget-Aktivierung, Desktop-Host und Update-Pfad auf einem echten
   ARM64-Gerät testen; erst danach ARM64 im Listing als unterstützt ausweisen.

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
`runFullTrust` ist eine eingeschränkte Capability und wird bei der Einreichung
unter **Submission options** begründet; `globalMediaControl` ist eine allgemeine
Capability und braucht keine Freigabe. Die Texte stehen
[unten](#freigabetexte-für-die-einreichung).

## Angaben für Partner Center

| Angabe | Eintrag | Quelle |
| --- | --- | --- |
| Produktname | „Eigene Widgets“ (reservieren, muss eindeutig sein) | Partner Center |
| `Package/Identity/Name` | `identityName` | `store\store.config.json` |
| `Package/Identity/Publisher` | `publisher` (`CN=<GUID>`) | `store\store.config.json` |
| Publisher-Anzeigename | `publisherDisplayName` | `store\store.config.json` |
| Store-ID (Product ID) | `storeId` (12 Zeichen, beginnt mit `9`) | `store\store.config.json` |
| Kategorie | `Personalization`, Unterkategorie `Themes` (optional) | Properties |
| Preis | kostenlos | Pricing and availability |
| Märkte | alle Märkte | Pricing and availability |
| Altersfreigabe | IARC-Fragebogen, siehe unten | Age ratings |
| Support-Kontakt | https://github.com/NHoart/WinWidget/issues | `store\listing.md` |
| Datenschutz-URL | https://github.com/NHoart/WinWidget/blob/main/store/privacy.md | `store\privacy.md` |
| Copyright | © 2026 Noah (github.com/NHoart) | `store\listing.md` |
| Website | https://github.com/NHoart/WinWidget | `store\listing.md` |

Weicht der reservierte Produktname vom `DisplayName` im Manifest ab, beide
angleichen („Eigene Widgets“), damit Store-Seite und App gleich heißen.

Die Datenschutz-URL zeigt auf `store\privacy.md` im `main`-Branch. Sie ist
gepusht und ohne Anmeldung erreichbar (Commit `fff2a97`, Stand 4. Dezember
2026); ein eigener GitHub-Pages-Auftritt ist nicht nötig. Der Support läuft über
GitHub-Issues; wer keine Issues möchte, trägt stattdessen eine Support-Adresse
ein.

## Einreichung im Partner Center

Die Reihenfolge entspricht dem Assistenten. Konto und Zertifizierung sind an die
Person gebunden und lassen sich nicht automatisieren; die Identität ist bereits
reserviert und mit `6872d42` committet (Schritte 1 und 2, Stand 2026-12-04).

1. **Konto und Name.** Entwicklerkonto abschließen und „Eigene Widgets“
   reservieren. Für ein Hobbyprojekt ohne gewerbliche Absicht ist das
   Individual-Konto richtig; gewerbliche Distribution braucht ein Company-Konto.
   Der reservierte Name muss zum `DisplayName` im Manifest passen.
2. **Identität übernehmen.** Unter **Product identity** `Package/Identity/Name`,
   `Package/Identity/Publisher` und `Package/Properties/PublisherDisplayName`
   in `store\store.config.json` eintragen; die Store-ID steht nach dem
   Reservieren des Namens auf der App-Übersicht. Danach
   `Build.ps1 -Store -Check` ohne `-AllowPlaceholderIdentity` ausführen.
3. **Paket bauen.** `Build.ps1 -Store` erzeugt
   `artifacts\store\CustomWidgets-<Version>.appx` und `SHA256SUMS.txt`;
   `Verify-Appx.ps1` prüft das Paket. Es bleibt unsigniert.
4. **Einreichung anlegen.** **Start submission**, dann **Packages**: das `.appx`
   hochladen und ein altes Paket vorher entfernen. Unter „Sprachen, die in
   Paketen unterstützt werden“ steht `de-DE`.
5. **Pricing and availability.** Kostenlos, alle Märkte, öffentliche Zielgruppe,
   verfügbar und auffindbar, Veröffentlichung so bald wie möglich.
6. **Properties.** Kategorie, Datenschutz-URL, Website und Support-Kontakt aus
   der Tabelle oben; Produktdeklarationen wie unten. Die Frage, ob die App
   personenbezogene Daten verarbeitet, mit **Ja** beantworten: Die Frage
   schließt den lokalen Zugriff ein. Die App liest Medienmetadaten,
   Systemwerte und die Lautstärke; lokale Logs können zudem die App-Kennung
   (AUMID) der wiedergegebenen App sowie Name und ID des Ausgabegeräts
   enthalten. Cloud und Telemetrie gibt es nicht.
7. **Age ratings.** Fragebogen wie unten ausfüllen und Bewertung erzeugen.
8. **Store listing (Deutsch (Deutschland)).** Texte aus `store\listing.md`,
   Screenshots nach `store\screenshots\README.md`, „Was ist neu“ bei der ersten
   Einreichung leer.
9. **Submission options.** Freigabetext für `runFullTrust` eintragen, die
   Zertifizierungshinweise aus diesem Dokument übernehmen und die
   Veröffentlichung nicht sperren.
10. **Submit to the Store.** Nach der Zertifizierung die Live-Version mit
    `Get-StoreVersion.ps1 -StoreId <Store-ID>` lesen und in der Tabelle unten
    festhalten.

## Altersfreigabe (IARC)

Der Fragebogen wird bei der ersten Einreichung vollständig verlangt; die
Bewertung gilt danach für alle Updates. Kategorie **App** (kein Spiel). Alle
Fragen zu Gewalt, Blut, sexuellen Inhalten, Nacktheit, Sprache,
Drogen/Alkohol/Tabak, Glücksspiel, Horror, Diskriminierung, Werbung, Käufen,
nutzergeneriertem Inhalt, Online-Interaktion, Standortfreigabe, Weitergabe
persönlicher Daten und uneingeschränktem Internetzugang mit **Nein**
beantworten.

Falls eine Frage nach Inhalten Dritter kommt: Die App zeigt ausschließlich
Titel, Interpret, Album und Cover der Wiedergabe, die der Nutzer selbst in einer
anderen App gestartet hat. Sie hat keinen Katalog, keine Suche und keinen
Netzwerkzugang und wählt keine Inhalte selbst aus. Erwartet wird die niedrigste
Stufe (USK 0, PEGI 3, 3+); die Note vergibt IARC.

## Produktdeklarationen

| Deklaration | Auswahl | Grund |
| --- | --- | --- |
| Käufe außerhalb des Store-Commerce | aus | keine Käufe |
| Getestet nach Accessibility-Richtlinien | aus | nicht geprüft; erst ankreuzen, wenn Tastatur, Screenreader, Kontrast und Hoher Kontrast getestet sind |
| Installation auf anderen Laufwerken | an (Standard) | die App läuft von jedem Laufwerk |
| OneDrive-Sicherung der App-Daten | aus | Die Datenschutzerklärung sagt, dass die gespeicherten Angaben das Gerät nicht verlassen; eine OneDrive-Sicherung würde das widerlegen |
| Game-Clips | aus | kein Spiel |
| Stift-/Ink-Eingabe | aus | der Stift im Widget ist ein Symbol, keine Freihandeingabe |
| Generative KI | aus | keine KI-Funktionen |

## Preis und Verfügbarkeit

| Feld | Eintrag |
| --- | --- |
| Base price | kostenlos |
| Markets | alle Märkte (die Oberfläche ist deutsch, das Listing liegt nur auf Deutsch vor) |
| Audience | öffentlich |
| Discoverability | verfügbar und auffindbar |
| Schedule | veröffentlichen, sobald zertifiziert; nie einstellen |
| Free trial / Sale | aus |
| Organizational licensing | Standard |

Der Entwurf speichert den Grundpreis in der `Default`-Gruppe und deckt alle 240
Märkte mit einer zweiten Gruppe zu 0,00 USD ab; die Gruppe hat in der API keinen
`FriendlyName` (die Oberfläche zeigt „240 Märkte“). Der Preisplan ist mit
`IsValid: true` und ohne Fehler gespeichert.

Die Einordnung `Personalization` passt zu Widgets; falls die Zertifizierung sie
bemängelt, ist `Utilities + tools` die Ausweichkategorie.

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
Ein Tag ohne echte Identität überspringt den Store-Build mit einem Hinweis im
Lauf; ein Tag ohne Release Notes bricht ab. In beiden Fällen entsteht kein
Store-Paket.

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
  README-Tabelle „App-Paket“ und `src\WidgetProvider\app.manifest` nennen
  dieselbe Version.
- `scripts\Bump-Version.ps1 1.3.0` hebt `Package.appxmanifest`, `app.manifest`,
  `README.md` und `store/README.md` an. `-Check` prüft diese vier und zusätzlich
  die Versionsangaben in `store/listing.md`, `store/screenshots/README.md` samt
  Release-Link, der Ersteinreichungs-Zeile und den Zertifizierungsnotizen; eine
  Abweichung oder ein doppelter Treffer endet mit Exit 1. `-Check -Tag v1.3.0`
  prüft zusätzlich den Release-Tag.
- Regeln: vier Teile, der vierte ist `0`, und jede neue Einreichung muss höher
  sein als die im Store aktive Version. Für die erste Einreichung ist
  `1.3.0.0` gültig.
- Jede Version braucht in `.github\windows-release-notes.md` einen Abschnitt
  `### Neu in <major>.<minor>.<build>` mit mindestens einem Punkt;
  `scripts\Check-ReleaseNotes.ps1` prüft das, der Store-Build und der Workflow
  brechen sonst ab. Die Store-Texte „Was ist neu“ werden daraus abgeleitet.

## Prüfungen der Skripte

- `Build.ps1 -Store -Check`: Identität, Anzeigename, Store-ID-Format, Version,
  Sprachkonsistenz, `runFullTrust` mit Hinweis auf die Begründung,
  `globalMediaControl` und Identitäts-Injektion in einer Manifest-Kopie.
- `Verify-Appx.ps1`: Store-Paket (unsigniert) gegen das gepackte
  `AppxManifest.xml` (Version, x64, `de-DE`, kein `AppListEntry="none"`,
  `runFullTrust` und `globalMediaControl`, Identität); es darf weder
  Updater-Endpunkt noch Updates-Banner enthalten; gibt Größe und SHA256 aus.
  Das signierte Sideloading-MSIX prüft `Verify-Msix.ps1`.
- `Verify-Msix.ps1`: Sideloading-Paket gegen das Manifest (Identität, Publisher,
  Version, Tag), gültige Signatur und Übereinstimmung mit dem committeten
  Vertrauensanker `.github\sideload-signing.cer`, Updater-Endpunkt; gibt Größe
  und SHA256 aus.
- `Check-ReleaseNotes.ps1` wie oben, `CheckStoreScreenshots.ps1` wie unten.
- Der Store-Build erzeugt das Fenster-XAML ohne Updates-Banner aus
  `DesktopHostWindow.xaml` (`scripts\New-StoreWindowXaml.ps1`, Target vor dem
  XAML-Compiler); der Sideload-Build kompiliert die Quelle unverändert.

## Geprüfte Pakete

Prüfkopien sind temporär und werden nach der Prüfung gelöscht; sie werden nicht
als Einreichung dokumentiert. Für das Store-Paket werden Dateiname, SHA256,
Workflow-Lauf, Commit und Datum bei der Einreichung in der Tabelle unten
festgehalten; die Quellen sind dann das Workflow-Artefakt (30 Tage) und das bei
Partner Center hochgeladene Paket.

Die Store-Fassung lässt sich ohne lokale Testsigatur nicht installieren, weil
sie unsigniert ist. Geprüft sind Manifest, Identität, Sprachen und das Fehlen
von Updater und Banner; die Oberfläche entspricht der Sideload-Fassung.

Der aktuelle lokale Store-Build 1.3.0.0 wurde am 4. Dezember 2026 aus dem Code
von `2713d70` und der Identität aus `6872d42` gebaut und mit
`Verify-Appx.ps1` ohne `-TestIdentity` geprüft: 114,9 MB, SHA256
`1af0824890314b83269bc336e05f00d527271a3da0dd68244da89ff75efc1605`,
Identität `NhoartApps.EigeneWidgets`, Signatur `NotSigned`. Der WACK-Lauf
`artifacts\wack\WACK-1.3.0.0-store-2713d70.xml` ist Overall `PASS` (22 PASS,
DPI `PASS`; die zwei optionalen FAILs #58/#88 bleiben bestehen; Report-SHA256
`0854341468c91f4b4086783e27eccefe4bca51aa96d19ceaa2821eacf8df08b1`). Der Lauf
ist mit `appcert.exe reset` und
`appcert.exe test -appxpackagepath <Paket> -reportoutputpath <Report>` in einer
erhöhten Sitzung reproduzierbar. WACK ist eine statische
Zertifizierungsprüfung, kein Installations- oder Laufzeittest; der Test auf
einem sauberen Gerät/VM bleibt offen. Das Paket liegt lokal in
`artifacts\store` (gitignoriert, nicht im Repository).
Der in Submission 1 hochgeladene und validierte Stand ist noch der ältere Build
aus `40f4a51` (SHA256 `d5d585b1…`); er wurde nicht ersetzt. Die Identität aus
`store.config.json` ist mit `6872d42` committet und für den Tag-Workflow
wirksam.

## Store-Einreichungen

| Version | Einreichung | Paket | Datum | Status |
| --- | --- | --- | --- | --- |
| 1.2.9.0 | — | Testpaket 1.2.9.0 (114,9 MB, SHA256 2266c72b…), verifiziert und gelöscht, nicht eingereicht | 2026-12-04 | nur Test |
| 1.3.0.0 | Submission 1 (`1152921505702597734`), Entwurf | Store-Paket 1.3.0.0 (114,9 MB, SHA256 d5d585b1…), Code `40f4a51`, Identität `6872d42`, hochgeladen und `Validated`; sechs Screenshots lokal geprüft, Partner-Center-Upload nicht lokal verifiziert; Beschreibung, Kurzbeschreibung, Features, Keywords, Copyright und vier Mindest-Systemanforderungen gespeichert | 2026-12-04 | Entwurf, nicht übermittelt |

Der lokale Build aus `2713d70` (SHA256 `1af08248…`) ist noch nicht in
Submission 1 hochgeladen; die Zeile oben beschreibt weiterhin den eingereichten
Stand `40f4a51`.

## Deutsch: gespeicherte Listing-Felder

Stand: Submission 1 (`1152921505702597734`), 4. Dezember 2026, **Entwurf**
(nicht übermittelt).

| Feld | Stand |
| --- | --- |
| Kurzbeschreibung | im Entwurf gespeichert (244 Zeichen); `store/listing.md` hat aktuell dieselbe Länge (244 Zeichen) – Text vor Übermittlung abgleichen |
| Produktfeatures | alle 20 gespeichert |
| Keywords | alle 7 gespeichert |
| Copyright | gespeichert |
| Mindest-Systemanforderungen | die vier Anforderungen unten gespeichert; im CSV-Export als `MinimumHardwareReq1`–`4` |
| Empfohlene Systemanforderungen | bewusst leer; keine empfohlenen Anforderungen belegt |
| Kurzer Titel | bewusst leer; Xbox-spezifisch, kein kürzerer Name belegt |
| Sortierungstitel | bewusst leer; kein alternativer Sortiername belegt |
| Sprachtitel | bewusst leer; Xbox-/Kinect-spezifisch |
| Zusätzliche Lizenzbedingungen | bewusst leer; Standardlizenz ohne Zusätze |
| Entwickelt von | bewusst leer; kein Entwicklername belegt |
| Was ist neu | bewusst leer; erste Einreichung |
| Support, Website, Datenschutz | auf der Eigenschaften-Seite gespeichert, nicht im Listing |

Die vier gespeicherten Mindest-Systemanforderungen:

- Windows 11, Build 22621 (22H2) oder neuer
- x64-Prozessor
- Windows-11-Widgets-Board (Win+W); Sperrbildschirm-Widgets nur, wenn die installierte Windows-Version sie anbietet
- Für „Jetzt läuft“: ein Player mit System-Mediensteuerung (z. B. Spotify, Windows Media Player, Edge)

> Die Store-Eintragsseite blendet den Abschnitt „Zusätzliche
> Systemanforderungen“ derzeit aus; die Werte sind im CSV-Export enthalten.

## Historie

| Datum | Änderung |
| --- | --- |
| 2026-12-03 | Store-Workflow, Version-Bump, Release-Notes-Prüfung, Paket-Verifikation und Screenshot-Checker angelegt; Testpaket gebaut, geprüft und gelöscht. |
| 2026-12-03 | Release-Workflow für das signierte Sideloading-MSIX angelegt; `Verify-Msix.ps1` und `New-SigningCertificate.ps1` ergänzt. |
| 2026-12-03 | Release 1.2.9: Sideloading-Updater nur im Sideload-Build, Store-Paket ohne Updater und ohne Updates-Banner, Startmenü-Klick zeigt den Host acht Sekunden. |
| 2026-12-04 | Datenschutz- und Support-URLs festgelegt, Einreichungs-, Altersfreigabe-, Deklarations- und Preisangaben ergänzt; Capability-Aussagen korrigiert (`globalMediaControl` allgemein, `runFullTrust` eingeschränkt) und die Screenshot-Hinweise für die nicht installierbare Store-Fassung präzisiert. |
| 2026-12-04 | Store-Unterlagen committet und gepusht: Datenschutzseite live, Kurzbegründung für `runFullTrust` ergänzt, Skriptliste vervollständigt. |
| 2026-12-04 | Release 1.3.0 mit GPU-Auslastung und Update-Fehlerfällen veröffentlicht; Einreichungsversion ist 1.3.0.0. |
| 2026-12-04 | Produkt „Eigene Widgets“ im Partner Center reserviert (Store-ID `9MXZ7T3CXJ60`), Identität in `store.config.json` eingetragen; `Build.ps1 -Store -Check` grün. |
| 2026-12-04 | Store-Paket 1.3.0.0 aus `40f4a51` und der Identität aus `6872d42` gebaut (114,9 MB, SHA256 `d5d585b1…`) und mit `Verify-Appx.ps1` ohne `-TestIdentity` geprüft; liegt in `artifacts\store`. |
| 2026-12-04 | Identität und Store-ID mit `6872d42` committet und gepusht; die Dokumentation wurde anschließend nachgezogen. Der Tag-Workflow sieht die Identität jetzt. |
| 2026-12-04 | Submission 1 im Partner Center angelegt: Paket 1.3.0.0 hochgeladen und validiert, sechs Screenshots und die deutsche Beschreibung gespeichert (Partner-Center-Stand, nicht lokal verifiziert); Entwurf, nicht übermittelt. |
| 2026-12-04 | Optionale Listing-Felder im Entwurf gespeichert: Kurzbeschreibung, 20 Produktfeatures, 7 Keywords, Copyright und vier Mindest-Systemanforderungen; übrige optionale Felder bewusst leer; nichts eingereicht. |
| 2026-12-04 | Architektur für 1.3.0 bewusst auf x64 festgelegt: kein zusätzliches ARM64-Paket, ARM64 nicht zugesagt; Kriterien und Umsetzung für eine spätere ARM64-Version dokumentiert. Nichts eingereicht. |
| 2026-12-04 | Store-Paket 1.3.0.0 aus `2713d70` neu gebaut, mit `Verify-Appx.ps1` geprüft und WACK Overall `PASS`; neuer lokaler Build noch nicht hochgeladen. |

## Was ist neu

Die Texte stehen in `store\listing.md` und werden aus
`.github\windows-release-notes.md` abgeleitet. Bei der **ersten** Einreichung
bleibt das Feld „Was ist neu in dieser Version“ in Partner Center leer; ab dem
ersten Update steht dort der Abschnitt `### Neu in <version>`, höchstens 1.500
Zeichen. Für die erste Einreichung (1.3.0) gibt es keinen Text.

## Screenshots

Anforderungen: mindestens ein Screenshot, höchstens zehn, PNG, 1366 × 768 bis
3840 × 2160, maximal 50 MB, deutsche Oberfläche, keine Fensterrahmen anderer
Apps oder Betriebssysteme und keine zusätzlichen Logos, Icons oder Werbetexte
im Bild. Anzahl, Motive und Aufnahme stehen in
[`screenshots/README.md`](screenshots/README.md).

Ablage: `store\screenshots\<sprache>\<sprache>-<NN>-<motiv>.png`. Die
Picker-Bilder aus `Assets\*Screenshot*.png` sind 300 × 304 groß und damit zu
klein für das Store-Listing.

Das Store-Paket ist unsigniert und lässt sich ohne lokale Testsigatur nicht
installieren. Wer die exakte Store-Fassung testen will, kann eine Kopie mit
einem selbstsignierten Zertifikat auf den Store-Publisher test-signieren und
dieses Zertifikat lokal vertrauen; für die Bilder genügt die
Sideloading-Fassung derselben Version. Sie zeigt dieselbe Oberfläche, nur die
Paketidentität und der Update-Banner unterscheiden sich. Der Banner darf nicht im Bild sein, die
installierte Version muss also die neueste sein.

Das Store-Logo kommt aus dem Paket (`Assets\StoreLogo.png`, 50 × 50); ein
zusätzliches 1:1-Bild (300 × 300) ist optional und ersetzt dann das Paketlogo.

Bietet der Windows-Build keine Sperrbildschirm-Widgets, Motiv 4 weglassen und
`CheckStoreScreenshots.ps1 -SkipLockScreen` verwenden; der Store verlangt nur
einen Screenshot.

Prüfen: `powershell -ExecutionPolicy Bypass -File .\scripts\CheckStoreScreenshots.ps1`
(mit `-StoreId 9…` zusätzlich gegen das Live-Listing, ggf. mit
`-SkipLockScreen`). Der Checker prüft die Motivliste und ist damit strenger als
der Store.

## Freigabetexte für die Einreichung

`runFullTrust` ist die einzige eingeschränkte Capability; der Text gehört unter
**Submission options → Restricted capabilities**. `globalMediaControl` ist eine
allgemeine Capability und braucht keine Freigabe; der Text steht hier, weil er
die Zertifizierungsnotizen ergänzt.

### runFullTrust (kurz, unter 500 Zeichen)

Das Feld für die Begründung zeigt keinen Zähler und keine Fehlermeldung.
Berichte zum Einreichungsformular nennen ein Limit von rund 500 Zeichen, bei dem
längere Texte still abgeschnitten werden; Microsoft nennt kein Limit. Nimm
deshalb die Kurzfassung, solange das Feld nicht sichtbar mehr aufnimmt, und die
lange Fassung nur, wenn sie vollständig stehen bleibt. Die Kurzfassung enthält
weiterhin die Aussagen, auf die es der Zertifizierung ankommt.

Englisch (433 Zeichen):

> Eigene Widgets is a packaged WPF/.NET app whose widget provider runs as a
> full-trust out-of-process COM server. It needs runFullTrust for the system
> media session, PDH counters for CPU/GPU, memory and battery APIs, and Core
> Audio volume. It runs as the signed-in user, requests no administrator
> rights, installs no drivers or services, and changes no setting except the
> volume the user adjusts. The Store build has no network access.

Deutsch (471 Zeichen im Partner-Center-Feld):

> Eigene Widgets ist eine paketierte WPF-/.NET-App, deren Widget-Anbieter als
> Full-Trust-Out-of-Process-COM-Server läuft. runFullTrust wird für die
> Mediensteuerung, PDH-Zähler für CPU/GPU, Arbeitsspeicher und Akku sowie die
> Core-Audio-Lautstärke benötigt. Die App läuft als angemeldeter Benutzer,
> fordert keine Administratorrechte an, installiert keine Treiber oder Dienste
> und ändert nur die Lautstärke, die der Nutzer regelt. Die Store-Fassung hat
> keinen Netzwerkzugriff.

### runFullTrust (lang, englisch)

> Eigene Widgets is a packaged WPF/.NET desktop app
> (Windows.FullTrustApplication) with two Windows 11 widgets and an optional
> desktop host. It needs runFullTrust because the widget provider is an
> out-of-process COM server and because the app uses desktop APIs that are not
> available in an app container: the system media transport controls
> (GlobalSystemMediaTransportControlsSessionManager) for the current playback,
> PDH performance counters for CPU/GPU, GlobalMemoryStatusEx and
> GetSystemPowerStatus for memory and battery, and Core Audio
> (IAudioEndpointVolume) for the master volume. The app runs as the signed-in
> user, requests no administrator rights, installs no drivers or services, and
> changes no system settings except the master volume when the user moves the
> slider. It ships its own .NET runtime; the Store build has no network access.

### runFullTrust (lang, deutsch)

> Eigene Widgets ist eine paketierte WPF-/.NET-Desktop-App
> (Windows.FullTrustApplication) mit zwei Windows-11-Widgets und einem optionalen
> Desktop-Host. runFullTrust wird benötigt, weil der Widget-Anbieter als
> Out-of-Process-COM-Server läuft und die App Desktop-APIs verwendet, die im
> App-Container nicht verfügbar sind: die System-Mediensteuerung
> (GlobalSystemMediaTransportControlsSessionManager) für die laufende Wiedergabe,
> PDH-Leistungsindikatoren für CPU/GPU, GlobalMemoryStatusEx und
> GetSystemPowerStatus für Arbeitsspeicher und Akku sowie Core Audio
> (IAudioEndpointVolume) für die Master-Lautstärke. Die App läuft als
> angemeldeter Benutzer, fordert keine Administratorrechte an, installiert keine
> Treiber oder Dienste und ändert keine Systemeinstellungen außer der
> Master-Lautstärke, wenn der Nutzer den Regler bewegt. Sie bringt ihre eigene
> .NET-Laufzeit mit; die Store-Fassung hat keinen Netzwerkzugriff.

### globalMediaControl (allgemein, keine Freigabe)

Englisch:

> The app shows the currently playing media in a Windows widget and controls it
> with the media controls Windows provides. It uses
> GlobalSystemMediaTransportControlsSessionManager to read the title, artist,
> album, cover and playback status of the active session and to send previous,
> play/pause and next to that same session. The capability is used only for
> that: no playback data is stored or transmitted and no other media content is
> read. The session is read only to display it in the widget or the desktop
> host.

Deutsch:

> Die App zeigt die aktuell laufende Medienwiedergabe in einem Windows-Widget
> und steuert sie über die von Windows bereitgestellten Mediensteuerungen. Dafür
> liest sie über GlobalSystemMediaTransportControlsSessionManager Titel,
> Interpret, Album, Cover und Wiedergabestatus der aktiven Sitzung und sendet
> Zurück, Play/Pause und Weiter an dieselbe Sitzung. Die Capability wird
> ausschließlich dafür verwendet: Es werden keine Wiedergabedaten gespeichert
> oder übertragen und keine anderen Medieninhalte gelesen.

## Hinweise für die Zertifizierung

Partner Center erlaubt 6.000 Zeichen; der Text unten bleibt darunter.

> Eigene Widgets is a Windows 11 widget provider with an optional desktop host.
> It has no main window and no sign-in. The Store build has no network access
> and no updater. The UI and this listing are in German. Version 1.3.0.0.
>
> 1. Install the app. It appears in the Start menu as "Eigene Widgets";
>    launching it shows the desktop host for eight seconds, the quickest way to
>    see the UI.
> 2. Open the Widgets Board with Win+W. Choose "Widgets hinzufügen" (+) at the
>    top, open "Eigene Widgets" and add "Jetzt läuft" and "System". Both support
>    the small and medium size; the lock screen only accepts the small size. The
>    provider can take a minute to appear.
> 3. Start playback in an app that uses the system media controls (Spotify,
>    Windows Media Player or Edge). "Jetzt läuft" shows title, artist, album and
>    cover, and its buttons control playback.
> 4. "System" shows CPU, RAM and battery in both sizes; the medium size also
>    shows GPU utilization. The battery tile is hidden on devices without a
>    battery and the GPU tile when no GPU counters are available.
> 5. The desktop host starts at sign-in. It is visible only while the desktop is
>    in the foreground and hides behind normal windows by design; press Win+D or
>    click the desktop to see it. The Start menu entry also shows it for eight
>    seconds.
> 6. Drag the host on an empty card area to move it. The volume slider sets the
>    system master volume, the speaker icon mutes, and the name under the slider
>    is the active output device.
> 7. No account, network access, telemetry, advertising or in-app purchases;
>    everything stays local.
> 8. globalMediaControl is a general-use capability and is used only to read
>    the current media session and to send previous/play-pause/next to that same
>    session.
> 9. runFullTrust is required because the widget provider is a full-trust
>    out-of-process COM server and the host uses Win32 APIs; see Submission
>    options.

## Quellen

- [Store readiness checklist for MSIX apps](https://learn.microsoft.com/en-us/windows/apps/publish/store-readiness-checklist)
- [App screenshots, images, and trailers](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/screenshots-and-images)
- [App capability declarations](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/app-capability-declarations)
- [Submission options](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/manage-submission-options)
- [Age ratings for MSIX apps](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/age-ratings)

## Offene Punkte

| Punkt | Blockiert die Einreichung | Erledigt von |
| --- | --- | --- |
| Partner-Center-Konto und Produktname | nein | erledigt (reserviert 2026-12-04; Einreichung bis 2027-03-04, sonst verfällt der Name) |
| `store.config.json` mit Identität, Anzeigename, Store-ID | nein | erledigt (Store-ID `9MXZ7T3CXJ60`; mit `6872d42` committet) |
| Store-Screenshots (1366 × 768 bis 3840 × 2160, ≤ 50 MB) | nein | lokal erledigt (sechs Motive, Checker grün); Upload in Partner Center nicht lokal verifiziert |
| Preise/Verfügbarkeit, Eigenschaften, Altersfreigabe, Submission Options | ja (vor Übermittlung) | erledigt (Entwurf vollständig, nicht übermittelt; kostenlos für alle 240 Märkte, IARC 3+/USK 0, Begründung und Zertifizierungsnotizen gespeichert) |
| Datenschutz-URL gepusht (Support-URL ist bereits öffentlich) | nein | erledigt (Commit `fff2a97`) |
| Freigabe `runFullTrust` | ja (Zertifizierung) | erledigt (Begründung im Entwurf; Freigabe erfolgt mit der Zertifizierung) |
| Freigabe `globalMediaControl` | nein (allgemeine Capability) | — |
| Store-Paket bauen | nein | erledigt (Code `2713d70`, Identität `6872d42`, `Verify-Appx.ps1` grün) |
| Neuen Store-Build in Partner Center hochladen und validieren | ja (für den aktuellen Stand) | offen; Submission 1 enthält noch den Build aus `40f4a51` |
| Windows App Certification Kit | empfohlen, nicht blockierend | erledigt für den lokalen Build `2713d70`: Overall `PASS`, DPI `PASS`; optionale FAILs #58/#88 (siehe `artifacts\wack\WACK-1.3.0.0-store-2713d70.xml`) |
| Test auf sauberem Gerät/VM | empfohlen, nicht blockierend | du |
| Listing-Texte, Release Notes, Zertifizierungsnotizen | nein | Beschreibung, Kurzbeschreibung, sechs Screenshots lokal geprüft (Upload in Partner Center nicht lokal verifiziert), Features, Keywords, Copyright, vier Mindest-Systemanforderungen und Zertifizierungsnotizen gespeichert; übrige optionale Felder bewusst leer (siehe „Deutsch: gespeicherte Listing-Felder“) |

## Checkliste

- [x] Datenschutz- und Support-URL gepusht und ohne Anmeldung erreichbar.
- [x] Partner-Center-Identität in `store.config.json`, `-Store -Check` ohne
      Platzhalter läuft durch.
- [x] Store-Paket aus `2713d70` gebaut und `Verify-Appx.ps1` ohne `-TestIdentity`
      geprüft.
- [x] WACK für den lokalen Build `2713d70` ausgeführt: Overall `PASS`, DPI `PASS`;
      optionale FAILs #58/#88.
- [x] `Bump-Version.ps1 -Check` und `Check-ReleaseNotes.ps1` laufen durch.
- [x] `CheckStoreScreenshots.ps1` läuft durch (ggf. mit `-SkipLockScreen`).
- [x] Bisheriges Paket 1.3.0.0 aus `40f4a51` hochgeladen und `Validated`.
- [ ] Neuen Build aus `2713d70` (SHA256 `1af08248…`) in Partner Center hochladen
      und validieren. Partner Center lehnt ein Paket mit gleicher Version und
      anderem Inhalt ab; der Upload braucht deshalb eine höhere Version mit
      neuem Build.
- [x] Unter „Sprachen, die in Paketen unterstützt werden“ steht `de-DE`.
- [x] Beschreibung und sechs Screenshots lokal geprüft; Partner-Center-Upload nicht lokal verifiziert.
- [x] Preise/Verfügbarkeit (kostenlos, alle 240 Märkte), Eigenschaften
      (Personalisierung, Datenschutz, Website, Support), Altersfreigabe
      (IARC 3+, USK 0/„Freigegeben ohne Altersbeschränkung“) und Submission
      Options (`runFullTrust`-Begründung, Zertifizierungsnotizen) gespeichert.
- [x] Kurzbeschreibung, Features, Keywords und Copyright aus `store\listing.md`
      im deutschen Listing gespeichert; „Was ist neu“ bei der ersten Einreichung leer.
- [x] Vier Mindest-Systemanforderungen aus `store\listing.md` gespeichert;
      empfohlene Anforderungen und übrige optionale Felder bewusst leer.
- [ ] Nach der Zertifizierung die Live-Version mit `Get-StoreVersion.ps1
      -StoreId <Store-ID>` lesen und hier festhalten.
- [ ] Alte Prüfkopien von Paketen gelöscht, SHA256 im Store-Dokument notiert.
