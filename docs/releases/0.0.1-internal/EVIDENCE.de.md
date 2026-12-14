# Implementierungsnachweise — 0.0.1-internal

**Sprache:** [English](EVIDENCE.md) | Deutsch

**Nachweisdatum:** 2026-08-20
**Implementierungscommit:** `e45fd20e087c753fef67bb5eb15d4bd6d111c6f9`
**Branch:** `codex/0.0.1-internal`
**Status:** Implementierungsgates bestanden; Maintainer-Abnahme und Meilensteinwechsel stehen aus

## Umgebung

| Element | Nachweis |
| --- | --- |
| Betriebssystem | Windows 11 x64, Build 26200 |
| .NET SDK | 10.0.303 (`global.json`-Baseline 10.0.300, Roll-forward `latestFeature`) |
| Laufzeitziel | .NET 10, WinForms, `win-x64` |
| Datenbank | SQLite über EF Core 10.0.10 |
| Schema | `202608190001_InitialProject` |
| Paketversion | `0.0.1-internal`; Dateiversion `0.0.1.0` |

## Automatisierte Nachweise

Das Release-Skript wurde von Commit `e45fd20` aus ausgeführt und abgeschlossen:

```powershell
dotnet restore Sasd.Pims.slnx
dotnet build Sasd.Pims.slnx -c Release --no-restore
dotnet test Sasd.Pims.slnx -c Release --no-build
dotnet publish src/Sasd.Pims.WinForms/Sasd.Pims.WinForms.csproj -c Release -r win-x64 --self-contained false
dotnet publish src/Sasd.Pims.WinForms/Sasd.Pims.WinForms.csproj -c Release -r win-x64 --self-contained true
```

Ergebnis: Release-Build erfolgreich mit null Warnungen und null Fehlern; 48 Tests bestanden, null fehlgeschlagen,
null übersprungen.

Die Testsuite belegt:

- Validierungs- und Use-Case-Verhalten von Domain und Application;
- Richtung der Architekturabhängigkeiten und Abwesenheit zyklischer Projektreferenzen;
- echte SQLite-Migration, Eindeutigkeit und vollständige Kontextrekonstruktion/Roundtrip;
- Semantik des versionierten JSON-Exports;
- Backup-Manifest, SHA-256 und konsistente, wieder zu öffnende Momentaufnahme;
- gestufte Wiederherstellung, atomare Übernahme, Rollback-Paket und Smoke-Leseprüfung;
- Ablehnung bei abweichender Prüfsumme, fehlender Nutzlast, inkompatiblem Format/Schema und beschädigter SQLite-Datenbank;
- ein injizierter Ersetzungsfehler lässt die bisherige Datenbank lesbar und den Rollback-Nachweis erhalten;
- Tastaturreihenfolge/Mnemonics, barrierefreie Namen, Textvalidierung und vollständig enthaltenes WinForms-Layout bei simulierten Skalierungsfaktoren von 100 %, 125 %, 150 % und 200 %.

## Quality-Gate-Matrix

| Gate | Ergebnis | Nachweis |
| --- | --- | --- |
| QG-P1-01 Build | Bestanden | Release-Build, null Warnungen/Fehler |
| QG-P1-02 Unit | Bestanden | Domain-/Application-Tests in der Suite mit 48 Tests |
| QG-P1-03 Architecture | Bestanden | automatisierte Tests der Projekt-/Paket-/Quellcodeabhängigkeiten |
| QG-P1-04 SQLite | Bestanden | Migration mit echten Dateien, doppelter Schlüssel und Roundtrip |
| QG-P1-05 Recovery | Bestanden | positive Wiederherstellung plus sechs spezifizierte Negativ-/Rollback-Pfade |
| QG-P1-06 UI baseline | Bestanden mit dokumentierter manueller Einschränkung | automatisierte Tastatur-/A11y-/Skalierungstests; Start bei 96 DPI protokolliert |
| QG-P1-07 Package | Bestanden | reproduzierbares Skript, sauberes ZIP und verifiziertes SHA-256 |
| QG-P1-08 Dependency review | Bestanden | [Drittanbieterhinweise](THIRD-PARTY-NOTICES.de.md); Schwachstellenprüfung nach Fixierung der nativen SQLite-Version ohne Befund |
| QG-P1-09 Documentation | Bestanden | Release Notes, Changelog, Baseline-Entscheidung und dieser Nachweis |

## Vergleich der Veröffentlichungsmodelle und Artefakt

| Modell | Dateien | Unkomprimierte Größe | Laufzeitvoraussetzung | Ergebnis |
| --- | ---: | ---: | --- | --- |
| Framework-abhängig | 30 | 8.603.764 Byte (8,21 MiB) | .NET 10 Desktop Runtime x64 | als Evaluierungsergebnis beibehalten |
| Self-contained | 296 | 131.180.173 Byte (125,10 MiB) | keine über unterstütztes Windows 11 x64 hinaus | als Standard für 0.1.0 ausgewählt |

Erzeugtes lokales Artefakt (von Git ignoriert):

- `artifacts/release/0.0.1-internal/SASD-PIMS-0.0.1-internal-win-x64.zip`
- ZIP-Größe: 53.135.139 Byte
- SHA-256: `F178E96FF8ABC61800796FD2F1AD07031E194C69D863255AE6AFA02F1F14DFA1`
- Prüfsumme wurde vom Release-Skript erzeugt und unabhängig erneut eingelesen;
- Paketprüfung fand keine Datenbank, kein Protokoll, kein Backup, keine `.env`-, Token- oder Geheimnisdatei.

## Architektur- und Implementierungserkenntnisse

- Die freigegebene Aufteilung des modularen Monolithen in vier Projekte unterstützt den vollständigen P1-Pfad ohne zusätzliches Produktivprojekt.
- Domain bleibt unabhängig von Persistenz/UI; Application hängt nur von neutralen Verträgen ab.
- EF-Core-Kontexte sind kurzlebig und werden pro Use Case erstellt; WinForms-Formulare enthalten kein SQL und keine konkrete `DbContext`-Nutzung.
- SQLite Online Backup erzeugt die Paketnutzlast. Restore validiert vollständig in einem Staging-Verzeichnis auf demselben Volume, verwendet anschließend atomaren Dateiersatz und bewahrt ein unabhängig überprüfbares Rollback-ZIP auf.
- P1-Projektschlüssel verwenden die in der Baseline dokumentierte geklärte invariante Großbuchstaben-/Bindestrichregel.
- Ein kleiner lokaler `ILoggerProvider` genügte; kein zusätzliches Logging-Framework eingeführt.
- Die Self-contained-Paketentscheidung klärt `OD-P1-003` anhand gemessener Größen-/Laufzeitnachweise.

## Manuelle Beobachtungen und Grenzen

- Die Self-contained-EXE erreichte `ApplicationStarted` und schrieb das erwartete datensparsame Startprotokoll bei System-DPI 96 (100 %). Der werkzeugisolierte Desktop stellte kein erfassbares Fensterhandle bereit; daher wird kein Screenshot- oder Narrator-Nachweis beansprucht.
- Mehrmonitor-/Per-Monitor-Übergänge und eine zweite physische Windows-11-Konfiguration waren nicht verfügbar. Die P1-Layout-Skalierungsfaktoren sind deshalb automatisierte Strukturprüfungen, kein Ersatz für spätere praktische Usability-Qualifizierung.
- CI-Workflow-Syntax und Befehle wurden lokal geprüft, aber der Workflow nicht gepusht; daher existiert entsprechend der No-Push-Anweisung kein von GitHub gehosteter Lauf.
- Das Paket ist unsigniert und wurde nicht auf einem separaten sauberen Rechner getestet. Codesignierung und Installer sind bewusst keine P1-Blocker.

## Technische Schulden für 0.1.0

- praktische Narrator- und monitorübergreifende DPI-Smoke-Nachweise auf repräsentativen Windows-11-Systemen ergänzen;
- Projektbearbeitungs-/Nebenläufigkeits-UX als Teil des freigegebenen 0.1.0-Katalogumfangs entscheiden und implementieren;
- öffentliche Veröffentlichung/Signierung oder Installer nur bei entsprechender späterer Paketierungsentscheidung ergänzen;
- Lockfiles für Abhängigkeiten/SBOM-Erzeugung vor einer unterstützten externen Veröffentlichung evaluieren;
- gelegentlich übermäßige parallele MSBuild-Prozesserzeugung der lokalen Umgebung untersuchen; das Release-Skript begrenzt derzeit Build-/Publish-Knoten und deaktiviert Buildserver.

## Entscheidung vor 0.1.0

Der P1-Code wird beibehalten und inkrementell erweitert statt verworfen: Architektur-, Persistenz-, Export- und Recovery-Annahmen sind durch automatisierte Nachweise abgedeckt. Vor Beginn von `0.1.0` muss der Maintainer diesen Meilenstein ausdrücklich abnehmen und den nächsten Meilenstein gemäß `AGENTS.md` bestätigen. Hier ist keine 0.1.0-Funktion enthalten.
