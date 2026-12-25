# Microsoft Store

Status: **Für die nächste Einreichung ist Paket 1.3.5.0 gebaut und geprüft
(`artifacts\\store\\CustomWidgets-1.3.5.0.appx`, 120.548.016 Bytes, SHA256
`4d170a2b9bfc8a73478d544d6b7d72cfad66180d78dc7d69aa1ee6c99d3d0dec`,
`Verify-Appx.ps1` grün, gebaut am 2026-12-25 aus Tag `v1.3.5`); es ist noch
nicht in Partner Center hochgeladen. „Was ist neu“ liegt für `de-DE` und
`en-US` in `store\\listing.md` bereit (zwei Karten einzeln ein- und
ausblendbar).**

Submission 3 (`1152921505702777906`) wurde am 20. Dezember 2026 mit
Paket 1.3.4.0 zur Zertifizierung übermittelt; Partner Center zeigt
„Zertifizierung wird ausgeführt“. Die Einreichung wird automatisch
veröffentlicht, sobald die Zertifizierung bestanden ist (Zeitplan
„Baldmöglichst“).** Hochgeladen und validiert ist
`CustomWidgets-1.3.4.0.appx` (SHA256
`d93b597b08e5976b586c6f7b8e38729c37efdbfbf4ca01a6598aec1d96b8d47b`,
120.547.079 Bytes, gebaut am 2026-12-20 aus Tag `v1.3.4`, Commit `2b1c946`);
das Paket 1.3.2.0 wurde dabei ersetzt. „Was ist neu“ ist für `de-DE` und
`en-US` mit den Änderungen aus 1.3.3 und 1.3.4 gefüllt (Format zurücksetzen,
Skalierungs-Fix nach Remote Desktop, Standardposition mittig); die sechs
Screenshots blieben unverändert. Live im Store ist weiterhin 1.3.2.0.

Die frühere Submission 1 (`1152921505702597734`) hat die Zertifizierung bestanden;
das Store-Paket 1.3.2.0 ist seit dem 7. Dezember 2026, ca. 19:02 Uhr, im
Microsoft Store live (`In Microsoft Store`, Last modified `12/07/2026`).
Identität und Store-ID stehen in `store/store.config.json`, der Store-Build-Check
ist grün. Die Live-Version wurde am 8. Dezember 2026 mit
`Get-StoreVersion.ps1` bestätigt (1.3.2.0); Belege:
[Veröffentlichung](#veröffentlichung). Das zusätzliche Listing `en-US` heißt
„Custom Widgets“ und ist am 15. Dezember 2026 in Submission 2
(`1152921505702715202`) zur Zertifizierung übermittelt
([Englischer Store-Name](#englischer-store-name-custom-widgets)).

Die Zertifizierung wurde am 6. Dezember 2026 für den Paket- und
Listing-Abgleich abgebrochen. Danach wurde `CustomWidgets-1.3.2.0.appx`
(SHA256 `7daf6237…`, 120.546.636 Bytes) hochgeladen und gespeichert; Partner
Center entfernte das lower-versioned 1.3.1.0-Paket. Beschreibung,
Kurzbeschreibung und Features wurden aus `store/listing.md` gespeichert und
enthalten weder Temperatur noch `1.3.1`. Die sechs Screenshots `de-01`–`de-06`
blieben unverändert. Anschließend wurde Submission 1 erneut übermittelt; die
Zertifizierung ist inzwischen bestanden, und 1.3.2.0 ist seit dem 7. Dezember
2026 ca. 19:02 im Microsoft Store live ([Veröffentlichung](#veröffentlichung)).
Ablauf und Prüfungen:
[Paket-Tausch-Beleg vom 6. Dezember 2026](cleanvm/2026-12-06-1.3.2.0-upload.md);
der frühere [Screenshot-Beleg](cleanvm/2026-12-06-upload.md) bleibt historisch.

`Verify-Appx.ps1` und WACK liefen für das eingereichte 1.3.2.0-Paket: WACK
Overall `PASS`, 24 Tests, 22 PASS, die zwei optionalen FAILs #58/#88; Log und
Paket-Hash stehen im [WACK-Beleg](cleanvm/2026-12-06-wack-1.3.2.0.txt) und im
[Paketstand](#paketstand).

Die deutsche Beschreibung liegt in Submission 1; `store/listing.md` ist die
gespeicherte Fassung ohne Temperatur. Die gespeicherten Zeichenzahlen –
1.828 Zeichen Beschreibung, 244 Zeichen Kurzbeschreibung, 20 Features – stehen
in der Tabelle [Deutsch: gespeicherte Listing-Felder](#deutsch-gespeicherte-listing-felder).
Preise und Verfügbarkeit, Eigenschaften, Altersfreigabe und Submission
Options sind vollständig ausgefüllt. Die Namensreservierung verfällt am
**4. März 2027**, wenn das Produkt bis dahin nicht zur Zertifizierung
übermittelt ist. Die übrigen Abschnitte liefern Details und Historie; den
Paketstand fasst [Paketstand](#paketstand) zusammen.

| | |
| --- | --- |
| Paketversion | 1.3.5.0 |
| Paketstand | 1.3.5.0 gebaut; 1.3.4.0 in Submission 3 zur Zertifizierung, Live-Version 1.3.2.0 |
| Paket-SHA256 | `7daf623767a2b8d21b630be6f3440fd38625a2c52684fc6735a0cbabdd41ddae` |
| Store-ID | `9MXZ7T3CXJ60` |
| Store-Paket | `artifacts\store\CustomWidgets-<Version>.appx` (unsigniert) |
| Gebautes Paket | [eingereichtes und lokales Paket](#paketstand) |
| Sauberes Gerät (historisch, 1.3.1.0) | Windows Sandbox (Build 26100), 2026-12-05: Laufzeit des Desktop-Hosts nachgewiesen – test-signiertes 1.3.1.0 installiert (Status `Ok`), Anbieter startet über den Startmenü-Eintrag als Prozess, schreibt `provider.log` und rendert beide Karten (Belege in `store\cleanvm\`); der frühere stille Nichtstart war Smart App Control (`0x800711C7`), nicht die App |
| Einreichung | Submission 1 (`1152921505702597734`), am 2026-12-06 nach dem Paket-/Listing-Tausch erneut zur Zertifizierung übermittelt; **Zertifizierung bestanden**, seit 2026-12-07 ca. 19:02 im Microsoft Store live (`In Microsoft Store`, Last modified `12/07/2026`); Paket 1.3.2.0; 1.3.1.0 wurde beim Speichern ersetzt; Belege: [Veröffentlichung](#veröffentlichung) |
| WACK | `artifacts\wack\WACK-1.3.2.0-store.xml` (eingereichtes 1.3.2.0-Paket, `7daf6237…`, erzeugt 2026-12-06 18:45:40, `PARTIAL_RUN=FALSE`): Overall `PASS`, 24 Tests, 22 PASS, DPI `PASS`, optionale FAILs #58/#88, XML-SHA256 `703a6cf7f6a6e33685dd0ee91c2fbbbb24d676ba4e7715428135855958c1a86d`, Report-ID `54564812b19544e479be1123ad339d99`; Log: [WACK-Beleg](cleanvm/2026-12-06-wack-1.3.2.0.txt) · historisch: `WACK-1.3.1.0-store.xml` (historischer Report, lokal nicht mehr vorhanden; 21:43-Build, `6848d9b5…`, erzeugt 2026-12-04 21:45:35): PASS, 24 Tests, 22 PASS, FAILs #58/#88, XML-SHA256 `110363021f29b7ba9ca3e4bff2aef788c265241bd9f1debb68cf5c9cc3007f53`, Report-ID `3a6f57f57c0e5326399346e72e19fee8` · `WACK-1.3.1.0-store-ca80fd83.xml` (historischer Report, lokal nicht mehr vorhanden; erzeugt 2026-12-05 19:36:58): PASS, 24 Tests, 22 PASS, FAILs #58/#88, XML-SHA256 `6f802e2bb3c93f552288f77de828eb76fc444105eb6a374a17414671cf1e6768`, Report-ID `a3af84e81c20db3ec50e3821056e5300` · alle `VALIDATION_TYPE=CommandLine` |
| Store-Screenshots | `store\screenshots\de\de-01…de-06`, Checker grün (sechs Motive). Die vier System-Aufnahmen `de-01`, `de-03`, `de-05` und `de-06` wurden am 2026-12-06 mit der Sideloading-Fassung 1.3.2.0 ersetzt und enthalten keine Temperatur-Kachel mehr; `de-02` und `de-04` blieben unverändert. `de-01` zeigt das Board mit beiden eigenen Karten, `de-03` das Vollbild mit der System-Karte, `de-05` den Host bei 4 % und `de-06` einen Host-Ausschnitt bei 50 %. Die vier neuen Motive erzeugt `scripts\Capture-StoreScreenshots.ps1` in einem Lauf ([Screenshot-README](screenshots/README.md)). Submission 1 trägt seit 2026-12-06 diese sechs Bilder in der Reihenfolge `de-01` bis `de-06`; nach dem Paket-Tausch erneut per SHA256 bestätigt: [Paket-Tausch-Beleg](cleanvm/2026-12-06-1.3.2.0-upload.md) |
| Test-Paket | `artifacts\store\CustomWidgets-test-<Version>.appx` (nur zum Testen) |
| Artefakt | `CustomWidgets-appx` bzw. `CustomWidgets-appx-test` (30 Tage) |
| Sprachen | Paket `de-DE`; deutsche Listing-Sprache `de-DE` („Eigene Widgets“), zusätzliche Listing-Sprache `en-US` („Custom Widgets“) in Submission 2 gespeichert und am 2026-12-15 zur Zertifizierung übermittelt ([Englischer Store-Name](#englischer-store-name-custom-widgets)) |
| Architektur | x64 (bewusst; kein ARM64-Paket in 1.3.x), Windows 11 ab Build 22621 |
| Signatur | keine lokale Signatur, der Store signiert das Paket |
| Startmenü | Eintrag vorhanden (kein `AppListEntry="none"`) |
| Workflow | [`.github/workflows/windows-store.yml`](../.github/workflows/windows-store.yml) |
| Release Notes | [`.github/windows-release-notes.md`](../.github/windows-release-notes.md) |

## Paketstand

Diese Tabelle fasst den Paketstand zusammen: welches Paket in Submission 1
liegt und welches lokal vorhanden ist. Die übrigen Abschnitte verweisen für
den aktuellen Stand hierher; Belege und Historieneinträge bleiben vollständig.

| Feld | Stand |
| --- | --- |
| In Submission 1 (`1152921505702597734`) | 1.3.2.0, SHA256 `7daf623767a2b8d21b630be6f3440fd38625a2c52684fc6735a0cbabdd41ddae`, 114,96 MiB (120.546.636 Bytes), gebaut 2026-12-06 18:42:48 aus dem sauberen Arbeitsbaum von `33d4d41`, `Verify-Appx.ps1` grün, WACK Overall `PASS`; hochgeladen, `Validated` und gespeichert; Zertifizierung bestanden, seit 2026-12-07 ca. 19:02 im Microsoft Store live |
| Lokal (1.3.2.0) | `artifacts\store\CustomWidgets-1.3.2.0.appx`: dieselbe Datei wie in Submission 1, SHA256 `7daf6237…`; Sideloading-Pendant: `artifacts\CustomWidgets.msix`, 1.3.2.0, SHA256 `1be4db82ca96ef8251ce2aaf2fbe5bebc0db4c53e1dc8f45d911a288aa739f67`, 115 MB (120.581.532 Bytes), Mtime 2026-12-06 17:06:10 |
| Lokal (1.3.1.0, historisch) | **Nicht mehr vorhanden:** `artifacts\store\CustomWidgets-1.3.1.0.appx` wurde durch den 1.3.2.0-Build ersetzt. Überliefert sind SHA256 `ca80fd83…`, 120.548.993 Bytes, Mtime 2026-12-05 19:23:08, die Sichtbarkeits-Korrektur, `Verify-Appx.ps1` grün und WACK Overall `PASS`; **nicht** in Submission 1; aus keinem Commit reproduzierbar |
| Nächste Schritte | Die Einreichung ist abgeschlossen: 1.3.2.0 ist seit 2026-12-07 ca. 19:02 im Microsoft Store live; die Live-Version wurde am 2026-12-08 mit `Get-StoreVersion.ps1` als 1.3.2.0 bestätigt ([Veröffentlichung](#veröffentlichung)). Lokal ist nichts mehr offen. Bei Änderungen eine neue Submission anlegen. |
| Belege | [Paket-Tausch-Beleg](cleanvm/2026-12-06-1.3.2.0-upload.md), [WACK-Beleg](cleanvm/2026-12-06-wack-1.3.2.0.txt); WACK-Befunde, Zeiten und Report-IDs: WACK-Zeile in der Tabelle oben; eingereichtes Paket: [Store-Einreichungen](#store-einreichungen); Reproduzierbarkeit/Commits: [Geprüfte Pakete](#geprüfte-pakete) |

## Veröffentlichung

**Stand 8. Dezember 2026:** Submission 1 hat die Zertifizierung bestanden; das
Paket 1.3.2.0 ist seit dem 7. Dezember 2026, ca. 19:02 Uhr, im Microsoft Store
live.

| Beleg | Ergebnis |
| --- | --- |
| Partner-Center-Übersicht (2026-12-08) | `In Microsoft Store`; „Your product is currently available in the Microsoft Store …“; Submission 1, Last modified `12/07/2026` |
| Store-Katalog (Markt DE) | `NhoartApps.EigeneWidgets_1.3.2.0_x64__3k56c0689t70p`, `LastModifiedDate 2026-12-07T18:02:08Z` (= 19:02 Uhr lokal) |
| `Get-StoreVersion.ps1 -StoreId 9MXZ7T3CXJ60` (2026-12-08) | Store „Eigene Widgets“, Paket `NhoartApps.EigeneWidgets_1.3.2.0_x64__3k56c0689t70p`, Version `1.3.2.0`, Store-Seite `https://apps.microsoft.com/detail/9MXZ7T3CXJ60` |
| Store-Seite | HTTP 200, Titel „Eigene Widgets – Kostenloser Download und Installation unter Windows“ |

Die Produktübersicht zeigt kein separates Zertifizierungsdatum; der Endstand
ist über den Status `In Microsoft Store` und das live ausgelieferte
1.3.2.0-Paket belegt.

## Architektur: x64-only in 1.3.x

Die Architektur-Entscheidung gilt für 1.3.x; die aktuelle Paketversion ist
1.3.2.0.

**Entscheidung (2026-12-04):** Die 1.3.x-Linie wird ausschließlich als
x64-Paket ausgeliefert. Ein zusätzliches ARM64-Paket wird für diese Linie
nicht gebaut. **x64-only wird damit für 1.3.x bewusst akzeptiert; ARM64 ist
nicht zugesagt. Die aktuelle Paketversion 1.3.2.0 folgt derselben
Entscheidung.** Für die x64-Freigabe ist kein ARM64-Paket nötig. Ein
ARM64-Paket wäre für native ARM64-Unterstützung und eine belastbare
ARM64-Store-Zusage nötig, nicht für die x64-Freigabe.

**Warum:**

- Microsoft empfiehlt für Widget-Provider ausdrücklich explizite
  Architekturen statt AnyCPU und nennt x64 und ARM64 als Beispiele
  ([Widget-Provider-Leitfaden](https://learn.microsoft.com/windows/apps/develop/widgets/create-widget-with-copilot)).
  x64 ist damit eine gültige, dokumentierte Provider-Architektur.
- Das in Submission 1 liegende 1.3.2.0-Paket (siehe
  [Paketstand](#paketstand)) ist als x64 gebaut, mit
  `Verify-Appx.ps1` und WACK geprüft und in Partner Center validiert. Eine
  zusätzliche Architektur wäre eine neue Paket- und Zertifizierungsrunde, keine
  bloße Änderung am vorhandenen Paket.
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
- ARM64 ist in 1.3.x **nicht zugesagt**: Es gibt kein ARM64-Paket und keine
  garantierte ARM64-Store-Auslieferung. Damit wird bewusst in Kauf genommen,
  dass ARM64-Nutzer die Store-Fassung von 1.3.x möglicherweise nicht erhalten.
  Auf ARM64 kann die x64-Fassung per Sideload unter Emulation laufen; für
  diese Version ist das weder getestet noch unterstützt.
- Das Store-Listing nennt entsprechend einen x64-Prozessor; an der
  Einreichung oder am eingereichten Paket 1.3.2.0 ändert diese Entscheidung
  nichts.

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

## 1.3.2: Board-Übertragung und Ende der Temperaturanzeige

Seit `c697e02` überträgt der Desktop-Host das gewählte Design optional auf
Board und Sperrbildschirm; `3f24122` hält die Beschriftungen bei vier
Systemwerten einzeilig; mit `846a85c` entfielen Temperatur-Kachel, Sampler und
Einstellung. Alles steht in `main` und ist seit dem 6. Dezember 2026 im eingereichten
1.3.2.0-Paket enthalten. Die Release Notes führen es im Abschnitt
`### Neu in 1.3.2`; das 1.3.1-Listing nannte es nicht. Das Manifest steht auf
1.3.2.0, der Build ist mit `Verify-Appx.ps1` und WACK geprüft (siehe
[Paketstand](#paketstand)); die neuen Screenshots und die temperaturfreien
Listing-Texte sind in Submission 1 gespeichert; die Zertifizierung ist bestanden,
1.3.2.0 ist seit 2026-12-07 ca. 19:02 im Microsoft Store live
([Veröffentlichung](#veröffentlichung)).

## So unterscheidet sich die Store-Fassung

| | Sideloading | Store (MSIX) |
| --- | --- | --- |
| Signatur | selbstsigniertes Entwicklungszertifikat | der Store signiert |
| Updates | eigener Updater: tägliche und manuelle GitHub-Release-Prüfung, Angebot im Desktop-Host und in den Einstellungen | automatisch über den Store |
| Identität | `CN=CustomWidgets Development` | Partner Center (`CN=<GUID>`) |
| Start mit Windows | StartupTask | StartupTask (unverändert) |
| Logs | `%LOCALAPPDATA%\CustomWidgets\logs` | gleicher Pfad, im paketierten LocalCache |
| Startmenü | Eintrag vorhanden | Eintrag vorhanden |

Die Store-Fassung hat keinen Selbstupdater und keine Updates-Oberfläche:
Der Store-Build kompiliert Update-Prüfung und Installer aus (`STORE_BUILD`,
gesetzt von `Build.ps1 -Store`) und erzeugt das Fenster-XAML ohne Banner,
ohne Update-Abschnitt der Einstellungen und mit einem Untertitel ohne
Update-Hinweis aus `DesktopHostWindow.xaml`; `Verify-Appx.ps1` prüft, dass das
Paket weder `api.github.com` noch
`UpdateBanner`/`SettingsUpdateSection`/`Nach Updates suchen`/`Update verfügbar`
enthält.
`runFullTrust` ist eine eingeschränkte Capability und wird bei der Einreichung
unter **Submission options** begründet; `globalMediaControl` ist eine allgemeine
Capability und braucht keine Freigabe. Die Texte stehen
[unten](#freigabetexte-für-die-einreichung).

## Englischer Store-Name „Custom Widgets“

**Stand 2026-12-15: in Partner Center umgesetzt und zur Zertifizierung
übermittelt.** Submission 2 (`1152921505702715202`) enthält das Listing `en-US`
mit dem Namen „Custom Widgets“, den englischen Texten und den sechs Screenshots
`de-01` bis `de-06`; Partner Center zeigt „Zertifizierung wird ausgeführt“.
Der Store-Katalog nennt „Custom Widgets“ erst nach der Veröffentlichung; bis
dahin liefert er für `en-US` weiter „Eigene Widgets“.

**Ziel.** Das deutsche Listing behält den Namen „Eigene Widgets“. Das englische
Store-Listing (zusätzliche Listing-Sprache `en-US`) heißt „Custom Widgets“,
damit englischsprachige Nutzer die App über einen englischen Namen finden. Der
Name im Store ist ein reservierter Produktname und wird in Partner Center je
Store-Listing über **Product name** gewählt; mehrere reservierte Namen pro App
sind dafür vorgesehen
([Manage app name reservations](https://learn.microsoft.com/en-us/windows/apps/publish/partner-center/msix/manage-app-name-reservations)).
Eine zusätzliche Listing-Sprache ist auch ohne Paket in dieser Sprache möglich
([Store listing info](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/add-and-edit-store-listing-info)).

**Was sich ändert und was nicht.**

- Listing `en-US`: Name „Custom Widgets“, englische Texte aus `store\listing.md`
  und dieselben sechs Screenshots `store\screenshots\de\de-01` bis `de-06`, weil
  die Oberfläche deutsch ist.
- Deutsches Listing, Paket 1.3.2.0 und der installierte Name ändern sich nicht.
  Startmenü, Widget-Picker und Fenstertitel kommen aus dem Paketmanifest und
  bleiben „Eigene Widgets“; das englische Listing nennt das im Beschreibungstext.
- Soll die App selbst englisch heißen (Startmenü, Picker), braucht das Paket
  `en-US`-Ressourcen mit lokalisiertem `DisplayName` und ein neues Paket. Das
  ist nicht Teil dieses Schritts.

**Partner-Center-Schritte.**

- [x] **Namen reservieren.** Apps and games → Eigene Widgets → **Product
      management → Manage app names** → **Reserve more names**: `Custom Widgets`
      → **Check availability** → **Reserve product name**. Erledigt am
      2026-12-15; der Name war frei, ein Ausweichname war nicht nötig.
- [x] **Listing-Sprache ergänzen.** App-Übersicht → **Add/remove languages** →
      **Manage additional languages** → **English (United States)** → **Update**
      → **Save**. Erledigt am 2026-12-15; unter „Languages supported by your
      packages“ bleibt `de-DE`.
- [x] **Neue Submission.** **Update** anlegen; das Paket 1.3.2.0 bleibt
      unverändert, eine Listing-Änderung braucht kein neues Paket. Submission 2
      (`1152921505702715202`) am 2026-12-15 angelegt; das Paket blieb
      `CustomWidgets-1.3.2.0.appx` (`Validated`).
- [x] **Englisches Listing füllen.** **Store listing → English (United States)**:
      **Product name** `Custom Widgets`; Kurzbeschreibung, Beschreibung, Features,
      Keywords, Copyright und Anforderungen aus `store\listing.md`; „What's new“
      leer; dieselben sechs Screenshots `de-01` bis `de-06`. Erledigt und
      gespeichert am 2026-12-15: Name „Custom Widgets“, Beschreibung
      (1.832 Zeichen), 20 Features, Kurzbeschreibung (228 Zeichen), Copyright,
      7 Keywords, sechs Screenshots; „Was ist neu“, kurzer Titel, Sprachtitel,
      Lizenzbedingungen und „Entwickelt von“ bleiben leer. Das deutsche Listing
      blieb unverändert.
- [ ] **Einreichen, veröffentlichen, prüfen.** Am 2026-12-15 zur Zertifizierung
      übermittelt; Partner Center zeigt „Zertifizierung wird ausgeführt“
      (Submission 2). Nach der Veröffentlichung den Katalog für `en-US` lesen:
      `curl -s "https://displaycatalog.mp.microsoft.com/v7.0/products?bigIds=9MXZ7T3CXJ60&market=US&languages=en-us"`.
      Erwartet: `"ProductTitle":"Custom Widgets"` und `Language: en-us`; für
      `de-DE` weiter `"ProductTitle":"Eigene Widgets"`. Danach diesen Abschnitt,
      die Tabellen und die Historie auf den neuen Stand ziehen.

`store\store.config.json` führt dafür `packageLanguages` (`de-DE`),
`listingLanguages` (`de-DE`, `en-US`) und `productNames`; `Build.ps1 -Store
-Check` prüft die Paketsprachen gegen die Manifest-Ressourcen, ein Listing je
Paketsprache und einen Namen je Listing. `CheckStoreScreenshots.ps1` prüft die
lokalen Ordner je Paketsprache und vergleicht mit `-StoreId` jedes Listing.

## Angaben für Partner Center

| Angabe | Eintrag | Quelle |
| --- | --- | --- |
| Produktname | deutsches Listing „Eigene Widgets“; englisches Listing „Custom Widgets“ (beide reservieren und eindeutig; siehe [Englischer Store-Name](#englischer-store-name-custom-widgets)) | Partner Center, `productNames` in `store\store.config.json` |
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

Im deutschen Listing müssen reservierter Produktname und `DisplayName` im
Manifest gleich sein („Eigene Widgets“), damit Store-Seite und App gleich heißen.
Das englische Listing heißt bewusst „Custom Widgets“; der installierte Name
bleibt „Eigene Widgets“ ([Englischer Store-Name](#englischer-store-name-custom-widgets)).
`Build.ps1 -Store -Check` prüft beide Regeln über `productNames` in
`store\store.config.json`.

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
   hochladen. Ein Paket mit niedrigerer Version entfernt Partner Center beim
   Speichern selbst („higher-versioned package“). Unter „Sprachen, die in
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
| Stift-/Ink-Eingabe | aus | das Zahnrad im Widget ist ein Symbol, keine Freihandeingabe |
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

Die Submission speichert den Grundpreis in der `Default`-Gruppe und deckt alle 240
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
- `scripts\Bump-Version.ps1 <Version>` hebt `Package.appxmanifest`, `app.manifest`,
  `README.md` und `store/README.md` an. `-Check` prüft diese vier und zusätzlich
  die Versionsangaben in `store/listing.md`, `store/screenshots/README.md` samt
  Release-Link, der Ersteinreichungs-Zeile und den Zertifizierungsnotizen; eine
  Abweichung oder ein doppelter Treffer endet mit Exit 1. `-Check -Tag v<Version>`
  prüft zusätzlich den Release-Tag.
- Regeln: vier Teile, der vierte ist `0`, und jede neue Einreichung muss höher
  sein als die im Store aktive Version; die erste eingereichte Paketversion war
  `1.3.1.0`. Die aktuelle Einreichung trägt `1.3.2.0`.
- Jede Version braucht in `.github\windows-release-notes.md` einen Abschnitt
  `### Neu in <major>.<minor>.<build>` mit mindestens einem Punkt;
  `scripts\Check-ReleaseNotes.ps1` prüft das, der Store-Build und der Workflow
  brechen sonst ab. Die Store-Texte „Was ist neu“ werden daraus abgeleitet.

## Prüfungen der Skripte

- `Build.ps1 -Store -Check`: Identität, Anzeigename, Store-ID-Format, Version,
  Sprachkonsistenz (`packageLanguages` gegen die Manifest-Ressourcen, ein Listing
  je Paketsprache, `productNames` je Listing; in einer Paketsprache muss der
  Listing-Name dem `DisplayName` im Manifest entsprechen),
  `runFullTrust` mit Hinweis auf die Begründung, `globalMediaControl` und
  Identitäts-Injektion in einer Manifest-Kopie.
- `Verify-Appx.ps1`: Store-Paket (unsigniert) gegen das gepackte
  `AppxManifest.xml` (Version, x64, `de-DE`, kein `AppListEntry="none"`,
  `runFullTrust` und `globalMediaControl`, Identität); es darf weder
  Updater-Endpunkt noch Updates-Oberfläche enthalten; gibt Größe und SHA256 aus.
  Das signierte Sideloading-MSIX prüft `Verify-Msix.ps1`.
- `Verify-Msix.ps1`: Sideloading-Paket gegen das Manifest (Identität, Publisher,
  Version, Tag), gültige Signatur und Übereinstimmung mit dem committeten
  Vertrauensanker `.github\sideload-signing.cer`, Updater-Endpunkt; gibt Größe
  und SHA256 aus.
- `Check-ReleaseNotes.ps1` wie oben, `CheckStoreScreenshots.ps1` wie unten.
- Der Store-Build erzeugt das Fenster-XAML ohne Updates-Banner, ohne
  Update-Abschnitt der Einstellungen und mit einem Untertitel ohne
  Update-Hinweis aus `DesktopHostWindow.xaml`
  (`scripts\New-StoreWindowXaml.ps1`, Target vor dem XAML-Compiler); der
  Sideload-Build kompiliert die Quelle unverändert.

## Geprüfte Pakete

Prüfkopien sind temporär und werden nach der Prüfung gelöscht; sie werden nicht
als Einreichung dokumentiert. Für das Store-Paket werden Dateiname, SHA256,
Workflow-Lauf, Commit und Datum bei der Einreichung in der Tabelle unten
festgehalten; die Quellen sind dann das Workflow-Artefakt (30 Tage) und das
später bei Partner Center hochgeladene Paket.

Die Store-Fassung lässt sich ohne lokale Testsigatur nicht installieren, weil
sie unsigniert ist. Geprüft sind Manifest, Identität, Sprachen und das Fehlen
von Updater und Banner; die Oberfläche entspricht der Sideload-Fassung.

Der eingereichte Store-Build 1.3.2.0 (siehe [Paketstand](#paketstand)) wurde
am 6. Dezember 2026 um 18:42:48 aus dem sauberen Arbeitsbaum von `33d4d41`
gebaut und mit `Verify-Appx.ps1` ohne `-TestIdentity` geprüft: 114,96 MiB
(120.546.636 Bytes),
SHA256 `7daf623767a2b8d21b630be6f3440fd38625a2c52684fc6735a0cbabdd41ddae`,
Identität `NhoartApps.EigeneWidgets`, Signatur `NotSigned`. WACK lief für
dieses Paket am 6. Dezember 2026: Overall `PASS`, 24 Tests, 22 PASS,
optionale FAILs #58/#88, Report-ID `54564812b19544e479be1123ad339d99`; der
[WACK-Beleg](cleanvm/2026-12-06-wack-1.3.2.0.txt) enthält Log und XML-Hash.
Das Manifest und der Build tragen 1.3.2.0; die vierte Versionsstelle bleibt 0,
weil der Store sie reserviert und `Bump-Version.ps1` das erzwingt.

Historisch: Der frühere, am 2026-12-04 hochgeladene Store-Build 1.3.1.0 (siehe
[Paketstand](#paketstand)) wurde am 4. Dezember 2026 um 21:43 aus einem uncommitteten Arbeitsbaum und der
Identität aus `6872d42` gebaut und mit `Verify-Appx.ps1` ohne `-TestIdentity`
geprüft: 114,9 MB (120.532.931 Bytes),
SHA256 `6848d9b5546655950e6bdc7dc64d3ea2e512f4a616b0af99393e6e2c6ab157b2`,
Identität `NhoartApps.EigeneWidgets`, Signatur `NotSigned`. WACK lief für den
21:43-Build und nach dem Neubau erneut für den lokalen Build
(`ca80fd83…`); Werte, Belege, Zeiten und Report-IDs: WACK-Zeile in der
Tabelle. Die WACK-Reports nennen die Paket-SHA nicht; die Zuordnung folgt über
Version 1.3.1.0 und die Report-Zeit (21:45:35 bzw. 19:36:58). Die
1.3.1.0-Paketdatei ist lokal nicht mehr vorhanden; der 1.3.2.0-Build hat sie
ersetzt. Überliefert sind Mtime 2026-12-05 19:23:08 und SHA256 `ca80fd83…`
laut [Status-Beleg](cleanvm/2026-12-05-status-check.txt); die Reports nennen die
Paketidentität
`NhoartApps.EigeneWidgets_1.3.1.0_x64__3k56c0689t70p`; `artifacts\` ist
gitignoriert. Der Lauf ist mit `appcert.exe reset` und
`appcert.exe test -appxpackagepath <Paket> -reportoutputpath <Report>` in einer
erhöhten Sitzung reproduzierbar; ohne erhöhte Sitzung startet `appcert.exe`
nicht („Der angeforderte Vorgang erfordert erhöhte Rechte“), und ein hängender
`appcert.exe`-Prozess blockiert weitere Läufe („Es können nicht mehrere
Instanzen dieser Anwendung gleichzeitig ausgeführt werden“). Ein
weiterer Anlauf am 2026-12-05 um 19:43 brach mit Exit `-1` ab und
überschrieb den vorhandenen Report nicht; der Grund ist nicht belegt (der
Report existierte bereits, ein hängender Prozess war nicht mehr sichtbar). Für
einen neuen Lauf einen eigenen Reportpfad verwenden. WACK ist eine statische
Zertifizierungsprüfung, kein Installations- oder Laufzeittest; den Laufzeittest
deckt der separate Nachweis auf einem sauberen Gerät ab. Der Commit `b964907`
entstand erst um 21:50, also nach dem Build; `ThemePalette.cs` und
`WidgetTheme.cs` sind inzwischen mit `c697e02` committet, der Build bleibt aber
vor beiden Commits. Das Paket ist damit aus keinem Commit reproduzierbar.
Der lokale Neubau entstand am 2026-12-05 um 19:23; die Sichtbarkeits-Korrektur
wurde erst um 20:13 mit `0f45642` committet, die Zusammenführung der
Sichtbarkeit auf `SetVisible` folgte um 21:32 mit `e81ce73`. Beim Build war
beides uncommittet; die DLL des Pakets enthält `SetDesktopVisible` und noch
kein `SetVisible`, also den Stand vor `e81ce73`. Auch dieser Build ist damit
aus keinem Commit reproduzierbar.
Die damals eingereichte Version war 1.3.1.0, weil der Store die vierte
Versionsstelle reserviert und sie 0 sein muss; `Bump-Version.ps1` erzwingt
das. 1.3.1.0 war damit der kleinste gültige Sprung.

Das 1.3.2.0-Paket wurde am 6. Dezember 2026 in Submission 1 hochgeladen,
validiert und gespeichert; es hat dort 1.3.1.0 ersetzt. Die Submission wurde
am 5. Dezember 2026 erstmals zur Zertifizierung übermittelt, am 6. Dezember
für den Screenshot-Tausch und danach für den Paket-/Listing-Tausch abgebrochen
und jeweils erneut übermittelt. Die Zertifizierung ist inzwischen bestanden;
1.3.2.0 ist seit dem 7. Dezember 2026 ca. 19:02 im Microsoft Store live
([Veröffentlichung](#veröffentlichung)). Die Identität aus `store.config.json` ist mit
`6872d42` committet und für den Tag-Workflow wirksam.

## Store-Einreichungen

| Version | Einreichung | Paket | Datum | Status |
| --- | --- | --- | --- | --- |
| 1.3.4.0 | Submission 3 (`1152921505702777906`) | Store-Paket 1.3.4.0 (120.547.079 Bytes, SHA256 `d93b597b08e5976b586c6f7b8e38729c37efdbfbf4ca01a6598aec1d96b8d47b`), gebaut am 2026-12-20 aus Tag `v1.3.4` (`2b1c946`), `Verify-Appx.ps1` grün; hochgeladen und `Validated`, ersetzt 1.3.2.0; Listing `de-DE` und `en-US` mit „Was ist neu“ für 1.3.3/1.3.4, Paket- und Listing-Status „Aktualisiert“; Zeitplan „Baldmöglichst“ (automatische Veröffentlichung nach bestandener Zertifizierung) | 2026-12-20 | zur Zertifizierung übermittelt, „Zertifizierung wird ausgeführt“ |
| 1.2.9.0 | — | Testpaket 1.2.9.0 (114,9 MB, SHA256 2266c72b…), verifiziert und gelöscht, nicht eingereicht | 2026-12-04 | nur Test |
| 1.3.0.0 | Submission 1 (`1152921505702597734`), Entwurf | Store-Paket 1.3.0.0 (114,9 MB, SHA256 d5d585b1…), Code `40f4a51`, Identität `6872d42`, hochgeladen und `Validated`; sechs Screenshots lokal geprüft, Partner-Center-Upload nicht lokal verifiziert; Beschreibung, Kurzbeschreibung, Features, Keywords, Copyright und vier Mindest-Systemanforderungen gespeichert | 2026-12-04 | Entwurf, nicht übermittelt (von 1.3.1.0 ersetzt) |
| 1.3.1.0 | Submission 1 (`1152921505702597734`) | Store-Paket 1.3.1.0 (114,9 MB, SHA256 6848d9b5…), gebaut 21:43 aus uncommittetem Arbeitsbaum (Commit `b964907` erst 21:50; `ThemePalette.cs`/`WidgetTheme.cs` seit `c697e02` committet), Identität `6872d42`, hochgeladen und `Validated`; ersetzt 1.3.0.0 | 2026-12-04 | am 2026-12-06 durch 1.3.2.0 ersetzt und entfernt (historisch) |
| 1.3.2.0 | Submission 1 (`1152921505702597734`) | Store-Paket 1.3.2.0 (114,96 MiB, SHA256 `7daf6237…`), gebaut 2026-12-06 18:42:48 aus `33d4d41`, `Verify-Appx.ps1` grün, WACK Overall `PASS`; hochgeladen und `Validated`, ersetzt 1.3.1.0; Listing-Texte ohne Temperatur, sechs Screenshots unverändert | 2026-12-06 | Zertifizierung bestanden; seit 2026-12-07 ca. 19:02 im Microsoft Store live, Last modified `12/07/2026` |
| 1.3.2.0 (Listing `en-US`) | Submission 2 (`1152921505702715202`) | Store-Paket 1.3.2.0 unverändert (`Validated`); zusätzliche Listing-Sprache `en-US` mit dem Namen „Custom Widgets“, englischen Texten und den sechs Screenshots `de-01` bis `de-06` | 2026-12-15 | zur Zertifizierung übermittelt, „Zertifizierung wird ausgeführt“ |

Die Submission enthält nach dem Speichern nur noch das Paket 1.3.2.0; 1.3.1.0
wurde von Partner Center als lower-versioned Paket ersetzt und entfernt.

## Deutsch: gespeicherte Listing-Felder

Stand: Submission 1 (`1152921505702597734`), 8. Dezember 2026,
**Zertifizierung bestanden**; 1.3.2.0 ist seit dem 7. Dezember 2026 ca. 19:02
im Microsoft Store live (Last modified `12/07/2026`).

| Feld | Stand |
| --- | --- |
| Beschreibung | in Submission 1 gespeichert (1.828 Zeichen, ohne Temperatur und ohne `1.3.1`); identisch mit `store/listing.md`, am 2026-12-06 nach dem Paket-Tausch gespeichert |
| Kurzbeschreibung | in Submission 1 gespeichert (244 Zeichen, ohne Temperatur und ohne `1.3.1`); identisch mit `store/listing.md` |
| Screenshots | sechs Felder in Submission 1 (`DesktopScreenshot1`–`6`) tragen seit dem 2026-12-06 den lokalen Satz `de-01` bis `de-06` ohne Temperatur-Kachel; nach dem Paket-Tausch wurden alle sechs Bildinhalte in der richtigen Reihenfolge erneut per SHA256 bestätigt ([Screenshot-README](screenshots/README.md)); Vollhashes: [Paket-Tausch-Beleg](cleanvm/2026-12-06-1.3.2.0-upload.md) |
| Produktfeatures | alle 20 gespeichert; Feature 4 und 18 ohne Temperatur, identisch mit `store/listing.md` |
| Keywords | alle 7 gespeichert |
| Copyright | gespeichert |
| Mindest-Systemanforderungen | die vier Anforderungen unten gespeichert; im CSV-Export als `MinimumHardwareReq1`–`4` |
| Empfohlene Systemanforderungen | bewusst leer; keine empfohlenen Anforderungen belegt |
| Kurzer Titel | bewusst leer; Xbox-spezifisch, kein kürzerer Name belegt |
| Sortierungstitel | bewusst leer; kein alternativer Sortiername belegt |
| Sprachtitel | bewusst leer; Xbox-/Kinect-spezifisch |
| Zusätzliche Lizenzbedingungen | bewusst leer; Standardlizenz ohne Zusätze |
| Entwickelt von | bewusst leer; kein Entwicklername belegt |
| Was ist neu | bewusst leer; erste und aktuelle Einreichung |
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
| 2026-12-04 | GitHub-Sideloading-Release 1.3.0 mit GPU-Auslastung und Update-Fehlerfällen veröffentlicht; damaliger Store-Entwurf: 1.3.0.0. |
| 2026-12-04 | Produkt „Eigene Widgets“ im Partner Center reserviert (Store-ID `9MXZ7T3CXJ60`), Identität in `store.config.json` eingetragen; `Build.ps1 -Store -Check` grün. |
| 2026-12-04 | Store-Paket 1.3.0.0 aus `40f4a51` und der Identität aus `6872d42` gebaut (114,9 MB, SHA256 `d5d585b1…`) und mit `Verify-Appx.ps1` ohne `-TestIdentity` geprüft; lag in `artifacts\store`. |
| 2026-12-04 | Identität und Store-ID mit `6872d42` committet und gepusht; die Dokumentation wurde anschließend nachgezogen. Der Tag-Workflow sieht die Identität jetzt. |
| 2026-12-04 | Submission 1 im Partner Center angelegt: Paket 1.3.0.0 hochgeladen und validiert, die sechs Screenshots des 1.3.0.0-Entwurfs und die deutsche Beschreibung gespeichert (Partner-Center-Stand, nicht lokal verifiziert); Entwurf, nicht übermittelt. Die am 4. Dezember gespeicherten Screenshots sind nicht die neuen 1.3.1.0-Aufnahmen. |
| 2026-12-04 | Optionale Listing-Felder im Entwurf gespeichert: Kurzbeschreibung, 20 Produktfeatures, 7 Keywords, Copyright und vier Mindest-Systemanforderungen; übrige optionale Felder bewusst leer; nichts eingereicht. |
| 2026-12-04 | Architektur für 1.3.0 bewusst auf x64 festgelegt: kein zusätzliches ARM64-Paket, ARM64 nicht zugesagt; Kriterien und Umsetzung für eine spätere ARM64-Version dokumentiert. Nichts eingereicht. |
| 2026-12-04 | Store-Paket 1.3.0.0 aus `2713d70` neu gebaut, mit `Verify-Appx.ps1` geprüft und WACK Overall `PASS`; damals nicht hochgeladen. |
| 2026-12-04 | Paketversion auf 1.3.1.0 erhöht: 1.3.0.1 ist nicht zulässig, weil der Store die vierte Versionsstelle reserviert; 1.3.1.0 ist der kleinste gültige Sprung. Paket neu gebaut (SHA256 `6848d9b5…`), `Verify-Appx.ps1` grün, WACK Overall `PASS`; in Submission 1 hochgeladen, `Validated` und gespeichert, ersetzt dort 1.3.0.0; nichts übermittelt. |
| 2026-12-05 | Sechs Store-Screenshots mit der Sideloading-Fassung 1.3.1.0 neu aufgenommen (Board, Jetzt läuft, System mit Temperatur-Kachel, Sperrbildschirm-Einstellungen, Desktop-Host, Lautstärke/Stumm); `CheckStoreScreenshots.ps1` grün; Submission 1 enthält sechs Screenshot-Felder (`DesktopScreenshot1`–`6`) mit sechs verschiedenen Asset-IDs; der Export von 15:13 ist überholt. Der Abgleich vom 2026-12-05 zeigte Abweichungen; am selben Tag durch den korrigierten Upload behoben (Eintrag unten). |
| 2026-12-05 | `store/listing.md` wortgleich mit dem gespeicherten Entwurf gezogen (2.007 Zeichen Beschreibung, 256 Kurzbeschreibung, 20 Features); die Board-Übertragung aus dem Text entfernt, weil sie nicht im 1.3.1.0-Paket steckt. |
| 2026-12-05 | Release Notes: Board-Übertragung und einzeilige Beschriftungen aus `Neu in 1.3.1` nach `Neu in 1.3.2` verschoben (`c697e02`, `3f24122` sind auf `main`, aber nicht im Paket). |
| 2026-12-05 | Sauberes Gerät: Laufzeit in Windows Sandbox nachgewiesen. Der frühere stille Nichtstart hatte eine Umgebungsursache: Smart App Control stand im sauberen Image auf `VerifiedAndReputablePolicyState=1` und blockierte das selbstsignierte Testpaket (AppModel-Runtime 207 `0x800711C7`, „Anwendungssteuerungsrichtlinie hat diese Datei blockiert“). Mit SAC aus startet der Anbieter: Prozess 7228, `provider.log` mit „Desktop host window loaded“ und „Widget provider initialized“, beide Karten im Screenshot. |
| 2026-12-05 | Screenshot-Upload erneut versucht (historisch): Die Kachel-Vorschau war damals nicht beurteilbar, der Ordner-Import scheiterte; der spätere Upload über die Listing-Seite war erfolgreich. Der Abgleich vom 2026-12-05 zeigte Abweichungen; am selben Tag durch den korrigierten Upload behoben (Eintrag unten). Der Export von 15:13 ist überholt. |
| 2026-12-05 | WACK für den neu gebauten Submission-Kandidaten `ca80fd83…` ausgeführt: Overall `PASS`, Report `artifacts\wack\WACK-1.3.1.0-store-ca80fd83.xml` (historischer Report, lokal nicht mehr vorhanden; erzeugt 19:36:58); der Lauf braucht eine erhöhte Sitzung, nichts wurde hochgeladen. Details: WACK-Zeile in der Tabelle. |
| 2026-12-05 | Submission 1 zur Zertifizierung übermittelt: Status `In certification`, Pre-processing läuft; Zertifizierung einige Stunden bis drei Werktage, Veröffentlichung danach automatisch. |
| 2026-12-05 | Screenshot-Abgleich read-only: Eingereichtes Feld 2 war eine Dublette von Feld 4, der eigene Jetzt-läuft-Screenshot fehlte; Ablauf und Zahlen im [Vergleich](cleanvm/2026-12-05-partner-center-vergleich.md). Nichts geändert, nichts hochgeladen, nichts eingereicht. |
| 2026-12-05 | Screenshot-Korrektur umgesetzt: Zertifizierung abgebrochen, alle sechs Screenshot-Felder in Submission 1 durch `de-01` bis `de-06` ersetzt, Export und sechs SHA256-Abgleiche geprüft; Submission 1 erneut zur Zertifizierung übermittelt (`In certification`). Paket und Listing-Texte unverändert. Beleg: [Upload](cleanvm/2026-12-05-upload.md). |
| 2026-12-05 | Temperaturanzeige vollständig entfernt: ACPI-Sampler, Snapshot-Feld, Karte, Desktop-Host, Einstellung, Tests und Doku; `store/listing.md` nennt keine Temperatur mehr, die vier System-Screenshots sind für die nächste Submission neu aufzunehmen. |
| 2026-12-06 | Die vier System-Screenshots `de-01`, `de-03`, `de-05` und `de-06` mit der Sideloading-Fassung 1.3.2.0 ersetzt; keine Temperatur-Kachel mehr, `CheckStoreScreenshots.ps1` grün. `de-01` zeigt das Board mit beiden eigenen Karten als 1366 × 768-Ausschnitt, `de-03` das Vollbild (1920 × 1032) mit der System-Karte, `de-05` den Host bei 4 % und `de-06` einen 1366 × 768-Ausschnitt desselben Hosts bei 50 %. Aufnahme: `scripts\Capture-StoreScreenshots.ps1`; zu diesem Zeitpunkt noch nicht hochgeladen. |
| 2026-12-06 | Sechs Store-Screenshots in Submission 1 hochgeladen: Zertifizierung abgebrochen, die bisherigen sechs Bilder entfernt und `de-01` bis `de-06` in dieser Reihenfolge neu hochgeladen; gespeichert, nach dem Neuladen per SHA256 in Reihenfolge und Inhalt bestätigt. Anschließend erneut zur Zertifizierung übermittelt (`In certification`); Paket 1.3.1.0 und Listing-Texte damals unverändert. Beleg: [Upload](cleanvm/2026-12-06-upload.md). |
| 2026-12-06 | Vollständiger Paket-Tausch auf 1.3.2.0: Zertifizierung abgebrochen, `CustomWidgets-1.3.2.0.appx` (SHA256 `7daf6237…`) hochgeladen und gespeichert, 1.3.1.0 entfernt; Beschreibung (1.828 Zeichen), Kurzbeschreibung (244) und 20 Features ohne Temperatur gespeichert; die sechs Screenshots blieben unverändert und wurden erneut per SHA256 bestätigt. WACK Overall `PASS`; erneut eingereicht, Status `In certification`, Last modified `12/06/2026`. Beleg: [Paket-Tausch](cleanvm/2026-12-06-1.3.2.0-upload.md), [WACK](cleanvm/2026-12-06-wack-1.3.2.0.txt). |
| 2026-12-07 | Zertifizierung bestanden: Partner Center wechselte auf `In Microsoft Store` (Submission 1, Last modified `12/07/2026`); der Store-Katalog meldet `NhoartApps.EigeneWidgets_1.3.2.0_x64__3k56c0689t70p` mit `LastModifiedDate 2026-12-07T18:02:08Z`, also live seit ca. 19:02 Uhr. Beleg: [Veröffentlichung](#veröffentlichung). |
| 2026-12-08 | Live-Version mit `Get-StoreVersion.ps1 -StoreId 9MXZ7T3CXJ60` bestätigt (1.3.2.0, Store-Seite HTTP 200); `store/README.md` und der [Paket-Tausch-Beleg](cleanvm/2026-12-06-1.3.2.0-upload.md) auf den Endstand gezogen. |
| 2026-12-15 | Englisches Store-Listing (zusätzliche Listing-Sprache `en-US`) mit dem Namen „Custom Widgets“ vorbereitet: englische Texte in `store/listing.md`, `packageLanguages`/`listingLanguages`/`productNames` in `store/store.config.json`, Prüfungen in `Build.ps1 -Store -Check` und `CheckStoreScreenshots.ps1` angepasst. |
| 2026-12-20 | Lokale Paketkopien nach der Einreichung gelöscht: `artifacts\store\CustomWidgets-1.3.2.0.appx`, `artifacts\store\CustomWidgets-1.3.4.0.appx`, `SHA256SUMS.txt`, `layout`, `publish` und `artifacts\CustomWidgets.msix`. |
| 2026-12-20 | Submission 3 (`1152921505702777906`) mit `CustomWidgets-1.3.4.0.appx` (SHA256 `d93b597b…`, gebaut aus Tag `v1.3.4`) eingereicht: Paket hochgeladen, `Validated`, ersetzt 1.3.2.0; „Was ist neu“ für `de-DE` und `en-US` mit Format zurücksetzen, Skalierungs-Fix nach Remote Desktop und Standardposition mittig gefüllt; Zeitplan „Baldmöglichst“; Status „Zertifizierung wird ausgeführt“. |
| 2026-12-25 | Feature „Widget-Karten ein- und ausblenden“ in den Desktop-Host-Einstellungen umgesetzt (zwei Schalter „Jetzt läuft“ und „System“, gespeichert in `desktop-host.json`, Standard beide an); Version auf 1.3.5.0 erhöht, Release Notes und „Was ist neu“ für `de-DE`/`en-US` ergänzt; Store-Paket `CustomWidgets-1.3.5.0.appx` (120.548.016 Bytes, SHA256 `4d170a2b…`) gebaut, `Verify-Appx.ps1` grün, noch nicht in Partner Center hochgeladen. |
| 2026-12-15 | Englisches Listing in Partner Center umgesetzt: Name „Custom Widgets“ reserviert, Listing-Sprache `en-US` in Submission 2 (`1152921505702715202`) ergänzt, Listing gefüllt (Beschreibung 1.832 Zeichen, 20 Features, Kurzbeschreibung 228 Zeichen, Copyright, 7 Keywords) und mit den sechs Screenshots `de-01` bis `de-06` gespeichert; Paket 1.3.2.0 unverändert. Anschließend zur Zertifizierung übermittelt, Status „Zertifizierung wird ausgeführt“. Der Katalog `en-US` nennt „Custom Widgets“ erst nach der Veröffentlichung. |

## Was ist neu

Für Submission 3 (1.3.4.0) ist das Feld in Partner Center für beide Listings
gefüllt:

- `de-DE`: „Format zurücksetzen“ in den Desktop-Host-Einstellungen stellt
  Standardgröße und Standardposition wieder her; die übrigen Einstellungen
  bleiben erhalten. Nach einer Remote-Desktop-Sitzung oder einer Änderung der
  Windows-Skalierung übernimmt der Host die neue Skalierung und setzt Größe und
  Position neu. Die Widgets starten jetzt mittig auf dem Hauptbildschirm – beim
  ersten Start, nach der Installation und nach „Format zurücksetzen“; frei
  verschieben und Einrasten an der Bildschirmmitte bleiben erhalten.
- `en-US`: dieselben drei Punkte auf Englisch (Reset layout, Scaling, Default
  position).

Die Texte stehen in `store\listing.md` und werden aus
`.github\windows-release-notes.md` abgeleitet. Bei der **ersten** Einreichung
bleibt das Feld „Was ist neu in dieser Version“ in Partner Center leer; ab dem
ersten Update steht dort der Abschnitt `### Neu in <version>`, höchstens 1.500
Zeichen. Für die erste Einreichung (1.3.1) gibt es keinen Text; die aktuelle
1.3.2.0-Einreichung lässt das Feld ebenfalls leer. Der Text für 1.3.2 steht
nur in `.github\windows-release-notes.md` und wurde nicht eingetragen.

## Screenshots

Anforderungen: mindestens ein Screenshot, höchstens zehn, PNG, 1366 × 768 bis
3840 × 2160, maximal 50 MB, deutsche Oberfläche, keine Fensterrahmen anderer
Apps oder Betriebssysteme und keine zusätzlichen Logos, Icons oder Werbetexte
im Bild. Die Motiv- und Aufnahmehinweise stehen in
[`screenshots/README.md`](screenshots/README.md); der Abschnitt „Stand nach dem
Upload“ nennt den aktuellen Upload-Stand, der Abgleichsabschnitt beschreibt den
Stand **vor** der Korrektur und ist durch den [Upload-Beleg vom 6. Dezember
2026](cleanvm/2026-12-06-upload.md) überholt.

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

Partner Center erlaubt 6.000 Zeichen; der Text unten bleibt darunter. Der Text
gilt für die Einreichung von 1.3.2.0 und ist in Submission 1 mit dieser
Versionsangabe gespeichert.

> Eigene Widgets is a Windows 11 widget provider with an optional desktop host.
> It has no main window and no sign-in. The Store build has no network access
> and no updater. The UI and this listing are in German. Version 1.3.5.0.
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
>    battery, and the GPU tile when no GPU counters are available.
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

## Sauberes Gerät: Laufzeitnachweis (2026-12-05)

> Stand 1.3.1.0. Die im Screenshot sichtbare Temperatur-Kachel ist inzwischen
> aus der App entfernt; der Nachweis belegt die damalige Fassung.

Windows Sandbox, Build 26100, frisches Image, test-signiertes 1.3.1.0-Paket
(Selbstsignatur auf `CN=4C6F0CE5-5A19-4199-945D-0218158D3762`, Zertifikat in
`TrustedPeople` und `Root`). Belege und die Zuordnung, welche Datei welche
Aussage belegt, stehen in [`cleanvm/INDEX.md`](cleanvm/INDEX.md).

**Ursache des früheren stillen Nichtstarts.** Nicht die App, sondern die
Anwendungssteuerung des sauberen Images: `HKLM\SYSTEM\CurrentControlSet\Control\CI\Policy`
stand auf `VerifiedAndReputablePolicyState = 1`, also Smart App Control im
Erzwingungsmodus. Jeder Startversuch endete damit in
`Microsoft-Windows-AppModel-Runtime/Admin` Ereignis 207
„0x800711C7 … kann nicht erstellt werden“ und, beim direkten Aufruf der EXE, in
„Eine Anwendungssteuerungsrichtlinie hat diese Datei blockiert“. Smart App
Control lässt nur Code mit Reputation oder Signatur einer vertrauenswürdigen
Zertifizierungsstelle zu; eine Selbstsignatur erfüllt beides nicht. Das im Store
gelistete Paket wird von Microsoft signiert und ist davon nicht betroffen.

**Nachweis nach dem Abschalten** (`VerifiedAndReputablePolicyState = 0` plus
Neustart):

- `Add-AppxPackage` als angemeldeter Benutzer: Status `Ok`; das
  Testzertifikat muss in `TrustedPeople` **und** `Root` liegen,
  `NhoartApps.EigeneWidgets_1.3.1.0_x64__3k56c0689t70p`.
- Start über den Startmenü-Eintrag (`shell:AppsFolder\…!WidgetProvider`):
  Prozess 7228 läuft, Ereignis 201 „Der Prozess 7228 … wurde erstellt“.
- Log unter
  `%LOCALAPPDATA%\Packages\NhoartApps.EigeneWidgets_3k56c0689t70p\LocalCache\Local\CustomWidgets\logs\provider.log`:
  „Starting desktop host.“, „Desktop host window loaded.“, „Desktop host window
  positioned on the desktop.“, „Global media session manager initialized.“,
  „Thermal zone counters opened.“
- Bildschirmfoto: beide Karten gerendert (Jetzt läuft mit Lautstärkeregler und
  „Ausgabe: Remoteaudio“, System mit CPU 5 %, RAM 46 %, GPU 0 %,
  „1,8 von 4,0 GB“, „Aktualisiert um 17:05“), dazu die Windows-Meldung, dass der
  Starttask eingerichtet ist.
- COM-Aktivierung der Klasse `59D3A472-B0E7-45FC-865B-68863B7D3DC3` (der Weg,
  den das Widget-Board nimmt): Objekt erstellt, zweiter Prozess 7808, Log
  „Widget provider initialized.“

**Grenze des Sandbox-Images.** Das Image enthält kein Web Experience Pack
(`MicrosoftWindows.Client.WebExperience` fehlt, `Microsoft.Widgets*` = 0), also
auch kein Widget-Board. Die COM-Aktivierung des Anbieters gelingt, aber
`WidgetManager.GetDefault()` endet dort erwartungsgemäß mit
`COMException (0x80040154): Klasse nicht registriert`; das Log hält das als
„Could not query running widgets during startup.“ fest. Das Board selbst ist
deshalb weiterhin nur auf dem Entwicklungsrechner prüfbar.

## Laufzeittest auf dem Entwicklungsrechner (2026-12-05)

Getestet wurde das test-signierte Sideload-Paket `artifacts\CustomWidgets.msix`,
nicht das unsignierte Store-Paket unter `artifacts\store`. Der Build unter
diesem Pfad wird weiter gebaut; der früher dokumentierte Build `577d1fc3…` ist
durch Neu-Builds ersetzt, installiert wurde `8513cfec…`.

| Lauf | Paket | Version | EXE SHA256 | Deployment |
| --- | --- | --- | --- | --- |
| Installation, `Add-AppxPackage -ForceUpdateFromAnyVersion` | `artifacts\CustomWidgets.msix` (`e88d7e9c…`) | 1.3.1.0 | `8513cfec…` | Ereignis 400, 18:16:53 |
| Rollback, gleiches Kommando | `Downloads\CustomWidgets-1.3.0.msix` (`e67bac8f…`) | 1.3.0.0 | `eb3ca230…` | Ereignis 400, 18:18:31 |

Ein erster Versuch um 17:58:07 endete mit Ereignis 638 (`0x80073D02`), weil der
Anbieter noch lief (das Ereignis nennt `CustomWidgets.WidgetProvider`); ein Add
von 1.3.0.0 um 18:05:54 (Ereignis 400) liegt zwischen Ablehnung und Test. Nach
dem Beenden liefen beide Testläufe durch: Status `Ok`, die installierte EXE war
jeweils identisch mit der EXE im Paket. Der getestete 1.3.1.0-Stand war nur bis
zum Rollback vorhanden; inzwischen ist ein Neu-Build installiert (`2b465c1f…`,
Ereignis 400 um 18:47:34), nicht der getestete `8513cfec…`.

Im Board erschienen beide Karten: System mit 4 % CPU, 46 % RAM, 0 % GPU,
17 °C, 12 Kernen, 7,2/16 GB und 1,0 GB VRAM samt Messringen („Aktualisiert
um 18:17“), Wiedergabe mit „JETZT LÄUFT / Keine Wiedergabe“; beide tragen den
türkisen Akzentstreifen und Verlauf des Board-Designs (`BoardThemePublisher`).

![Widget-Board mit beiden Karten](host-test/2026-12-05-board-1.3.1.png)

## Auftragsstand: fünf Punkte

**Kanonisch:** Diese Tabelle ist die einzige Statusstelle der fünf Punkte. Alle
anderen Abschnitte verweisen für die fünf Punkte hierher und wiederholen deren
Stand nicht.

| Punkt | Status | Beleg | Fehlende Voraussetzung / nächster Schritt |
| --- | --- | --- | --- |
| Store-Screenshots | erledigt | Am 2026-12-06 alle sechs Felder in Submission 1 durch `de-01` bis `de-06` ersetzt; nach dem Neuladen sechs SHA256-Abgleiche grün: [`cleanvm/2026-12-06-upload.md`](cleanvm/2026-12-06-upload.md) | — |
| Screenshot-Vollständigkeit | erledigt | Negativ belegt für den Stand vor der Korrektur: Read-only-Abruf und byte-/Pixelvergleich abgeschlossen; der damals eingereichte Satz enthielt nicht den vollständigen lokalen Satz. Beleg: [Vergleich](cleanvm/2026-12-05-partner-center-vergleich.md) mit Originalen in `cleanvm/partner-center-2026-12-05/`. Seit dem Upload vom 2026-12-06 enthält Submission 1 den vollständigen Satz in der Reihenfolge `de-01` bis `de-06` ([Upload-Beleg](cleanvm/2026-12-06-upload.md)) | — |
| `runFullTrust` | erledigt (Veröffentlichung 2026-12-07) | Zertifizierung bestanden; 1.3.2.0 ist mit der Capability im Store live ([Veröffentlichung](#veröffentlichung)); Manifest: `src/WidgetProvider/Package.appxmanifest:175`, Begründung in den Zertifizierungsnotizen | — |
| Live-Version | erledigt (Veröffentlichung 2026-12-07) | `Get-StoreVersion.ps1 -StoreId 9MXZ7T3CXJ60` meldet am 2026-12-08 `NhoartApps.EigeneWidgets_1.3.2.0_x64__3k56c0689t70p`, Version `1.3.2.0` ([Veröffentlichung](#veröffentlichung)) | — |
| Alte Prüfkopien | erledigt | Beide Pfade sind entfernt (Nachweis im [Status-Beleg](cleanvm/2026-12-05-status-check.txt)); Löschbeleg: [`cleanvm/2026-12-05-deleted-copies.txt`](cleanvm/2026-12-05-deleted-copies.txt) | — |

**Stand 8. Dezember 2026: alle fünf Punkte erledigt.**

Die fünf Punkte, ihre Belege und die konkreten nächsten Schritte stehen
ausschließlich in der Tabelle oben. Lokaler Prüflauf und Store-Abfrage
(2026-12-05, read-only): [Status-Beleg](cleanvm/2026-12-05-status-check.txt).

## Quellen

- [Store readiness checklist for MSIX apps](https://learn.microsoft.com/en-us/windows/apps/publish/store-readiness-checklist)
- [App screenshots, images, and trailers](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/screenshots-and-images)
- [App capability declarations](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/app-capability-declarations)
- [Submission options](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/manage-submission-options)
- [Age ratings for MSIX apps](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/age-ratings)

## Offene Punkte

Die fünf Punkte dieses Auftrags – inklusive der beiden externen Gates – stehen
ausschließlich unter [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte);
die Tabellen hier und die Checkliste verweisen dorthin. Der Laufzeitnachweis steht unter
[Laufzeittest auf dem Entwicklungsrechner](#laufzeittest-auf-dem-entwicklungsrechner-2026-12-05).

| Punkt | Blockiert die Einreichung | Stand / Beleg |
| --- | --- | --- |
| Partner-Center-Konto und Produktname | nein | erledigt (reserviert 2026-12-04; Einreichung bis 2027-03-04, sonst verfällt der Name) |
| `store.config.json` mit Identität, Anzeigename, Store-ID | nein | erledigt (Store-ID `9MXZ7T3CXJ60`; mit `6872d42` committet) |
| Preise/Verfügbarkeit, Eigenschaften, Altersfreigabe, Submission Options | nein | erledigt (vollständig und mit Submission 1 übermittelt; kostenlos für alle 240 Märkte, IARC 3+/USK 0, Begründung und Zertifizierungsnotizen gespeichert) |
| Datenschutz-URL gepusht (Support-URL ist bereits öffentlich) | nein | erledigt (Commit `fff2a97`) |
| Freigabe `globalMediaControl` | nein (allgemeine Capability) | erledigt: keine Freigabe nötig (siehe [`README.md`](../README.md)) |
| Store-Paket bauen | nein | erledigt (siehe [Paketstand](#paketstand)); Belege: WACK-Zeile in der Tabelle, [Geprüfte Pakete](#geprüfte-pakete) |
| Neuen Store-Build in Partner Center hochladen und validieren | nein | erledigt für Submission 1 (1.3.2.0, siehe [Paketstand](#paketstand)); der Upload hat 1.3.1.0 ersetzt und ist `Validated` |
| Windows App Certification Kit | empfohlen, nicht blockierend | erledigt für das eingereichte 1.3.2.0-Paket: Overall `PASS`, 24 Tests, 22 PASS, optionale FAILs #58/#88; [WACK-Beleg](cleanvm/2026-12-06-wack-1.3.2.0.txt); historische 1.3.1.0-Läufe: WACK-Zeile in der Tabelle |
| Beschreibung und Features auf 1.3.2.0 nachziehen | nein | erledigt (2026-12-06): Beschreibung 1.828 Zeichen, Kurzbeschreibung 244 Zeichen, 20 Features, alle ohne Temperatur/`1.3.1`; in Submission 1 gespeichert und nach dem Neuladen geprüft |
| Test auf sauberem Gerät/VM | empfohlen, nicht blockierend | erledigt für 1.3.1.0 (2026-12-05): Laufzeit in Windows Sandbox nachgewiesen (Prozess, Log, gerenderte Karten, COM-Aktivierung, siehe „Sauberes Gerät: Laufzeitnachweis“); das Widget-Board selbst fehlt im Sandbox-Image, deshalb dort nicht prüfbar; für 1.3.2.0 noch nicht gelaufen |
| Board-Übertragung im 1.3.2.0-Paket | nein | erledigt: Release Notes führen sie unter `Neu in 1.3.2`; das eingereichte 1.3.2.0-Paket und die Listing-Fassung sind gespeichert (siehe [Paketstand](#paketstand)) |
| Einreichung zur Zertifizierung | nein | erledigt: am 2026-12-06 erneut übermittelt, Zertifizierung bestanden; 1.3.2.0 seit 2026-12-07 ca. 19:02 im Microsoft Store live ([Veröffentlichung](#veröffentlichung)); Status im [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte) |
| Listing-Texte, Release Notes, Zertifizierungsnotizen | nein | für Submission 1 (1.3.2.0) gespeichert: Beschreibung, Kurzbeschreibung, Features, Keywords, Copyright, vier Mindest-Systemanforderungen und Zertifizierungsnotizen; die gespeicherten Texte sind temperatur- und `1.3.1`-frei, „Was ist neu“ bleibt bei der ersten und der aktuellen 1.3.2.0-Einreichung leer; übrige optionale Felder bewusst leer (siehe „Deutsch: gespeicherte Listing-Felder“) |
| Englischer Store-Name „Custom Widgets“ (Listing `en-US`) | nein | erledigt (2026-12-15): Name reserviert, Sprache `en-US` in Submission 2 ergänzt, Listing gefüllt und gespeichert, zur Zertifizierung übermittelt („Zertifizierung wird ausgeführt“); der Katalog folgt nach der Veröffentlichung; Schritte: [Englischer Store-Name](#englischer-store-name-custom-widgets) |

## Checkliste

Status der fünf Punkte: [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte).

### Lokal vorbereitet

- [x] Datenschutz- und Support-URL gepusht und ohne Anmeldung erreichbar.
- [x] Partner-Center-Identität in `store.config.json`, `-Store -Check` ohne
      Platzhalter läuft durch.
- [x] Store-Paket 1.3.2.0 gebaut (2026-12-06 18:42:48 aus `33d4d41`,
      SHA256 `7daf6237…`) und mit `Verify-Appx.ps1` ohne `-TestIdentity` geprüft.
- [x] WACK für das eingereichte 1.3.2.0-Paket ausgeführt: Overall `PASS`,
      24 Tests, 22 PASS, optionale FAILs #58/#88; [WACK-Beleg](cleanvm/2026-12-06-wack-1.3.2.0.txt).
- [x] Historisch: 1.3.1.0 am 2026-12-04/05 gebaut, mit `Verify-Appx.ps1` und
      WACK geprüft; beide 1.3.1.0-Läufe sind in der WACK-Zeile der Tabelle
      belegt.
- [x] `Bump-Version.ps1 -Check` und `Check-ReleaseNotes.ps1` laufen durch.
- [x] `CheckStoreScreenshots.ps1` läuft durch (ggf. mit `-SkipLockScreen`).
- [x] Beschreibung und sechs Screenshots lokal geprüft (die vier
      System-Aufnahmen am 2026-12-06 mit der Sideloading-Fassung 1.3.2.0 neu
      aufgenommen, `CheckStoreScreenshots.ps1` grün); Status:
      [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte).
- [x] Laufzeit auf sauberem Gerät nachgewiesen (Windows Sandbox, 2026-12-05):
      Prozess, `provider.log`, beide gerenderten Karten, COM-Aktivierung; Belege
      in `store\cleanvm\`.
- [x] Alte Prüfkopien von Paketen gelöscht; Beleg und Status:
      [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte).

### Partner-Center-Submission (übermittelt)

- [x] Paket 1.3.2.0 (SHA256 `7daf6237…`; siehe [Paketstand](#paketstand)) in
      Partner Center hochgeladen, `Validated` und gespeichert; es ersetzt dort
      1.3.1.0. Partner Center lehnt ein Paket mit gleicher Version und anderem
      Inhalt ab, deshalb der Versionssprung; die Submission wurde am 2026-12-06
      nach dem Paket- und Listing-Tausch erneut übermittelt.
- [x] Unter „Sprachen, die in Paketen unterstützt werden“ steht `de-DE`.
- [x] Preise/Verfügbarkeit (kostenlos, alle 240 Märkte), Eigenschaften
      (Personalisierung, Datenschutz, Website, Support) und Altersfreigabe
      (IARC 3+, USK 0/„Freigegeben ohne Altersbeschränkung“) in Submission 1 gespeichert.
- [x] Zertifizierungsnotizen inklusive `runFullTrust`-Begründung in Submission 1
      gespeichert; Freigabestatus: [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte).
- [x] Beschreibung, Kurzbeschreibung, Features, Keywords und Copyright aus
      `store\listing.md` im deutschen Listing gespeichert; Beschreibung und
      Features sind ohne Temperatur/`1.3.1`, „Was ist neu“ bleibt leer.
- [x] Vier Mindest-Systemanforderungen aus `store\listing.md` gespeichert;
      empfohlene Anforderungen und übrige optionale Felder bewusst leer.

### Offene externe Schritte

Status und Belege: [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte);
Laufzeitnachweis: [Laufzeittest auf dem Entwicklungsrechner](#laufzeittest-auf-dem-entwicklungsrechner-2026-12-05).

- [x] Screenshot-Slots read-only geprüft (Abgleich, 2026-12-05); Vollständigkeit
      negativ belegt; Beleg:
      [`cleanvm/2026-12-05-partner-center-vergleich.md`](cleanvm/2026-12-05-partner-center-vergleich.md).
- [x] Korrigierten Screenshot-Satz hochgeladen und Submission 1 neu eingereicht
      (2026-12-05, sechs Slots ersetzt, Assets per SHA256 geprüft); Beleg:
      [`cleanvm/2026-12-05-upload.md`](cleanvm/2026-12-05-upload.md).
- [x] Externe Microsoft-Gates (`runFullTrust`-Freigabe und Live-Version):
      erledigt (Veröffentlichung 2026-12-07); Zertifizierung bestanden, 1.3.2.0 live
      ([Veröffentlichung](#veröffentlichung)); Status:
      [Auftragsstand: fünf Punkte](#auftragsstand-fünf-punkte).
- [x] Paket 1.3.2.0 und Listing zur Zertifizierung übermittelt und nach dem
      Paket-/Listing-Tausch erneut eingereicht (2026-12-06); Zertifizierung
      bestanden, 1.3.2.0 seit 2026-12-07 ca. 19:02 im Microsoft Store live
      ([Veröffentlichung](#veröffentlichung)).
