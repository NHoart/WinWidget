# Eigene Widgets für Windows 11

Eine paketierte C#/.NET-10-App (WPF, Windows App SDK 2.6.4), die zwei eigene Widgets für das Windows-11-Widgets-Board und den Sperrbildschirm bereitstellt. Zusätzlich startet bei der Anmeldung ein schlanker Desktop-Host, der dieselben Karten direkt auf dem Desktop in sechs wählbaren Designs anzeigt und bedienbar macht (sichtbar, sobald der Desktop den Vordergrund hat – nach dem Anmelden per Klick auf die Desktopfläche oder Win+D; bei einer App im Vordergrund bleibt er ausgeblendet; ein echter Anmeldevorgang ist dabei nicht geprüft); die Designs lassen sich optional auch auf Board und Sperrbildschirm übertragen. Die Sideloading-Fassung prüft außerdem einmal täglich GitHub-Releases und bietet eine neue Version im Desktop-Host und in den Einstellungen zur Installation an (siehe [Updates (Sideloading)](#updates-sideloading)).

| Widget | Größen | Inhalt |
| --- | --- | --- |
| **Jetzt läuft** | klein, mittel | Titel, Interpret, Album und Cover des systemweit laufenden Players über `GlobalSystemMediaTransportControlsSessionManager` |
| **System** | klein, mittel | CPU-Auslastung, Arbeitsspeicher, Akku, in der mittleren Größe die GPU-Auslastung, jeweils als Tachoring mit der Zahl in der Mitte; Zahnrad im Board und im Desktop-Host öffnet die Einstellungen für die angezeigten Werte (im Desktop-Host auch für das Design) |

Beide Widgets deklarieren ausdrücklich die **kleine** Größe. Damit sind sie für den Sperrbildschirm geeignet, sofern die installierte Windows-11-Version Sperrbildschirm-Widgets anbietet.

Der Desktop-Host ist ein randloses Tool-Fenster ohne Taskleisten- oder Alt-Tab-Eintrag. Er liegt auf der Desktop-Ebene: Bei sichtbarem Desktop ist er eingeblendet; sobald eine normale App den Vordergrund übernimmt, verschwindet er wieder. Es gibt weiterhin kein Live-Wallpaper, keinen Eingriff in die Wallpaper-Einstellungen und kein Reparenting in `Progman`/`WorkerW`.

---

## Voraussetzungen

- **Windows 11 x64**, Build 22621 (22H2) oder neuer.
  ARM64 ist in 1.3.x kein unterstütztes Ziel; die bewusste Entscheidung und die Bedingungen für ein späteres ARM64-Paket stehen in der [Architektur-Entscheidung](store/README.md#architektur-x64-only-in-13x).
  Sperrbildschirm-Widgets sind erst in neueren Windows-11-Builds verfügbar; ob der eigene Build sie anbietet, zeigt `Einstellungen → Personalisierung → Sperrbildschirm`.
- **Developer Mode** aktiviert:
  `Einstellungen → System → Für Entwickler → Entwicklermodus`.
  Er wird für die lokale MSIX-Installation und COM-Aktivierung benötigt.
- **Sideloading** erlaubt. Bei Windows 11 ist das standardmäßig der Fall.
- **.NET 10 SDK** (getestet mit 10.0.404) für den CLI-Build.
- **Visual Studio 2026** (oder neuer) mit Workload **„.NET-Desktopentwicklung“** – optional für Debugging und Deployment aus der IDE. Ältere Visual-Studio-Versionen können das .NET-10-Projekt nicht öffnen. Der Build über die mitgelieferten Skripte funktioniert auch ohne Visual Studio.
- **Windows App SDK 2.6.4** wird über NuGet eingebunden. Die App ist **self-contained** (inklusive .NET-Laufzeit, Windows-Desktop-Runtime für WPF und Windows-App-SDK-Runtime), daher ist keine separate Runtime-Installation nötig.
- **Windows SDK / MSIX Packaging Tools** sind für den Skript-Build nicht erforderlich: `makeappx.exe` und `signtool.exe` kommen aus dem NuGet-Paket `Microsoft.Windows.SDK.BuildTools`.
- Internetzugang beim ersten Build für die NuGet-Wiederherstellung.

> Die App wird in 1.3.x bewusst nur für **x64** gebaut. Microsoft empfiehlt für Widget-Provider explizite Architekturen statt AnyCPU; 1.3.x nutzt x64, ARM64 ist nicht zugesagt. Details: [Architektur-Entscheidung](store/README.md#architektur-x64-only-in-13x).

---

## Projektstruktur

```text
CustomWidgets.sln
src/WidgetProvider/
  WidgetProvider.csproj        .NET-10-WPF-Projekt, self-contained, WinExe
  Package.appxmanifest         MSIX-Manifest: COM-Server, Widgets, StartupTask, Capabilities
  Program.cs                   Desktop-Host (ohne Argumente) oder COM-Server
  WidgetProvider.cs            IWidgetProvider-Implementierung und Widget-Lebenszyklus
  Cards.cs                     Adaptive-Card-JSON für beide Widgets und Größen
  SystemMetricLabels.cs        Gemeinsame Beschriftungen für Karte und Desktop-Host
  SystemMetricsLayout.cs       Schwellen, Ringhöhe und Schriftgröße der System-Karte
  Log.cs                       Dateilogger unter %LOCALAPPDATA%\CustomWidgets\logs
  WidgetIds.cs                 Widget-IDs für Manifest und Code
  Com/WidgetProviderFactory.cs COM-Klassenfabrik
  Desktop/
    DesktopHost.cs             STA-Thread und Single-Instance-Mutex
    DesktopHostWindow.xaml     Zwei Karten, Update-Banner, Einstellungen, Transparenz
    DesktopHostWindow.xaml.cs  Medien-/Systemdaten, Einstellungen, Sichtbarkeit, Ziehen, Befehle
    DesktopHostWindow.Updates.cs  Tägliche/manuelle Update-Prüfung, Angebot, Installation
    DesktopHostSettings.cs     Fensterposition, Design und sichtbare Systemwerte (JSON)
    MetricGauge.cs             WPF-Tachoring mit der Zahl in der Mitte für die Systemwerte
    GaugeRing.cs               Gemeinsame Ringgeometrie für Desktop und Board
    WidgetTheme.cs             Sechs Designs mit ihren Paletten
    ThemePalette.cs            Setzt die Farbressourcen des Fensters zur Laufzeit
    BoardThemePublisher.cs     Erzeugt Hintergrund-PNG und board-theme.json samt Ringfarben
    DesktopLayer.cs            Tool-Fenster, Position und Z-Order
    DesktopSurface.cs          Fensterklassen des Desktops (Progman, WorkerW)
    VolumeController.cs        Master-Lautstärke über Core Audio (WASAPI)
  Services/BoardTheme.cs       optionale Board-/Sperrbildschirm-Palette, Ringfarben und Card-Postprocessing
  Services/GaugePalette.cs     Akzent und Track der Board-Ringe (Design oder Windows-Akzent)
  Services/SystemGaugeImages.cs  Rendert die Board-Ringe als transparente PNG-Daten-URIs
  Services/MediaAppLauncher.cs Öffnet die App der aktuellen Wiedergabe
  Services/MediaWatcher.cs     GSMTC-Ereignisse, Wiedergabebefehle, Cover
  Services/SystemMetricsService.cs  CPU/RAM/GPU/Akku auf Anforderung
  Services/GpuUsageSampler.cs      GPU-Auslastung und Grafikspeicher über Leistungsindikatoren
  Services/PdhQuery.cs             PDH-Abfrage für die GPU-Auslastung
  Services/SystemWidgetPreferences.cs  Wertauswahl der Board-System-Karte (JSON)
  Services/UpdateService.cs    GitHub-Release-Prüfung, Download, MSIX-Prüfung, Installer
  Services/UpdateScheduleStore.cs  Zeitpunkt der letzten Update-Prüfung (JSON)
  Assets/                      Logos, Widget-Icons, helle/dunkle Picker-Screenshots
scripts/
  GenerateAssets.ps1           erzeugt alle PNG-Assets neu (Palette aus der Fenster-XAML)
  Build.ps1                    publish + MSIX packen + signieren (-Store: unsigniertes Store-Paket)
  Install.ps1                  Dev-Zertifikat vertrauen + MSIX sideloaden
  Verify-Msix.ps1              prüft das signierte Sideloading-MSIX
  New-SigningCertificate.ps1   erzeugt den Release-Signaturschlüssel
  Bump-Version.ps1             setzt Version in Package.appxmanifest, app.manifest und READMEs (-Check prüft alle Quellen)
  Check-ReleaseNotes.ps1       prüft den Release-Notes-Abschnitt
  New-StoreWindowXaml.ps1      erzeugt das Store-XAML ohne Update-Banner
  Verify-Appx.ps1              prüft das unsignierte Store-Paket
  CheckStoreScreenshots.ps1    prüft Motive und Maße der Screenshots
  Get-StoreVersion.ps1         liest die Store-Version zur Store-ID
artifacts/                     Build-Ausgabe (nicht versioniert)
```

---

## Bauen

Im Projektordner:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Build.ps1
```

Das Skript führt aus:

1. `dotnet publish` für `win-x64`, `--self-contained true`, `WindowsAppSDKSelfContained=true`
2. Kopieren des Publish-Ergebnisses in ein MSIX-Layout und Umbenennen von `Package.appxmanifest` nach `AppxManifest.xml`
3. `makeappx.exe pack`
4. Signieren mit einem selbstsignierten Entwicklungszertifikat (`CN=CustomWidgets Development`)

Ergebnis:

```text
artifacts/CustomWidgets.msix      signiertes Paket (ca. 115 MB, inkl. WPF-Desktop-Host)
artifacts/dev-cert.cer            öffentliches Dev-Zertifikat für die Installation
artifacts/layout/                 entpacktes MSIX-Layout
```

Nur kompilieren, ohne Paket:

```powershell
dotnet build src\WidgetProvider\WidgetProvider.csproj -c Release
```

Tests (Desktop-Sichtbarkeit und Systemwerte-Layout):

```powershell
dotnet test tests\WidgetProvider.Tests\WidgetProvider.Tests.csproj
```

Optionen des Build-Skripts:

```powershell
# ohne Signieren (nur zum Prüfen des Pakets)
.\scripts\Build.ps1 -SkipSign

# Debug-Build
.\scripts\Build.ps1 -Configuration Debug
```

Ohne `-CertificatePath` signiert das Skript mit dem lokalen Entwicklungszertifikat (`CN=CustomWidgets Development`, drei Jahre gültig). Für ein Release-Paket mit dem hinterlegten Schlüssel:

```powershell
$env:CUSTOMWIDGETS_CERTIFICATE_PASSWORD = '…'
.\scripts\Build.ps1 -CertificatePath .\artifacts\sideload-signing.pfx
```

Das Kennwort lässt sich auch mit `-CertificatePassword` übergeben; die Umgebungsvariable hält es aus der Kommandozeile und dem Build-Log heraus.

Nach Änderungen am Manifest oder an Assets immer neu bauen und **neu installieren** – Windows cached Paketmetadaten.

### Assets neu erzeugen

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\GenerateAssets.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\GenerateAssets.ps1 -Check
```

Erzeugt Icons in 44/50/64/150 px sowie 300 × 304 px große Picker-Screenshots für helle und dunkle Darstellung. Die Screenshots entsprechen den Vorgaben des Widget-Pickers. Die Farben der Oberfläche liest das Skript aus `src\WidgetProvider\Desktop\DesktopHostWindow.xaml` (dort steht die Standardpalette Graphit); nur der helle Picker-Screenshot bringt eigene Neutraltöne mit, weil er die helle Picker-Darstellung zeigt und kein Host-Design abbildet. Die fünf weiteren Designs ändern die Picker-Bilder nicht. `-PalettePath` zeigt auf eine andere XAML, `-OutputRoot` in ein anderes Zielverzeichnis. `-Check` rendert die Bilder in ein temporäres Verzeichnis und vergleicht sie mit den vorhandenen PNGs, ohne sie zu überschreiben; bei einer Abweichung endet das Skript mit Exit 1. Damit fällt auf, wenn die Palette geändert wurde und die Picker-Bilder noch alt sind. Der Vergleich ist byte-genau und für denselben Windows- und Font-Stand gedacht, auf dem die Bilder erzeugt wurden.

---

## Sideloading-Installation

### Empfohlen: Skript

PowerShell **als Administrator** öffnen:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Install.ps1
```

Das Skript:

1. importiert `artifacts/dev-cert.cer` nach `Cert:\LocalMachine\TrustedPeople`,
2. prüft den Entwicklermodus und warnt gegebenenfalls,
3. installiert `artifacts/CustomWidgets.msix` mit `Add-AppxPackage`.

### Manuell

1. Zertifikat als Administrator vertrauen:

   ```powershell
   Import-Certificate -FilePath .\artifacts\dev-cert.cer `
       -CertStoreLocation Cert:\LocalMachine\TrustedPeople
   ```

2. Paket installieren:

   ```powershell
   Add-AppxPackage -Path .\artifacts\CustomWidgets.msix
   ```

   Alternativ nach dem Zertifikatsimport die `.msix`-Datei doppelklicken und **Installieren** wählen.

3. Installation prüfen:

   ```powershell
   Get-AppxPackage -Name CustomWidgets.WidgetProvider
   ```

> Das Entwicklungszertifikat ist nur für diesen Rechner gedacht. Für eine Weitergabe müsste ein eigenes Zertifikat verwendet und der `Publisher` im Manifest entsprechend angepasst werden. Store-Pakete werden nicht lokal signiert: Der Store signiert sie selbst (siehe [Microsoft Store](#microsoft-store)).

---

## Updates (Sideloading)

Die Fassung außerhalb des Microsoft Store aktualisiert sich selbst; die Store-Fassung nicht, dort übernimmt der Store die Updates.

- **Quelle:** das neueste veröffentlichte Release von [NHoart/WinWidget](https://github.com/NHoart/WinWidget/releases) über die GitHub-API (`releases/latest`). Das Release muss ein `.msix`-Asset enthalten, und sein Tag muss die Paketversion sein (`v<Version>` oder `<Version>`, keine Vorabversionen). Erzeugt wird es vom Workflow [`.github/workflows/windows-release.yml`](.github/workflows/windows-release.yml).
- **Zeitplan:** Der Desktop-Host prüft beim Start und danach einmal alle 24 Stunden. Der Zeitpunkt steht in `%LOCALAPPDATA%\CustomWidgets\update-state.json`, damit ein Neustart keine zusätzliche Prüfung auslöst. Nach einem Fehler (etwa offline) folgt ein neuer Versuch nach vier Stunden; ein 404 gilt als „kein Release veröffentlicht“ und wird erst am nächsten Tag erneut geprüft.
- **Manuell:** **Einstellungen → Nach Updates suchen** prüft sofort, ohne den Tagesrhythmus abzuwarten. Der Abschnitt **UPDATES** nennt die installierte Version und meldet „Sie verwenden die neueste Version.“, „Kein Release veröffentlicht.“ oder eine Fehlermeldung, deren Details der Tooltip nennt. Die vollständige Meldung steht im Protokoll. Die Prüfung gilt als letzte Prüfung: Nach einer erfolgreichen Prüfung folgt der nächste automatische Lauf 24 Stunden später, nach einem Fehler wie bisher nach vier Stunden.
- **Angebot:** Ist eine höhere Version verfügbar, erscheint über den beiden Karten ein Banner mit Version, **Installieren** und **Später**. „Später“ blendet es bis zur nächsten täglichen Prüfung aus. Solange die Einstellungen offen sind, bleibt das Banner aus und die Schaltfläche im Abschnitt UPDATES heißt **Installieren**; nach **Fertig** erscheint das Banner. Ohne laufenden Desktop-Host (Autostart deaktiviert, App geschlossen) findet keine Prüfung statt.
- **Installation:** **Installieren** lädt das MSIX nach `%LOCALAPPDATA%\CustomWidgets\updates`, prüft Paketname, Publisher und Version gegen die installierte App (die Signatur prüft Windows beim Installieren), beendet den Host und installiert mit `Add-AppxPackage -ForceUpdateFromAnyVersion`. Danach startet der Host neu. Voraussetzungen sind dieselben wie bei der ersten Installation: vertrautes Entwicklungszertifikat und Sideloading/Entwicklermodus.
- **Store-Fassung:** `Package.SignatureKind` erkennt eine Store-Installation; dort ist der Updater vollständig abgeschaltet. Store-Pakete aktualisiert weiterhin der Store.
- **Daten:** Die Prüfung ist ein HTTPS-Aufruf an die GitHub-API mit eigenem User-Agent; GitHub sieht dabei die IP-Adresse. Medien-, System- oder Nutzungsdaten werden nicht übertragen, und die App speichert IP-Adresse und User-Agent nicht. Abgesehen davon bleibt die App ohne Netzwerkzugriff.
- **Protokoll:** `%LOCALAPPDATA%\CustomWidgets\logs\provider.log` (Prüfung, Download) und `%LOCALAPPDATA%\CustomWidgets\updates\install.log` (Installation). Bei paketierter Ausführung kann Windows den Log-Pfad in den Paket-LocalCache umleiten.

### Ein Release veröffentlichen

Der Sideloading-Release läuft automatisch in [`.github/workflows/windows-release.yml`](.github/workflows/windows-release.yml): Ein Tag `v<Version>` baut das signierte MSIX, prüft es und hängt es an das GitHub-Release. Der Updater liest `releases/latest`; ein Paket von Hand hochladen muss man nicht mehr.

**Vor dem ersten Release (einmalig)** den Signaturschlüssel hinterlegen; ohne ihn bricht der Workflow mit einem Hinweis ab:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\New-SigningCertificate.ps1
```

Das Skript erzeugt ein Zertifikat mit dem `Publisher` aus dem Manifest und schreibt `artifacts\sideload-signing.pfx`, `artifacts\sideload-signing.cer` und `artifacts\sideload-signing.pfx.base64.txt`. Außerdem legt es den Vertrauensanker `.github\sideload-signing.cer` ab; diese öffentliche Datei wird committet **und muss im gebauten Commit liegen** – bei einem echten Lauf ist das der Tag, beim Trockenlauf der Commit, von dem aus er gestartet wurde. Unter **Settings → Secrets and variables → Actions** zwei Repository-Secrets anlegen:

- `SIDELOAD_SIGNING_PFX`: Inhalt von `sideload-signing.pfx.base64.txt`
- `SIDELOAD_SIGNING_PFX_PASSWORD`: das gewählte Kennwort

Mit `-Thumbprint <Thumbprint>` exportiert das Skript stattdessen das vorhandene Entwicklungszertifikat aus `Cert:\CurrentUser\My`. Das ist der bequemere Weg, wenn installierte Kopien diesem Zertifikat schon vertrauen: Sie installieren das Update ohne neuen Zertifikatsimport.

Wichtig: Alle Releases müssen mit demselben Schlüssel signiert sein. Der Workflow prüft jedes Paket gegen den committeten Anker und bricht ab, wenn der Schlüssel aus den Secrets nicht dazu passt – ein versehentlich gewechselter Schlüssel kann so keinen Release veröffentlichen, den installierte Kopien nicht annehmen. Nach einem beabsichtigten Schlüsselwechsel muss auf jedem Gerät `CustomWidgets.cer` aus dem Release einmal als Administrator nach `Cert:\LocalMachine\TrustedPeople` importiert werden, sonst lehnt Windows das Update ab. `.pfx` und Base64-Datei gehören nie ins Repository.

Danach für jedes Release:

1. Version anheben und Release Notes ergänzen:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\Bump-Version.ps1 <Version>
   powershell -ExecutionPolicy Bypass -File .\scripts\Check-ReleaseNotes.ps1
   ```

   `Bump-Version.ps1` ändert `Package.appxmanifest`, `app.manifest`, `README.md` und `store/README.md`. Die Versionsangaben in `store/listing.md`, `store/screenshots/README.md`, der Ersteinreichungs-Zeile und den Zertifizierungsnotizen ziehst du von Hand nach; `-Check` vergleicht sie mit dem Manifest und bricht bei einer Abweichung oder einer doppelt genannten Version ab. Vor `Check-ReleaseNotes.ps1` den Abschnitt `### Neu in <Version>` mit mindestens einem Punkt in `.github\windows-release-notes.md` anlegen; sonst bricht die Prüfung ab.

2. Committen und `main` pushen (noch ohne Tag):

   ```powershell
   git add -A
   git commit -m "Release <Version>"
   git push origin main
   ```

3. Den Ablauf trocken testen (empfohlen, besonders vor dem ersten Release): **Actions → Windows sideload release → Run workflow**, `main` wählen, den Tag eintragen und **Build and verify only** aktivieren. Gebaut wird der Commit, von dem aus der Lauf gestartet wird; Version und Release Notes müssen zum angegebenen Tag passen. Bauen und Prüfen laufen vollständig, das Release bleibt unverändert; Anker und Secrets müssen dafür schon stehen.

4. Tag setzen und pushen:

   ```powershell
   git tag v<Version>
   git push origin v<Version>
   ```

5. Der Workflow prüft Version, Tag und Release Notes, signiert mit dem Release-Schlüssel aus den Repository-Secrets und prüft das Paket mit `scripts\Verify-Msix.ps1`: Manifest, Identität, Version, Signatur gegen den Vertrauensanker und Updater-Endpunkt. Danach legt er das Release an beziehungsweise aktualisiert es und hängt `CustomWidgets.msix`, `CustomWidgets.cer` und `SHA256SUMS.txt` an; den Text liefert `### Neu in <Version>` beim Anlegen (ein vorhandenes Release behält seinen Text). Ein vorhandener Draft oder Pre-Release wird veröffentlicht, ein bereits veröffentlichtes Release bekommt die Dateien ersetzt.

   Das Release muss genau ein `.msix`-Asset enthalten; hängt schon ein anderes MSIX daran, bricht der Workflow ab. Ein erneuter Lauf ist gefahrlos, weil die Dateien ersetzt werden. Fehler und Logs stehen unter **Actions → Windows sideload release**. Das Store-Paket (`.appx`) gehört nicht an dieses Release.

Ohne GitHub Actions geht derselbe Ablauf lokal: `Build.ps1` (für den Release-Schlüssel mit `-CertificatePath` und dem Kennwort in `CUSTOMWIDGETS_CERTIFICATE_PASSWORD`), danach `Verify-Msix.ps1 -Path .\artifacts\CustomWidgets.msix -Tag v<Version> -CertificatePath .\.github\sideload-signing.cer` (das Zertifikat muss dafür bereits in `Cert:\LocalMachine\TrustedPeople` liegen, siehe `Install.ps1`) und das Paket mit `CustomWidgets.cer` von Hand an ein **veröffentlichtes** Release hängen (`gh release create v<Version> ...`, kein Draft, kein Pre-Release).

---

## Microsoft Store

Die Store-Fassung ist eingereicht und steht in Zertifizierung; eingereichtes Paket, lokaler Build und nächste Schritte stehen im [Paketstand](store/README.md#paketstand). Sie unterscheidet sich in vier Punkten von der Sideloading-Fassung:

- **Identität:** `Name` und `Publisher` kommen aus Partner Center und stehen in [`store/store.config.json`](store/store.config.json); der Store-Build setzt sie beim Packen ein.
- **Signatur:** Store-Pakete werden nicht lokal signiert, der Store signiert sie.
- **Eintrag:** Die App erscheint im Startmenü, weil der Store reine Headless-Apps ohne Sonderfreigabe ablehnt.
- **Updates:** kein Selbstupdater; die Store-Fassung enthält weder Update-Prüfung noch Updates-Banner noch den Update-Abschnitt in den Einstellungen, der Store aktualisiert sie.

Der Store-Build läuft auf GitHub in [`.github/workflows/windows-store.yml`](.github/workflows/windows-store.yml): ein Tag `v<Version>` baut das echte Paket als Artefakt `CustomWidgets-appx`, alle anderen Läufe ein Testpaket `CustomWidgets-appx-test` (30 Tage Aufbewahrung). Enthält `store\store.config.json` keine Partner-Center-Identität, überspringt der Workflow den Store-Build bei einem Tag; ein Sideloading-Release ist davon nicht betroffen. Store-Pakete werden nie an ein GitHub-Release gehängt; das Release enthält nur das signierte Sideloading-MSIX für den Updater.

```powershell
# Konfiguration, Manifest und Identität prüfen (ohne Build)
powershell -ExecutionPolicy Bypass -File .\scripts\Build.ps1 -Store -Check

# Store-Paket bauen: artifacts\store\CustomWidgets-<Version>.appx + SHA256SUMS.txt
powershell -ExecutionPolicy Bypass -File .\scripts\Build.ps1 -Store

# Version anheben und alle Versionsquellen prüfen
powershell -ExecutionPolicy Bypass -File .\scripts\Bump-Version.ps1 <Version>
powershell -ExecutionPolicy Bypass -File .\scripts\Bump-Version.ps1 -Check

# Release Notes (### Neu in <Version>) und Store-Screenshots prüfen
powershell -ExecutionPolicy Bypass -File .\scripts\Check-ReleaseNotes.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\CheckStoreScreenshots.ps1

# Gepacktes Manifest und Signatur des Pakets prüfen
powershell -ExecutionPolicy Bypass -File .\scripts\Verify-Appx.ps1 -Path .\artifacts\store\<Paket>.appx
```

Version, Identität, Listing-Texte, Zertifizierungshinweise, Release Notes und die offenen Punkte stehen in [`store/README.md`](store/README.md); das Paket deklariert nur `de-DE`. Das englische Store-Listing heißt „Custom Widgets“ und ist am 15. Dezember 2026 in Submission 2 zur Zertifizierung übermittelt ([Englischer Store-Name](store/README.md#englischer-store-name-custom-widgets)).

---

## Desktop-Widgets

### Start und Autostart

Das Manifest registriert die StartupTask `CustomWidgetsDesktopHost` (`windows.startupTask`, `Enabled="true"`). Bei der Windows-Anmeldung startet Windows `CustomWidgets.WidgetProvider.exe` ohne Argumente; `Program.Main` startet dann den Desktop-Host. Der Widget-Anbieter wird weiterhin separat per COM aktiviert.

Nach der Installation ist die Task aktiviert (Registry `State=2`). Der Eintrag lässt sich im Task-Manager unter **Autostart** bzw. in den Windows-Einstellungen deaktivieren. Ein manueller Start ist normalerweise nicht nötig. Für Entwicklung und Tests:

```powershell
Start-Process explorer.exe -ArgumentList 'shell:AppsFolder\CustomWidgets.WidgetProvider_h12hzp5wv29n6!WidgetProvider'
```

Die Package Family ID kann je nach Publisher abweichen; `Get-AppxPackage -Name CustomWidgets.WidgetProvider | Select-Object PackageFamilyName` zeigt sie. Die App erscheint im Startmenü; ein Klick startet den Desktop-Host bzw. lässt einen bereits laufenden Host acht Sekunden lang erscheinen. Der AUMID-Start funktioniert weiterhin.

### Darstellung und Sichtbarkeit

- Zwei Karten, 900 × 340 DIP. Standardposition mittig auf der Arbeitsfläche des Hauptbildschirms; die zuletzt gezogene Position wird gespeichert.
- Ziehen an einer freien Kartenfläche (nicht auf den Buttons) verschiebt beide Karten. Der Griff ⠿ oben rechts an jeder Karte markiert die Fläche. Die Position wird in `%LOCALAPPDATA%\CustomWidgets\desktop-host.json` gespeichert und beim Start wiederhergestellt.
- Nahe der horizontalen Bildschirmmitte rastet der Host ein (Toleranz 18 DIP), ähnlich einer PowerPoint-Ausrichtungslinie. Die vertikale Position bleibt frei; der Host lässt sich anschließend entlang der Mittellinie verschieben. Das Einrasten bezieht sich auf die Arbeitsfläche des Hauptbildschirms.
- Randlos, transparent, kein Taskleisten- oder Alt-Tab-Eintrag, `WS_EX_NOACTIVATE`: Klicks steuern die Widgets, ohne den Tastaturfokus zu übernehmen.
- Sichtbar nur, wenn der Desktop den Vordergrund bildet (`Progman` oder `WorkerW`). Die Taskleiste zählt nicht dazu: Beim Wechsel zu einer anderen App über die Taskleiste bleibt der Host verborgen, auch wenn die Taskleiste dabei den Vordergrund hat. Bei jeder normalen App wird das Fenster versteckt und der System-Timer angehalten; die Prüfung läuft alle 250 ms. Eingeblendet wird der Host ohne Aktivierung (`SWP_SHOWWINDOW` mit `SWP_NOACTIVATE`); Windows gibt ihm trotzdem kurze Zeit später den Vordergrund, deshalb überspringt die Regel den eigenen Host und lässt den Zustand unverändert. Ein ausdrücklicher Start über das Startmenü zeigt den Host acht Sekunden lang auch über anderen Apps.
- Bei sichtbarem Desktop liegt das Fenster über der Desktopfläche, aber hinter der Taskleiste und anderen obersten Shell-Flächen; es ist nicht topmost (außer während der acht Sekunden nach einem ausdrücklichen Start). Sobald eine App in den Vordergrund kommt, wird es versteckt – es bleibt also nicht dauerhaft über Anwendungsfenstern.
- Kein `WorkerW`-Kind und kein Wallpaper-Eingriff; die Desktop-Ebene wird über ein eigenes Tool-Fenster und Z-Order hergestellt.
- Der Host kann Desktop-Symbole überdecken. Die Position wird beim Start aus `%LOCALAPPDATA%\CustomWidgets\desktop-host.json` geladen und auf den sichtbaren virtuellen Bildschirm begrenzt. **Format zurücksetzen** in den Einstellungen stellt die Standardgröße (900 × 340 DIP) und die Standardposition mittig auf dem Hauptbildschirm wieder her; die übrigen Einstellungen bleiben erhalten. Alternativ die Datei löschen.
- Größe und Position folgen der aktuellen Windows-Skalierung. Nach einer Remote-Desktop-Sitzung oder einer Änderung der Bildschirmskalierung übernimmt der Host die neue Skalierung auch im ausgeblendeten Zustand und setzt Größe und Position neu, damit die Karten nicht zusammengeschoben werden.

### Bedienung

| Karte | Steuerung |
| --- | --- |
| **Jetzt läuft** | Zurück, Play/Pause, Weiter; Cover, Titel, Interpret, Album, Wiedergabestatus sowie Lautstärkeregler mit Prozentwert, aktivem Ausgabegerät und Stummschalten; ein Klick auf Cover oder Titel holt die abspielende App nach vorn |
| **System** | Zahnrad: Einstellungen öffnen – angezeigte Werte (CPU, Arbeitsspeicher, GPU, Akku) ein- und wieder ausblenden und eines der sechs Designs wählen; Aktualisieren: Systemwerte neu messen; CPU, RAM und GPU, Akku nur bei Geräten mit Akku; aktualisiert beim Einblenden und danach alle 15 s |

Der Lautstärkebalken liest und setzt den echten Windows-Master-Pegel über die Core-Audio-Schnittstelle `IAudioEndpointVolume`; das Lautsprecher-Symbol schaltet stumm. Die Medienbefehle laufen über die GSMTC-Sitzung. Beides funktioniert auch im paketierten Host. Ein Klick auf Cover oder Titel holt die App der aktuellen Wiedergabe nach vorn; im Windows-Board ist dafür die ganze Karte anklickbar. Zum Verschieben an einer freien Kartenfläche ziehen; ein Ziehen am Cover verschiebt ebenfalls, ohne die App zu öffnen. Die Buttons und der Regler bleiben eigene Klickziele.

### Ressourcen

Der Host läuft als eine Instanz pro Sitzung (Mutex `Local\CustomWidgets.DesktopHost`). Medienänderungen sind ereignisgesteuert. Systemwerte werden nur bei sichtbarem Desktop alle 15 s gemessen; der Lautstärkebalken wird bei sichtbarem Desktop einmal pro Sekunde mit dem Core-Audio-Endpunkt abgeglichen. Wechselt das Standard-Ausgabegerät, wird der Endpunkt automatisch neu gebunden. Bei verdecktem Desktop pausieren beide Timer.

---

## Widgets hinzufügen

### Desktop-Widgets-Board

1. **Win + W** drücken (oder auf das Widgets-Symbol in der Taskleiste klicken).
2. Oben im Picker **„Widgets hinzufügen“** bzw. das **+** wählen.
3. Die App **„Eigene Widgets“** und darin **„Jetzt läuft“** oder **„System“** auswählen.
4. Das Widget erscheint auf dem Board. Über das Kontextmenü lässt sich zwischen **klein** und **mittel** wechseln.

Beim ersten Öffnen kann es einige Sekunden dauern, bis Windows den neuen Anbieter enumeriert hat. Widgets-Board schließen und erneut mit **Win + W** öffnen hilft.

### Sperrbildschirm

1. **Einstellungen → Personalisierung → Sperrbildschirm** öffnen.
2. Im Abschnitt **„Widgets“** (bzw. „Sperrbildschirm-Widgets“) **Widget hinzufügen** wählen.
3. **„Jetzt läuft“** oder **„System“** auswählen.

Voraussetzungen dafür:

- Die installierte Windows-11-Version unterstützt Sperrbildschirm-Widgets. Fehlt der Abschnitt in den Einstellungen, bietet der Build diese Funktion nicht an – unabhängig von dieser App.
- Das Widget unterstützt die kleine Größe. Das ist im Manifest für beide Widgets deklariert (`<Size Name="small" />`).
- Sperrbildschirm-Widgets werden nicht auf jedem Gerät/Region angeboten; die Verfügbarkeit steuert Windows.

---

## Verhalten und technische Hinweise

### Zwei Betriebsarten

Die App ist eine **MSIX-paketierte Win32-App** (`Windows.FullTrustApplication`) mit `OutputType=WinExe`. Das Manifest registriert:

- einen Out-of-Process-COM-Server (`com:ExeServer`, Argument `-RegisterProcessAsComServer`) mit CLSID `59D3A472-B0E7-45FC-865B-68863B7D3DC3`,
- die Widget-Erweiterung `uap3:AppExtension Name="com.microsoft.windows.widgets"` mit `CreateInstance` auf dieselbe CLSID,
- zwei `Definition`-Einträge mit den IDs `NowPlayingWidget` und `SystemWidget`,
- die StartupTask `CustomWidgetsDesktopHost`, die dieselbe EXE ohne Argumente startet.

`Program.Main` verzweigt entsprechend:

- **ohne Argumente** (StartupTask, manueller Start) → WPF-Desktop-Host auf einem STA-Thread; eine Instanz pro Sitzung.
- **`-RegisterProcessAsComServer`** bzw. **`-Embedding`** → COM-Klassenfabrik über `CoRegisterClassObject`; das Widgets-Board ruft danach `IWidgetProvider`-Callbacks auf.

Der COM-Prozess bleibt am Leben, solange Widgets angeheftet sind, und beendet sich, wenn das letzte Widget entfernt wurde (bzw. nach zwei Minuten ohne Widgets). Der Desktop-Host läuft separat und hat ein Tool-Fenster, aber keinen Taskleisten- oder Alt-Tab-Eintrag. Beide Prozesse können gleichzeitig laufen.

### „Jetzt läuft“

- Verwendet `GlobalSystemMediaTransportControlsSessionManager.RequestAsync()` und die aktuelle Sitzung.
- Ein Klick auf Cover oder Titel holt die Quell-App der Sitzung in den Vordergrund. Der Provider liest die AppUserModelId aus der GSMTC-Sitzung, sucht das laufende Fenster über Fenster-AUMID, Prozess-AUMID oder Prozessname und holt es in den Vordergrund. Gelingt das nicht, versucht er `IApplicationActivationManager`; lief gar kein Fenster und scheitert auch die Aktivierung, folgt der Shell-Aufruf. Im Windows-Board trägt die ganze Karte dafür `selectAction` mit dem Verb `openSourceApp`.
- Reagiert auf `CurrentSessionChanged`, `MediaPropertiesChanged` und `PlaybackInfoChanged` – **ereignisgesteuert, kein Sekunden-Polling**.
- Mehrfach ausgelöste Ereignisse beim Titelwechsel werden über eine kurze 250-ms-Entprellung zusammengefasst.
- Das Cover wird auf maximal 144 px skaliert, als PNG kodiert und als Base64-Data-URI in die Adaptive Card eingebettet. Dadurch braucht das Widget keinen Webserver und keine externe Bild-URL.
- Ohne laufende Sitzung erscheint ein sauberer Leerzustand („Keine Wiedergabe“).
- Fehlende Berechtigung (`globalMediaControl` fehlt/entzogen) und Lesefehler werden abgefangen und als eigener Kartenzustand angezeigt.

### „System“

- CPU: `GetSystemTimes` mit zwei Messpunkten im Abstand von 500 ms; die Differenz wird nur dann erhoben, wenn das Widget aktualisiert wird.
- GPU: `GPU Engine(*)\Utilization Percentage` und `GPU Adapter Memory(*)\Dedicated Usage` über PDH (`PdhAddEnglishCounter`), ohne zusätzliche Abhängigkeit. Die Werte werden je Engine über alle Prozesse summiert, daraus die höchste Engine je Adapter und der ausgelastetste Adapter gewählt; die Detailzeile nennt dessen belegten Grafikspeicher. Die GPU-Messung liegt im selben 500-ms-Fenster wie die CPU-Messung. Im Widgets-Board erscheint die GPU-Auslastung nur in der mittleren Größe; die kleine Karte ist auf CPU, RAM und Akku ausgelegt.
- RAM: `GlobalMemoryStatusEx`, Anzeige von belegtem und gesamtem Arbeitsspeicher.
- Akku: `GetSystemPowerStatus` inklusive Ladezustand und Netzbetrieb. Meldet Windows „Kein Akku“ (Desktop ohne Batterie), wird die Akku-Anzeige im Widget und im Desktop-Host vollständig ausgeblendet; CPU und RAM nutzen dann die freie Breite. Bei unbekanntem Akkustatus bleibt die Anzeige mit `–` sichtbar.
- Aktualisierung beim Anheften, beim Öffnen/Aktivieren des Boards und bei einer Größenänderung. **Kein Dauer-Timer und kein Hintergrund-Polling.**
- Die Wertauswahl im Board nutzt für das sofortige Umschalten die zuletzt gemessenen Werte; **Fertig** misst neu.
- Werte werden deutsch formatiert (z. B. `19,5 von 32,0 GB`).

### Einstellungen im Desktop-Host

- Das Zahnrad im Kopf der System-Karte des Desktop-Hosts öffnet die Einstellungen. Sie umfassen die angezeigten Werte, das Design und die Update-Prüfung: CPU, Arbeitsspeicher, GPU-Auslastung und Akkustand lassen sich einzeln aus- und wieder einblenden, und eines der sechs Designs lässt sich direkt wählen. „Fertig“ schließt die Einstellungen, ein Klick auf eine Wertezeile schaltet den zugehörigen Wert ebenfalls um.
- Unter **UPDATES** stehen die installierte Version und **Nach Updates suchen**. Die manuelle Prüfung läuft sofort und meldet ihr Ergebnis an derselben Stelle („Sie verwenden die neueste Version.“, „Kein Release veröffentlicht.“, „Update … verfügbar.“ oder einen Fehler, dessen Details der Tooltip nennt). Ist ein Update verfügbar, wird die Schaltfläche zu **Installieren**; das Banner mit **Später** erscheint erst nach **Fertig**, damit die Panelhöhe unverändert bleibt. Ohne paketierte Installation (etwa beim direkten Start der EXE) ist der Abschnitt deaktiviert.
- Die System-Karte stellt jeden Wert als runden Tachoring dar: Der gefüllte Bogen bezieht sich auf die Skala des jeweiligen Werts (CPU, Arbeitsspeicher, GPU und Akku 0–100 %), läuft ab zwölf Uhr im Uhrzeigersinn und trägt die Zahl in der Mitte. Bei weniger sichtbaren Werten wachsen die Ringe mit der freien Breite.
- Der Schalter **„Auch im Windows-Board“** überträgt das aktuell gewählte Design zusätzlich auf die Karten im Windows-Board und auf dem Sperrbildschirm. Er ist standardmäßig **aus**; ohne ihn bleibt dort das bisherige Systemdesign unverändert. Der Schalter speichert seinen Zustand und wirkt sofort auf bereits angeheftete Karten.
- Die Auswahl wirkt sofort: Ausgeblendete Werte geben ihre Breite an die verbleibenden ab. Sind alle Werte ausgeblendet, zeigt die Karte einen Hinweis mit „Alle wieder einblenden“.
- Die Auswahl wird zusammen mit der Fensterposition und dem gewählten Design in `%LOCALAPPDATA%\CustomWidgets\desktop-host.json` gespeichert und beim Start wiederhergestellt. Ältere Einstellungsdateien ohne diese Angaben zeigen weiterhin alle Werte und verwenden Graphit.
- **Format zurücksetzen** (neben **Alle wieder einblenden**) setzt die Widgets auf die Standardgröße und die Standardposition mittig auf dem Hauptbildschirm zurück. Die übrigen Einstellungen (angezeigte Werte, Design, Board-Schalter) bleiben erhalten.
- Ohne Akku ist der zugehörige Schalter deaktiviert; die gespeicherte Auswahl bleibt erhalten, falls später wieder ein Akku gemeldet wird. Ohne GPU oder ohne lesbare GPU-Leistungsindikatoren ist der GPU-Schalter deaktiviert und der GPU-Ring verschwindet; liefern die Indikatoren vorübergehend keine Werte, zeigt der Ring `–`.
- Sind vier Werte sichtbar, rücken die Ringe enger zusammen: Sie werden kleiner, und die Arbeitsspeicher-Detailzeile wechselt auf die kurze Form `10,0 / 16,0 GB`, damit die Werte in die schmalen Spalten passen.

### Einstellungen im Windows-Widgets-Board

- Das Zahnrad (in der mittleren Größe **„⚙ Einstellungen“** oben rechts, in der kleinen Größe **⚙** rechts neben den Werten) öffnet die Einstellungen direkt im Widget. **✓** vor CPU, RAM, GPU und Akku kennzeichnet sichtbare Werte; ein **+** davor bedeutet, dass der Wert ausgeblendet ist. Ein Klick auf die Schaltfläche schaltet ihn um, **Fertig** schließt die Einstellungen. Die GPU-Auslastung und ihre Schaltfläche erscheinen nur in der mittleren Größe. Neben den drei Werten der kleinen Karte ist kein Platz für eine Beschriftung der Schaltfläche; dort trägt sie deshalb nur das Zahnrad, während die mittlere Größe sie **„⚙ Einstellungen“** nennt. In der kleinen Größe lautet der zugängliche Name der Schaltfläche damit nur „⚙“.
- Die Ringe sind dieselben wie im Desktop-Host: Der Bogen bezieht sich auf 0–100 %, läuft ab zwölf Uhr im Uhrzeigersinn und trägt die Zahl in der Mitte. Die Einheit steht in der Beschriftung (`CPU %`, `RAM %`, `Akku %`); die Zahl bleibt ein Text-Element des Hosts und folgt dessen hellem oder dunklem Design. Die Ringe sind transparente PNGs im Kartenhintergrund; in der kleinen Karte sind sie kompakt, in der mittleren wachsen sie mit der Spaltenbreite. Scheitert das Rendern der Ringe, zeigt die Karte die Werte wie bisher als Text.
- Ab drei sichtbaren Werten bleiben die Detailzeilen von CPU und Arbeitsspeicher einzeilig: die CPU nennt nur die Kernzahl (`12 Kerne`), der Arbeitsspeicher zeigt `15,4/16 GB` mit auf ganze GB gerundetem Gesamtwert. Bei vier Werten kürzen zusätzlich die Beschriftungen: `Arbeitsspeicher` wird zu `RAM`. Die GPU-Detailzeile lässt `VRAM` weg (`1,2 GB`).
- Die Auswahl wirkt sofort auf alle System-Karten im Board. Ausgeblendete Werte geben ihre Breite an die verbleibenden ab; sind alle Werte ausgeblendet, zeigt die Karte „Keine Werte sichtbar“, und das Zahnrad bleibt erreichbar.
- Ohne Akku fehlt die Akku-Schaltfläche; die gespeicherte Auswahl bleibt erhalten, falls später wieder ein Akku gemeldet wird.
- Die Board-Auswahl wird getrennt von der Desktop-Host-Auswahl in `%LOCALAPPDATA%\CustomWidgets\system-widget.json` gespeichert. Beide Oberflächen lassen sich dadurch unabhängig einstellen. Ältere Dateien ohne Angaben zeigen weiterhin alle Werte.

### Lautstärke

- Der Balken liest und setzt den Windows-Master-Pegel über `IAudioEndpointVolume` (Core Audio/WASAPI), nicht über emulierte Lautstärketasten.
- Der Regler reicht von 0 bis 100 %; der aktuelle Prozentwert steht direkt neben dem Balken. Darunter steht der Anzeigename des aktiven Standard-Ausgabegeräts; er wird bei einem Gerätewechsel automatisch aktualisiert. Das Lautsprecher-Symbol schaltet stumm; Pegel und Mute-Zustand kommen direkt vom Audio-Endpunkt.
- Der Anzeigename stammt aus `PKEY_Device_FriendlyName` des aktiven Endpunkts. Fehlt er, zeigt der Host `Ausgabe: unbekannt`; bei fehlender Audioausgabe steht dort `Ausgabe: nicht verfügbar`.
- Bei aktiver Stummschaltung erscheint direkt neben dem Prozentwert zusätzlich `Stumm`; beim Aufheben verschwindet das Label wieder.
- Bei sichtbarem Desktop wird der Pegel einmal pro Sekunde abgeglichen, damit auch Änderungen über Tastatur oder Systemmischer im Balken ankommen. Dabei wird auch das aktuelle Standard-Ausgabegerät geprüft; wechselt es, wird der Endpunkt neu gebunden und der Balken zeigt den Pegel des neuen Geräts. Bei verdecktem Desktop pausiert der Timer.
- Ist kein Audio-Endpunkt verfügbar, werden Regler und Stummschaltung deaktiviert und der Fehler protokolliert.

### Darstellung und Designs

Die Adaptive Cards verwenden im Standardfall vom Host eingefärbte Standardtexte, `isSubtle` und für den „Fertig“-Link die Akzentfarbe; die System-Ringe tragen nur Akzent und Track als transparentes Bild bei. Dadurch passen sich beide dem hellen bzw. dunklen Systemdesign an. Für den Widget-Picker liefert das Manifest getrennte Screenshots für `DarkMode` und `LightMode`. Der Desktop-Host bringt sechs eigene Designs mit, unabhängig vom Systemdesign; über den optionalen Schalter „Auch im Windows-Board“ lassen sie sich auch auf Board- und Sperrbildschirm-Karten übertragen.

Die Design-Auswahl liegt in den Einstellungen, die das Zahnrad im Kopf der System-Karte öffnet. Sie zeigt sechs Vorschaukacheln, die Fläche, Schriftstufen und Akzent des jeweiligen Designs abbilden; ein Klick wendet das Design sofort auf beide Karten an. Die Auswahl steht im Feld `Theme` in `%LOCALAPPDATA%\CustomWidgets\desktop-host.json` und wird beim Start wiederhergestellt; ein unbekannter oder fehlender Wert ergibt Graphit. Der optionale Board-Schalter steht dort im Feld `BoardTheme`.

| Design | Fläche | Akzent |
| --- | --- | --- |
| **Graphit** (Standard) | dunkles Graphit | Eisblau |
| **Mitternacht** | dunkles Marineblau | Cyan |
| **Lavendel** | dunkles Violett | zartes Lila |
| **Ozean** | dunkles Petrol | Mint |
| **Sand** | warmes Creme (hell) | Terrakotta |
| **Rosé** | zartes Blush (hell) | Beere |

Die Standardpalette (Graphit) steht ausschließlich in `Desktop\DesktopHostWindow.xaml`: `scripts\GenerateAssets.ps1` liest sie für die Picker-Symbole und -Screenshots, und der Host liest sie beim Start als Design Graphit. Die fünf weiteren Paletten stehen in `Desktop\WidgetTheme.cs`. Ändert sich die Standardpalette, meldet `scripts\GenerateAssets.ps1 -Check` veraltete Picker-Bilder. Kräftige Farben tragen weiterhin nur die Inhalte selbst (etwa das Cover); die Picker-Symbole tragen den abgedunkelten Akzentton auf dem Kartenhintergrund.

#### Board und Sperrbildschirm

Die Designs erreichen die Karten im Windows-Board und auf dem Sperrbildschirm optional. Dafür im Desktop-Host unter **Einstellungen** den Schalter **„Auch im Windows-Board“** einschalten. Er ist standardmäßig aus; dann bleibt das bisherige Systemdesign unverändert. Der Widget-Provider liest die aufgelöste Palette aus `%LOCALAPPDATA%\CustomWidgets\board-theme.json` und wendet sie auf beide Karten an. Ein Dateiwatcher aktualisiert bereits angeheftete Karten sofort, wenn das Design oder der Schalter geändert wird. Das gleiche Karten-JSON wird an Board und Sperrbildschirm ausgeliefert.

Technisch setzt der Provider ein Adaptive-Card-`backgroundImage` (PNG-Daten-URI mit Designverlauf und Akzentstreifen) und explizite Hell-/Dunkel-Textfarben. Für die System-Karte kommt pro Wert ein transparenter Ring als `Container.backgroundImage` hinzu (PNG-Daten-URI, `minHeight`, zentriert); die Zahl und die Beschriftungen bleiben TextBlöcke und übernehmen die Hell-/Dunkel-Farbe des Hosts. Akzent und Track der Ringe stehen als `Accent` und `Track` in `board-theme.json`; ohne Board-Design verwendet der Provider den Windows-Akzent. Adaptive Cards erlauben keine freien Hex-Farben für jeden Text und keine Gestaltung der Host-Schaltflächen; Karten-Chrome, Aktionsschaltflächen und der Systemakzent bleiben deshalb hostgesteuert. Die Übertragung ist eine designnahe Annäherung, keine pixelgenaue Kopie des Desktop-Designs.

Eine `board-theme.json` aus einer älteren Fassung enthält `Accent` und `Track` noch nicht. Bis der Desktop-Host sie beim nächsten Start nachschreibt, verwendet der Provider für die Ringe den Windows-Akzent; danach tragen sie die Farben des gewählten Designs. Ohne den Schalter wird das Karten-JSON unverändert an den Host gegeben. Kann der Host die Datei nicht schreiben oder entfernen, bleibt der Schalter auf dem vorherigen Zustand und die Zeile unter dem Schalter meldet den Fehler.

### Fehlerfälle

- **Keine Media-Session:** Leerzustand, keine Exception nach außen.
- **Fehlende Berechtigung:** eigener Kartenzustand mit Hinweis auf die Berechtigung.
- **Update auf ein deaktiviertes/entferntes Widget:** `WidgetManager.UpdateWidget` wird in `try/catch` ausgeführt und der Fehler protokolliert; der Anbieter läuft weiter.
- **COM-/Callback-Fehler:** jeder Callback ist gekapselt; unbehandelte Ausnahmen werden zusätzlich über `AppDomain.UnhandledException` und `TaskScheduler.UnobservedTaskException` protokolliert.

### Capabilities

```xml
<rescap:Capability Name="runFullTrust" />
<uap7:Capability Name="globalMediaControl" />
```

`globalMediaControl` ist eine **allgemeine Capability** und braucht keine Store-Freigabe. `runFullTrust` ist eine **eingeschränkte Capability**; paketierte Win32-Apps brauchen sie, und die Einreichung begründet sie unter „Submission options“ (Texte in [`store/README.md`](store/README.md)). Die App fordert keine Netzwerk-, Kamera- oder Dateisystem-Capabilities an.

---

## Fehlerbehebung

### Widget erscheint nicht im Picker

1. Prüfen, ob das Paket installiert ist:

   ```powershell
   Get-AppxPackage -Name CustomWidgets.WidgetProvider
   ```

2. Entwicklermodus aktiv? (`Einstellungen → System → Für Entwickler`)
3. Nach Manifest-/Asset-Änderungen neu bauen **und neu installieren**:
   ```powershell
   .\scripts\Build.ps1
   .\scripts\Install.ps1   # als Administrator
   ```
4. Alle im Manifest referenzierten Dateien müssen im Paket liegen. Das Build-Skript kopiert `Assets\**\*.png` automatisch. Namen und Pfade in `Package.appxmanifest` prüfen.
5. Widgets-Board schließen und erneut öffnen; notfalls Explorer neu starten.
6. Windows-Ereignisanzeige → `Anwendungs- und Dienstprotokolle → Microsoft → Windows → AppxDeployment-Server` auf Fehler prüfen.
7. Log der App ansehen (siehe unten).

### Desktop-Widgets erscheinen nicht

- Der Host wird nur bei sichtbarem Desktop angezeigt. Mit **Win + D** oder einem Klick auf die Desktopfläche zum Desktop wechseln; bei geöffneten Apps und beim Wechsel über die Taskleiste ist das Ausblenden beabsichtigt.
- Prüfen, ob der Host-Prozess läuft:

  ```powershell
  Get-Process CustomWidgets.WidgetProvider -ErrorAction SilentlyContinue
  ```

- Autostart prüfen: Task-Manager → **Autostart** bzw. Registry `HKCU\Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\SystemAppData\CustomWidgets.WidgetProvider_h12hzp5wv29n6\CustomWidgetsDesktopHost` (Wert `State` sollte `2` sein).
- Manuell starten:

  ```powershell
  Start-Process explorer.exe -ArgumentList 'shell:AppsFolder\CustomWidgets.WidgetProvider_h12hzp5wv29n6!WidgetProvider'
  ```

- Bei anderer Auflösung, Multimonitor oder nach einer Remote-Desktop-Sitzung wird die gespeicherte Position auf den sichtbaren virtuellen Bildschirm begrenzt und die Größe an die aktuelle Windows-Skalierung angepasst. Bleiben die Widgets zusammengeschoben oder falsch platziert, in den Einstellungen **Format zurücksetzen** wählen (oder `%LOCALAPPDATA%\CustomWidgets\desktop-host.json` löschen); die übrigen Einstellungen bleiben dabei erhalten.
- Log unter `%LOCALAPPDATA%\CustomWidgets\logs\provider.log` auf `Desktop host window loaded` und Fehler prüfen.

### Widget bleibt leer oder zeigt keine Werte

- Log unter `%LOCALAPPDATA%\CustomWidgets\logs\provider.log` prüfen. Bei paketierter Ausführung kann Windows den Pfad in den Paket-LocalCache umleiten: `%LOCALAPPDATA%\Packages\CustomWidgets.WidgetProvider_*\LocalCache\Local\CustomWidgets\logs\provider.log`.
- Bei „Jetzt läuft“: einen Player starten, der SystemMediaTransportControls nutzt (z. B. Spotify, Windows Media Player, Edge). Manche Player melden keine Metadaten.
- Bei „System“: Nach dem Öffnen des Boards kurz warten; die CPU-Messung benötigt 500 ms. Fehlt die GPU-Kachel, konnten die Leistungsindikatoren `GPU Engine` nicht geöffnet werden; das Log nennt dann `GPU utilization counter is unavailable`.
- Fehler `0x80070005` im Log deutet auf eine fehlende/entzogene Medienberechtigung hin.

### Kein Zugriff auf die Medienwiedergabe

- Sicherstellen, dass das Paket mit dem aktuellen Manifest installiert wurde (Capability `globalMediaControl`).
- Paket deinstallieren und neu installieren, damit die Capability neu ausgewertet wird.
- Der Player muss eine GSMTC-Sitzung bereitstellen. Reine Browser-Player ohne Media-Session-Unterstützung funktionieren nicht.

### Update wird abgelehnt

Meldungen wie „widget may be disabled“ sind erwartbar, wenn das Widget gerade entfernt oder vom Host deaktiviert wurde. Der Anbieter protokolliert das und bleibt aktiv. Das Widget wird beim nächsten Anheften/Aktivieren erneut aktualisiert.

### Update wird nicht angeboten

- Release veröffentlicht, Tag höher als die installierte Version und **genau ein** `.msix`-Asset vorhanden? Ein Draft oder Pre-Release wird nicht gefunden.
- Ist der Release-Lauf unter **Actions → Windows sideload release** durchgelaufen? Schlägt er fehl, fehlt das `.msix` am Release; ein erneuter Lauf ersetzt die Dateien.
- Bricht der Lauf mit „signed by … instead of the trust anchor“ ab, passt der Schlüssel in `SIDELOAD_SIGNING_PFX` nicht zu `.github\sideload-signing.cer`. Entweder den alten Schlüssel hinterlegen oder den Anker bewusst ersetzen und allen Installationen das neue `CustomWidgets.cer` nennen.
- Ist das Repository öffentlich erreichbar? Ein privates Repository beantwortet die API mit 404; die Prüfung wertet das als „kein Release“.
- Log unter `%LOCALAPPDATA%\CustomWidgets\logs\provider.log` prüfen. `Update checks are disabled` bedeutet: Store-Installation oder keine Paketidentität. Nach einem fehlgeschlagenen Installationsversuch erscheint nach dem Neustart ein Banner mit der Meldung; Details stehen in `%LOCALAPPDATA%\CustomWidgets\updates\install.log`.
- `%LOCALAPPDATA%\CustomWidgets\update-state.json` löschen, dann den Host neu starten; die nächste Prüfung läuft nach zehn Sekunden. Die Details stehen im Abschnitt [Updates (Sideloading)](#updates-sideloading).
- Für lokale Tests lässt sich die Quelle über die Umgebungsvariable `CUSTOMWIDGETS_UPDATE_SOURCE` auf eine HTTPS-Adresse mit derselben JSON-Struktur wie die GitHub-API zeigen; Loopback-HTTP ist dafür ebenfalls erlaubt.

### Zertifikat abgelaufen oder ungültig

- Das Dev-Zertifikat ist drei Jahre gültig. Bei Ablauf: altes Zertifikat mit Betreff `CN=CustomWidgets Development` unter `Cert:\CurrentUser\My` entfernen, `Build.ps1` erneut ausführen und `Install.ps1` als Administrator starten.
- `0x800B0109` bzw. „Zertifikat nicht vertrauenswürdig“ bedeutet, dass `dev-cert.cer` nicht in `LocalMachine\TrustedPeople` liegt.

### Deinstallieren

```powershell
Get-AppxPackage -Name CustomWidgets.WidgetProvider | Remove-AppxPackage
```

Optional das Dev-Zertifikat entfernen:

```powershell
Get-ChildItem Cert:\LocalMachine\TrustedPeople |
    Where-Object { $_.Subject -eq 'CN=CustomWidgets Development' } |
    Remove-Item
```

---

## Grenzen dieses Projekts

- **Store-Fassung 1.3.2.0 in Zertifizierung:** Submission 1 enthält seit dem 6. Dezember 2026 das Store-Paket 1.3.2.0 mit der Sichtbarkeits-Korrektur, die sechs Screenshots und die temperaturfreien Listing-Texte; Status `In certification`. Einzelheiten, Hashes und WACK stehen im [Paketstand](store/README.md#paketstand) und im [Upload-Beleg](store/cleanvm/2026-12-06-1.3.2.0-upload.md). Die Kachel-Vorschau der Listing-Seite wurde nicht visuell geprüft.
- **Updates nur mit Release:** Der Selbstupdater der Sideloading-Fassung braucht ein veröffentlichtes GitHub-Release mit einem `.msix`-Asset und Internet. Ohne beides bleibt die installierte Version bestehen.
- **Sperrbildschirm-Widgets sind OS-abhängig.** Die App liefert die technische Voraussetzung (kleine Größe), aber Windows entscheidet, ob und wo Sperrbildschirm-Widgets angeboten werden.
- **Nur x64 (bewusst).** Für 1.3.x ist ausschließlich x64 gebaut; die Laufzeit von 1.3.1.0 ist am 5. Dezember 2026 in einer frischen Windows Sandbox geprüft (Prozess, Log, gerenderte Karten). Ein ARM64-Paket gibt es nicht. Eine ARM64-Store-Auslieferung ist **nicht zugesagt und nicht verifiziert**; damit wird bewusst in Kauf genommen, dass ARM64-Nutzer die Store-Fassung möglicherweise nicht erhalten. Für eine belastbare Zusage wäre ein ARM64-Paket oder Bundle nötig. Ein x64-Sideload kann auf Windows 11 ARM64 unter Emulation laufen, ist dort aber nicht verifiziert. Entscheidung und späterer ARM64-Pfad: [store/README.md](store/README.md#architektur-x64-only-in-13x).
- **Keine Hintergrundaktualisierung bei geschlossenem Board.** Medienänderungen werden nur verarbeitet, solange der Anbieterprozess aktiv ist; das Board aktiviert ihn bei Bedarf erneut. Das ist bewusst ressourcenschonend. Der Desktop-Host ist davon unabhängig und läuft ab der Anmeldung.
- **Board-Designs sind optional und hostabhängig.** Standardmäßig folgen Board und Sperrbildschirm dem Systemdesign. Der Schalter „Auch im Windows-Board“ überträgt das aktuelle Design als Hintergrundbild und Hell-/Dunkel-Text; Host-Chrome, Aktionsschaltflächen und Systemakzent bleiben hostgesteuert. Ob und wie der Sperrbildschirm die Karten anzeigt, entscheidet Windows.
- **Desktop-Host kann Desktop-Symbole überdecken.** Die Position ist frei wählbar und wird gespeichert; beim Start wird sie auf den sichtbaren Bereich begrenzt.
- **Laufzeit geprüft (Windows 11, Paket 1.3.2.0):** Das frisch aus diesem Quellstand gebaute, signierte MSIX wurde installiert (Status `Ok`, `CustomWidgets.WidgetProvider_1.3.2.0_x64__h12hzp5wv29n6`); der SHA-256 der installierten `CustomWidgets.WidgetProvider.dll` ist `624530F38FA4F7CCB7996076548D1BF810C5EFD15D59BF7E2AE89AD6592FFFC6` und stimmt mit dem Build überein, das MSIX hat SHA-256 `1BE4DB82CA96EF8251CE2AAF2FBE5BEBC0DB4C53E1DC8F45D911A288AA739F67`. Mit einer real spielenden Chrome-Sitzung (AUMID `Chrome`, Titel „CustomWidgets Test Tone“) wurde Chrome vor dem Klick minimiert; ein synthetischer Win32-Mausklick auf Cover/Titel im installierten Desktop-Host holte es in den Vordergrund. `provider.log` enthält wörtlich `2026-12-06 16:26:58.837 +01:00 [INFO] Focused the existing window of media source app 'Chrome'.` Die Gegenprobe blieb getrennt: Ziehen im Cover-/Titelbereich verschob den Host von 510,417 nach 630,417 (`Desktop settings saved: 630, 417; …`) und wechselte den Fokus nicht; Play/Pause schaltete zwischen Pausiert und Wiedergabe (`Desktop play/pause toggled.`), der Lautstärkeregler setzte 50 % und wurde auf den Ausgangswert 4 % zurückgestellt (`Desktop volume set: …`). In keiner dieser Aktionen erschien eine weitere `Focused the existing window…`-Zeile. Danach wurde der echte Board-Pfad geprüft: Die NowPlaying-Karte trägt auf Root-Ebene `selectAction` mit dem Verb `openSourceApp` (`src/WidgetProvider/Cards.cs`). Chrome war minimiert; im Windows-Widgets-Board wurde der Titel der Karte „Jetzt läuft“ bei 600,248 geklickt. Das Board schloss sich, Chrome kam mit PID 1460 und dem Fenster `CustomWidgets Test Tone - Google Chrome` nach vorn; `provider.log` zeigt aus demselben Lauf `2026-12-06 17:15:17.709 +01:00 [INFO] Widget provider initialized.`, `2026-12-06 17:15:17.744 +01:00 [INFO] Recovered 4 pinned widget(s).` und `2026-12-06 17:15:17.877 +01:00 [INFO] Focused the existing window of media source app 'Chrome'.` Die vier angehefteten Kacheln sind zwei Board-Karten („Jetzt läuft“, „System“) und zwei Sperrbildschirm-Kacheln („Jetzt läuft“, „System“); nach der Neuinstallation wurden die Board-Karten erneut angeheftet und die beiden Sperrbildschirm-Einträge entfernt und frisch hinzugefügt, weil sie zwar noch gelistet, aber beim Provider nicht mehr registriert waren.
- **Ältere Laufzeitprüfung (Windows 11, Paket 1.2.7.0, historisch):** Das signierte MSIX wurde aktualisiert (Status `Ok`), die Definitionen für „Jetzt läuft“ und „System“ sind weiterhin im Paket enthalten. Der paketierte Desktop-Host zeigte auf dem Desktop Cover, Titel, Interpret sowie CPU, RAM und Akku. Play/Pause funktioniert. Der Lautstärkebalken las beim Start 50 %, setzte per Klick 78 % und 96 % und per Ziehen schrittweise 98 %; der Prozentwert neben dem Balken wurde bei 12 % und 96 % geprüft. Unter dem Regler stand der Anzeigename des aktiven Ausgabegeräts. Beim Stummschalten erschien neben dem Prozentwert zusätzlich **Stumm**, beim Aufheben verschwand das Label. Beim Wechsel des Standard-Ausgabegeräts band der Host automatisch neu, zeigte 26 % und aktualisierte den angezeigten Namen; nach dem Zurückwechseln stand der Regler wieder auf 12 %. Bei einer in den Vordergrund geholten Anwendung wurde der Host ausgeblendet und beim Zurückkehren auf den Desktop wieder eingeblendet. Beim Ziehen rastete der Host nahe der Mittellinie ein; anschließend ließ er sich vertikal verschieben, ohne die Mittellinie zu verlassen. Die zuletzt gespeicherte Position wurde beim Start wiederhergestellt. Die StartupTask ist im Manifest aktiviert (`Enabled=true`); einen Übersteuerungseintrag in der Registry gibt es nicht. Nicht geprüft: Darstellung auf einem tatsächlich gesperrten Bildschirm, Autostart über einen echten Neustart/Abmelden, andere Auflösungen/Multimonitor, Langzeitverbrauch sowie das erneute Öffnen der Board-/Sperrbildschirm-Auswahl nach dem Update. Am 5. Dezember 2026 wurde die Sichtbarkeitsregel mit dem neu gebauten 1.3.1.0 am laufenden Host live geprüft: Nach Ablauf der Start-Karenz ist der Host bei einer App im Vordergrund ausgeblendet, bei sichtbarem Desktop („Desktop anzeigen“ per Shell-API) eingeblendet und nach dem Zurückwechseln wieder ausgeblendet. Solange der Host selbst den Fokus hat (nach einem Start), bleibt er sichtbar; der verborgene Host liegt nicht mehr topmost, sondern hinter der Taskleiste. Für 1.3.1.0 kam am 5. Dezember 2026 ein Laufzeittest in einer frischen Windows Sandbox hinzu: Der Anbieter startet als eigener Prozess, schreibt `provider.log` und rendert beide Karten; die COM-Aktivierung gelingt. Das Widget-Board selbst fehlt im Sandbox-Image. Belege: [store/README.md](store/README.md#sauberes-gerät-laufzeitnachweis-2026-12-05).
- **Smart App Control blockiert selbstsignierte Sideloads.** Auf sauberen Windows-11-Installationen mit aktivem Smart App Control startet ein mit dem Projektzertifikat signiertes MSIX nicht (`0x800711C7`, „Eine Anwendungssteuerungsrichtlinie hat diese Datei blockiert“); die Store-Fassung ist davon nicht betroffen, weil Microsoft sie signiert. Für Tests den Sideload auf einem Gerät ohne Smart App Control installieren oder die Funktion vorher abschalten.

---

## Technische Versionen

| Komponente | Version |
| --- | --- |
| App-Paket | 1.3.4.0 |
| Ziel-Framework | `net10.0-windows10.0.22621.0` |
| Windows App SDK | 2.6.4 (self-contained) |
| .NET SDK | 10.0.404 |
| MSIX-Buildtools | `Microsoft.Windows.SDK.BuildTools` 10.0.28000.2957 |
| Minimale Windows-Version | 10.0.22621.0 |
| Architektur | x64 (bewusst; kein ARM64-Paket in 1.3.x) |

Die Tabelle folgt dem `Package.appxmanifest`; die [Laufzeitprüfung](#grenzen-dieses-projekts) belegt denselben Stand 1.3.2.0. Zum Aktualisieren des Windows App SDK die `PackageReference` in `WidgetProvider.csproj` anpassen und neu bauen. Die Widget-APIs sind seit 1.6 stabil; das Projekt nutzt die aktuelle 2.x-Linie.

## Lizenz

WinWidget ist **kein Open-Source-Projekt**. Die Nutzungsbedingungen stehen in [LICENSE](LICENSE); Hinweise für Beiträge in [CONTRIBUTING.md](CONTRIBUTING.md).
