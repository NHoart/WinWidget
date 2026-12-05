# Belege zum Laufzeitnachweis (2026-12-05)

Kurzer Index: Jede Datei belegt genau eine Aussage des Abschnitts
[„Sauberes Gerät: Laufzeitnachweis“](../README.md#sauberes-gerät-laufzeitnachweis-2026-12-05).
Alle Transkripte stammen aus Windows Sandbox, Build 26100, Benutzer
`WDAGUtilityAccount`; sie enthalten keine persönlichen Daten.

| Datei | Belegt |
| --- | --- |
| `2026-12-05-blocked-run.txt` | Den ersten Startversuch: Die Anwendungssteuerung des frischen Images blockiert das test-signierte Paket – AppModel-Runtime-Ereignis 207 mit `0x800711C7`, TWinUI-Aktivierungsversuch und beim direkten EXE-Start „Eine Anwendungssteuerungsrichtlinie hat diese Datei blockiert“. |
| `2026-12-05-phase-a.txt` | Den Zustand vor dem Abschalten: `VerifiedAndReputablePolicyState : 1`, `SAC_PreviousState : 2`, `SAC_EnforcementReason : 1` – Smart App Control stand im Erzwingungsmodus. |
| `2026-12-05-sac-policy.txt` | Welche Richtlinie blockiert: CodeIntegrity-Ereignis 3118 „Smart App Control Block Deteails“ und 3077 mit Richtlinie `{0283ac0f-fff1-49ae-ada1-8a933130cad6}`, „did not meet the Enterprise signing level requirements“; außerdem `WebExperience: NOT INSTALLED` und `Microsoft.Widgets*: 0` (kein Widget-Board im Image). |
| `2026-12-05-phase-b.txt` | Die Laufzeit nach dem Abschalten: Installation `Status Ok` (erster Versuch `0x800B0109`, Zertifikat danach auch in `Root`), Startmenü-Aktivierung mit Prozess 7228 und Ereignis 201, `provider.log` mit „Desktop host window loaded“ und „Widget provider initialized“, COM-Aktivierung (zweiter Prozess, erwartete `0x80040154` ohne Widget-Board). |
| `2026-12-05-sandbox-desktop.jpg` | Den gerenderten Inhalt: beide Karten im Bildschirmfoto (Jetzt läuft mit Lautstärkeregler und „Ausgabe: Remoteaudio“; System mit CPU 5 %, RAM 46 %, GPU 0 %, „1,8 von 4,0 GB“, „Aktualisiert um 17:05“) und der Hinweis auf den eingerichteten Starttask. |
