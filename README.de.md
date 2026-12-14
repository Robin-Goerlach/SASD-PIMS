# SASD PIMS

**Sprache:** [English](README.md) | Deutsch

> Dokumentationshinweis: Die folgenden Status- und Nutzungsbeschreibungen entsprechen der ursprünglichen Übersicht zu 0.1.0. Spätere Implementierungsnachweise stehen im [Änderungsprotokoll](CHANGELOG.de.md) und in den [Nachweisen zu 0.4.0](docs/releases/0.4.0/EVIDENCE.de.md). Die maßgeblichen Quellen sind im [Dokumentationsverzeichnis](docs/README.de.md) aufgeführt.

> **Status:** Der praktisch nutzbare lokale Projektkatalog `0.1.0` ist implementiert und befindet sich in der Release-Verifikation.
> Er unterstützt Projektstammdaten, Suche, Bearbeitung, reversible Archivierung, SQLite-Persistenz,
> JSON-Export sowie verifiziertes Backup und Wiederherstellung.

**SASD PIMS (Project Information Management System)** ist eine geplante Local-first-Windows-Desktopanwendung zur Pflege der Informationen, die SASD-Softwareprojekte beschreiben und steuern. PIMS ist bewusst keine allgemeine Aufgabenverwaltungsplattform und kein Jira-Ersatz.

## Problem

Projektwissen verteilt sich häufig auf Repositorys, Dokumente, Chats, Notizen, Tabellen und Ad-hoc-Listen. Dadurch wird es schwierig, grundlegende Fragen zuverlässig zu beantworten:

- Welche Projekte und Produkte existieren?
- Welchen aktuellen Status haben sie?
- Welche Anforderungen, Meilensteine, Entscheidungen und Risiken gehören zu ihnen?
- Wo befinden sich die relevanten Repositorys, Dokumente und Diskussionslinks?
- Welche Informationen sind maßgeblich und welche dienen nur als Referenz?

SASD PIMS soll einen lokalen, strukturierten Bezugspunkt für diese Informationen schaffen, ohne einen umfangreichen Serverstack oder einen verpflichtenden Cloud-Dienst einzuführen.

## Beabsichtigter Nutzen

Die Anwendung soll die Zersplitterung von Informationen verringern und gleichzeitig den Betriebsaufwand gering halten. Das Architekturziel ist ein kleiner modularer Monolith, der lokal unter Windows läuft, seine maßgeblichen Daten in SQLite speichert und ohne Netzwerkzugriff nutzbar bleibt.

Erwarteter Nutzen:

- strukturierte Projekt- und Produktinformationen;
- explizite Trennung der Konzepte Projekt, Produkt, Anforderung, Aufgabe, Meilenstein und Release;
- Rückverfolgbarkeit zwischen relevanten Projektinformationen;
- typisierte Referenzen auf Repositorys, Dokumente, Chats und andere externe Ressourcen;
- zuverlässige lokale Persistenz, Backup und Wiederherstellung;
- kontrollierter Import/Export;
- geringer Infrastruktur- und Administrationsaufwand.

## Umfang und geplante Funktionen

Die folgenden Fähigkeiten sind **geplant**, nicht zwangsläufig implementiert.

| Bereich | Geplante Fähigkeit | Früheste Roadmap-Stufe |
| --- | --- | --- |
| Projektkatalog | Projektstammdaten anlegen, anzeigen und pflegen | 0.0.1 / 0.1.0 |
| Projektstatus | Status, Review-Informationen und Blocker | 0.2.0 |
| Anforderungen | Strukturierte Anforderungen und Abnahmeinformationen | 0.3.0 |
| Referenzen | Typisierte Links auf Repositorys, Chats, Dokumente, Dateien und URLs | 0.3.0 |
| Suche und Rückverfolgbarkeit | Lokale begrenzte Suche und Navigation über vorhandene Beziehungen | 0.4.0 |
| Portabler Datenaustausch | Atomarer JSON-Austausch 1.0 und Markdown-Projektsteckbrief | 0.4.0 |
| Suche | Lokale Suche und Filterung über unterstützte Informationen | 0.4.0 |
| Import / Export | Versionierte, validierte Austauschformate | 0.4.0 / 0.5.0 |
| Backup / Wiederherstellung | Verifizierbares lokales Backup und gestufte Wiederherstellung | 0.0.1 PoC, bis zum MVP gehärtet |
| Governance | Meilensteine, Entscheidungen und Risiken | 0.6.0 |
| Produktbeziehung | Minimale Produkt-/Projektbeziehung | 0.7.0 |
| Berichtswesen | Fokussierte Ansichten und exportierbare Informationen, soweit gerechtfertigt | nach MVP |

### Explizite Nichtziele

SASD PIMS soll nicht zu Folgendem werden:

- einem allgemeinen Aufgabenmanager;
- einem Ersatz für Jira, Trello oder vollständige Projektmanagementsysteme;
- einer allgemeinen Notizanwendung;
- dem SASD Prompt Manager;
- einem verpflichtenden Cloud- oder Mehrbenutzerdienst;
- einem generischen Kanban-Framework;
- einer IDE oder einem Dokumentenmanagementsystem.

Diese Grenzen sind bewusst gesetzt und sollten nur durch eine explizite Architektur- oder Umfangsentscheidung geändert werden.

## UI-Konzept und Screenshots

> **Entwurfskonzept – kein Screenshot einer implementierten Anwendung.**  
> Das folgende Bild ist ein generiertes UI-/UX-Konzept, das die vorgesehene Desktop-Erfahrung anschaulich macht. Es zeigt bewusst mehrere Bereiche späterer Roadmap-Stufen und darf daher nicht als Nachweis bereits vorhandener Funktionen verstanden werden.

![SASD PIMS UI-Konzept mit Projektkatalog, Projektdetails, Statusreviews und Fortschrittsübersicht](docs/assets/screenshots/00-ui-concept-project-dashboard.png)

*UI-Konzept für Diskussion und Implementierungsorientierung. Der menübandartige Befehlsbereich dient nur als visuelle Inspiration; er ändert nicht die aktuelle Architekturentscheidung, standardmäßige Windows-Forms-Steuerelemente und wenige Abhängigkeiten zu bevorzugen. Ein echtes Ribbon oder externes UI-Framework würde eine eigene begründete Entscheidung erfordern.*

### Zukünftige verifizierte Screenshots

Die ersten **echten Anwendungsscreenshots** werden das Konzeptbild erst ersetzen oder ergänzen, nachdem die entsprechenden Abläufe implementiert und verifiziert wurden.

> **[SCREENSHOT-PLATZHALTER – Hauptprojektkatalog]**  
> Nach Implementierung und Verifikation der entsprechenden 0.1.0-Funktion ergänzen.

> **[SCREENSHOT-PLATZHALTER – Projekteditor]**  
> Nach Implementierung der Abläufe für Anlegen/Bearbeiten/Wiederöffnen ergänzen.

> **[SCREENSHOT-PLATZHALTER – Anforderungen und externe Referenzen]**  
> Frühestens mit 0.3.0 ergänzen.

Die Screenshot- und Demorichtlinie steht in [`docs/assets/screenshots/README.de.md`](docs/assets/screenshots/README.de.md).

## Technologiebaseline

Die aktuelle Architekturbaseline legt fest:

- **.NET 10**
- **Windows Forms**
- **SQLite**
- **Entity Framework Core**
- kleine Lösungsstruktur als modularer Monolith
- Offline-first-/Local-first-Betrieb

Zusätzliche Bibliotheken für UI, Protokollierung, Validierung, Markdown, Diagramme, Paketierung oder Updates dürfen nicht allein aus Bequemlichkeit hinzugefügt werden. Sie erfordern einen nachgewiesenen Bedarf und eine explizite Abhängigkeitsentscheidung.

## Architekturübersicht

```mermaid
flowchart LR
    UI["SASD.Pims.WinForms<br/>UI + Composition Root"]
    APP["SASD.Pims.Application<br/>Use Cases"]
    DOMAIN["SASD.Pims.Domain<br/>Geschäftsmodell"]
    INFRA["SASD.Pims.Infrastructure<br/>SQLite / EF Core / Adapter"]
    DB[("SQLite")]
    EXT["Externe Ressourcen<br/>Repositorys, Chats, Dokumente, URLs"]

    UI --> APP
    UI --> INFRA
    APP --> DOMAIN
    INFRA --> APP
    INFRA --> DOMAIN
    INFRA --> DB
    UI -. explizites Öffnen/Referenzieren .-> EXT
```

Zentrale Abhängigkeitsregel: Die Domäne darf nicht von Windows Forms, Entity Framework Core, SQLite, Dateisystem-APIs oder externen Anbietern abhängen.

Die freigegebene Architekturbaseline wird unter `docs/architecture/baseline-v1.0/` versioniert. Implementierungsnachweise bleiben von der Architekturabnahme getrennt.

## Dokumentationsbaseline

Das Repository enthält die Implementierungsbaseline, die für den ersten vertikalen Schnitt verwendet wurde:

- [`docs/baseline/BASELINE.md`](docs/baseline/BASELINE.md) – Freigabenachweis, Quellenhierarchie und Abstimmungen;
- [`docs/requirements/lastenheft-v0.1/documents/SASD-PIMS-Lastenheft-v0.1.md`](docs/requirements/lastenheft-v0.1/documents/SASD-PIMS-Lastenheft-v0.1.md) – funktionale Anforderungen;
- [`docs/specification/pflichtenheft-v0.1/documents/SASD-PIMS-Pflichtenheft-v0.1.md`](docs/specification/pflichtenheft-v0.1/documents/SASD-PIMS-Pflichtenheft-v0.1.md) – technische Spezifikation;
- [`docs/architecture/baseline-v1.0/documents/SASD-PIMS-Software-Architecture-Document-v1.0.md`](docs/architecture/baseline-v1.0/documents/SASD-PIMS-Software-Architecture-Document-v1.0.md) – freigegebene Architekturbaseline;
- [`docs/database/SASD-PIMS-Datenbankspezifikation-v0.1.md`](docs/database/SASD-PIMS-Datenbankspezifikation-v0.1.md) – Persistenzentwurf für `0.0.1-internal` und `0.1.0`;
- [`docs/ui/SASD-PIMS-UI-UX-Spezifikation-v0.1.md`](docs/ui/SASD-PIMS-UI-UX-Spezifikation-v0.1.md) – minimales UI-Verhalten für die ersten beiden Stufen;
- [`docs/testing/SASD-PIMS-Test-und-Abnahmespezifikation-v0.1.md`](docs/testing/SASD-PIMS-Test-und-Abnahmespezifikation-v0.1.md) – Verifikationsplan für den vertikalen Schnitt;
- [`docs/implementation/VERTICAL-SLICE-0.0.1.de.md`](docs/implementation/VERTICAL-SLICE-0.0.1.de.md) – umsetzbarer Umfang und Definition of Done.

Die Existenz einer Spezifikation bedeutet nicht, dass die entsprechende Funktion implementiert wurde.

## Repository-Struktur

Die vorgesehene Struktur ist:

```text
SASD-PIMS/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   └── PULL_REQUEST_TEMPLATE.md
├── docs/
│   ├── architecture/
│   ├── assets/screenshots/
│   └── github/
├── src/
│   ├── Sasd.Pims.Domain/
│   ├── Sasd.Pims.Application/
│   ├── Sasd.Pims.Infrastructure/
│   └── Sasd.Pims.WinForms/
├── tests/
│   ├── Sasd.Pims.Domain.Tests/
│   ├── Sasd.Pims.Application.Tests/
│   ├── Sasd.Pims.Infrastructure.Tests/
│   └── Sasd.Pims.Architecture.Tests/
├── scripts/
├── .editorconfig
├── .gitignore
├── CHANGELOG.md
├── CONTRIBUTING.md
├── SECURITY.md
└── README.md
```

Die Projektverzeichnisse sind Platzhalter, bis der vertikale Schnitt aufgebaut wurde. Keine leeren Architekturschichten nur zur Erfüllung dieses Baums anlegen; jedes Projekt muss eine konkrete Verantwortung haben.

## Installation

### Voraussetzungen für Entwickler

Zum Bauen des aktuellen vertikalen Schnitts:

- Windows 11 x64;
- .NET 10 SDK;
- Git;
- IDE/Editor mit C#- und Windows-Forms-Unterstützung.

Build und Tests aus dem Repository-Stammverzeichnis:

```powershell
dotnet restore Sasd.Pims.slnx
dotnet build Sasd.Pims.slnx -c Release
dotnet test Sasd.Pims.slnx -c Release
```

Eigenständiges ZIP für 0.1.0 erstellen (generierte Dateien verbleiben im ignorierten Verzeichnis `artifacts/`):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build-0.1.0.ps1
```

## Nutzung

Version `0.1.0` bietet folgenden lokalen Ablauf:

1. Anwendung starten;
2. Projekte auflisten, suchen und auswählen;
3. Projektstammdaten erstellen und zentral validieren;
4. Projekte anzeigen und bearbeiten und dabei veraltete Revisionen erkennen;
5. Projekte archivieren oder reaktivieren, ohne Daten zu löschen;
6. schließen und mit denselben SQLite-Daten erneut öffnen;
7. vollständiges Projekt als versioniertes JSON exportieren;
8. verifizierte Backups erstellen und wiederherstellen.

Laufzeitdaten werden unter `%LOCALAPPDATA%\SASD\PIMS` gespeichert; vom Benutzer gewählte Exporte und Sicherungen werden am ausgewählten Pfad abgelegt. Einzelheiten zur Bedienung stehen im [Schnellstart 0.1.0](docs/releases/0.1.0/QUICK-START.de.md).

## Datenschutz und Sicherheit

SASD PIMS ist auf lokale Datenhoheit ausgerichtet.

Zu den architektonischen Sicherheitszielen zählen:

- keine verpflichtende Cloud-Verbindung;
- standardmäßig keine Telemetrie;
- Geheimnisse dürfen nicht in Protokolle geschrieben werden;
- importierte Daten und externe Links werden als nicht vertrauenswürdige Eingaben behandelt;
- optionale externe Integrationen müssen hinter Adaptern isoliert sein;
- Sicherungsdateien müssen vor der Wiederherstellung verifizierbar sein;
- eine Wiederherstellung darf die aktuelle Datenbank nicht vor der Validierung zerstören;
- Diagnosepakete müssen vom Benutzer kontrolliert und datensparsam sein;
- Abhängigkeiten und Release-Artefakte müssen rückverfolgbar sein.

Dies sind **Entwurfsanforderungen**. Ihr Implementierungsstatus muss durch Tests nachgewiesen sein, bevor ein Release sie als erfüllte Sicherheitseigenschaften beansprucht.

Sicherheitsprobleme dürfen nicht über einen öffentlichen Issue gemeldet werden, wenn dadurch eine Schwachstelle offengelegt wird. Siehe [`SECURITY.de.md`](SECURITY.de.md).

## Roadmap

| Version | Ziel | Charakter |
| --- | --- | --- |
| `0.0.1-internal` | Vertikalen Architekturschnitt validieren | Interner PoC |
| `0.1.0` | Nutzbarer lokaler Projektkatalog | Erste praktische Version |
| `0.2.0` | Status, Reviews und Blocker | Projektsteuerung |
| `0.3.0` | Anforderungen und typisierte Referenzen | Grundlage der Rückverfolgbarkeit |
| `0.4.0` | Suche, Rückverfolgbarkeit und portabler Austausch | Informationsabruf und reiner Export |
| `0.4.0` | Suche, Rückverfolgbarkeit und portabler Export | Informationsabruf |
| `0.5.0` | Verbindlichen MVP-Umfang vervollständigen | MVP |
| `0.6.0` | Meilensteine, Entscheidungen und Risiken | Governance |
| `0.7.0` | Minimale Produktbeziehung | Integrierte Nutzung vor 1.0 |
| `0.8.0` | Funktional vollständige Beta | Stabilisierung |
| `0.9.0` | Release Candidate | Release-Qualifizierung |
| `1.0.0` | Stabile, akzeptierte Baseline | Produktionsrelease |

Die Roadmap ist bewusst inkrementell aufgebaut. Version `0.1.0` stellt **nicht** das vollständige Produkt dar.

Einzelheiten zu Meilensteinen stehen in [`docs/ROADMAP.de.md`](docs/ROADMAP.de.md).

## Mitarbeit

Das Repository soll hauptsächlich von SASD gepflegt werden; Beiträge sollten jedoch ohne schwergewichtigen Prozess möglich bleiben.

Vor einem Beitrag [`CONTRIBUTING.de.md`](CONTRIBUTING.de.md) lesen. Wesentliche Umfangs- oder Architekturänderungen sollten vor der Implementierung in einem Issue besprochen werden.

Das Projekt verwendet kurzlebige Branches, einen releasefähigen `main`-Branch, Conventional Commit Messages und automatisierte Qualitätsprüfungen, sobald diese verfügbar werden.

## Lizenz

SASD PIMS steht unter der **Apache License 2.0**.

Der vollständige Lizenztext steht in [`LICENSE`](LICENSE). Drittanbieterabhängigkeiten unterliegen weiterhin ihren jeweiligen Lizenzen und müssen vor einem Release dokumentiert werden.

## Projektstatus

Die technisch akzeptierte Implementierung `0.0.1-internal` und die lokalen Release-Nachweise sind vollständig.
Die Entwicklung zielt nun auf `0.1.0 — Praktisch nutzbarer Projektkatalog`. Es wurde kein öffentliches Release-Artefakt veröffentlicht. Issues, Screenshots und Versionshinweise unterscheiden zwischen:

- geplant;
- implementiert;
- verifiziert;
- veröffentlicht.

Funktionen nicht allein deshalb als abgeschlossen kennzeichnen, weil sie in Anforderungen oder Architekturunterlagen beschrieben sind.
