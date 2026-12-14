# Architektur-Nachtrag / ADR-Kandidat CR-2026-12-14 — Projektwissen, Vorlagen und externe Werkzeuge

**Sprache:** [English](ADR-CR-2026-12-14-Projektwissen-und-Integration.md) | Deutsch

**Status:** Proposed (Scope-/Architekturreview erforderlich; keine Freigabe zur Implementierung)  
**Datum:** 14.12.2026  
**Bezug:** [Issue #5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5), [Lastenheft-Nachtrag](../requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md), [Pflichtenheft-Nachtrag](../specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md), [SAD Baseline 1.0](baseline-v1.0/documents/SASD-PIMS-Software-Architecture-Document-v1.0.md).

## Kontext und Entscheidungstreiber

Projektinformationen verteilen sich über lange Chats, manuell archivierte PDFs, Git-Repositories mit unabhängigen Namen, Anforderungen und agile Werkzeuge. Die Wiederaufnahme nach längerer Pause muss ohne vollständiges Lesen alter Chats möglich sein. Projektvorlagen sollen wiederkehrende, überprüfbare Engineering-Anforderungen wiederverwenden. Gleichzeitig drohen doppelte Requirements- und Task-Verwaltung, ein DMS/Kanban-Monolith und unkontrollierte Fremdsystemkopien.

Bestehende Baseline: .NET 10, WinForms, Application/Domain/Infrastructure, SQLite/EF Core, local-first, typisierte Referenzen, keine verpflichtenden Provider. Die Baseline unterscheidet Requirement und Task und schließt allgemeine Task-Verwaltung aus. Diese Entscheidung bleibt für Kanban, Issue-Tracking, Sprints, Zeiterfassung und operative Planung bestehen. Eine begrenzte lokale Task-Entität ist eine **vorgeschlagene ausdrückliche Ausnahme**, keine bereits angenommene Architekturentscheidung.

## Vorgeschlagene Architekturentscheidungen

| Kandidat | Entscheidungsvorschlag | Betroffene Baseline / Konsequenz |
| --- | --- | --- |
| CR-ADR-A | Lokales Projektgedächtnis: Summaries und fachliche Verknüpfungen in SQLite, vollständige Chat-PDFs extern, manuelle Aufnahme ohne API-Zwang. | SAD §§4,7,8,13; AX-003 bleibt für DMS/Vollarchiv bestehen. Archivbackup separat. |
| CR-ADR-B | Ressourcenidentität unabhängig von Projektname und Besitzer; explizite n:m-Zuordnungen für Repositories, Chats und bei Bedarf Werkzeug-Instanzen. Historische Ref-/Revisionsbindung. | SAD §§7,8,13; bestehende Ownership-Regeln der ExternalReferences nur über geprüfte Migration/Adapter erweitern. |
| CR-ADR-C | Fachliche Requirements-Bibliothek und Vorlagen im PIMS-Modul, kein zweiter unabhängiger Requirements-Kern. Versionierte Definitionen, projektlokale Instanzen, explizite Vorschau und Apply. | SAD §§6–8; LF-PRO-006 konkretisiert, bestehende Requirement-Keys unverändert. Reqloom-Konzepte prüfen, keine automatische Übernahme oder Stilllegung. |
| CR-ADR-D | Externe Tasks und optionale HTTPS-Links zuerst; minimale interne Aufgaben als begrenzter Scope-Kandidat. Anforderung/Task n:m; genau ein führendes System je Aufgabe. | SAD §§4,7,13,17; LF-REF-001 nutzen. LA-003/AX-001 erfordern Präzisierung, bevor interne Tasks implementiert werden. TaskHost prüfen. |
| CR-ADR-E | Aktive Integrationen erst nach separatem ADR/PoC. Passive Links brauchen keine Provider-SDKs, keinen Netzprobe-Mechanismus und keinen Sync-Dienst. | SAD §13; AX-005 bleibt unverändert. |
| CR-ADR-F | Konsolidierungs-, Umsetzungs-, Verifikations- und Abnahmestände getrennt; abgeleitete Cockpit-/Traceability-Ansichten, keine separate Projektstatus-Wahrheit. | SAD §§7,12,18; keine Anforderungsabnahme aus Task-Status ableiten. |

Diese Kandidaten sind absichtlich noch nicht als ADR-0093 ff. nummeriert. Nach Review sind die tatsächlich angenommenen Entscheidungen in das bestehende ADR-/Traceability-/Quality-Gate-Register zu übernehmen; die 92 bestehenden ADRs und ihre Statuszählung bleiben bis dahin unverändert.

## Systemkontext und logische Komponenten

```mermaid
flowchart LR
    UI[WinForms Projektcockpit]
    APP[Application Use Cases]
    DOM[Domain: Projekt, Requirement, Quellen, Vorlagen]
    INF[Infrastructure: EF Core, Safe Open, optionale Adapter]
    DB[(SQLite)]
    PDF[Externes PDF-Archiv]
    GIT[GitHub: Spezifikation, Code, Issues, CI, Releases]
    AGILE[Externes agiles Werkzeug / Kanban]
    UI --> APP
    APP --> DOM
    INF --> APP
    INF --> DOM
    INF --> DB
    INF -. explizit geoeffnete Datei .-> PDF
    INF -. expliziter Browser-Link .-> GIT
    INF -. expliziter Browser-Link .-> AGILE
```

Fachmodule innerhalb des bestehenden modularen Monolithen: Projektkatalog, Wissens-/Chat-Erschließung, Ressourcen/Referenzen, Requirements und Vorlagen, optional lokale Task-Referenzen/-Register, Governance und abgeleitete Sichten. Diese sind Verantwortungsbereiche, **keine** Aufforderung zu neuen Projekten, Services, Event-Bus, Plugin-Framework oder getrennten Datenbanken.

- Domain hält Identität, Anwendbarkeit, Revisionen, Statusinvarianten und Relationen; keine WinForms-/EF-/Provider-/Filesystem-Typen.
- Application orchestriert Save/Link/Preview/Apply/Search/Review/Export/Open, kontrolliert Transaktionen, Validierung und Konflikte.
- Infrastructure implementiert Persistenz, Migrations-/Recovery-Pfade, sichere lokale Pfade und Browser-Öffnung. Provider-Ports erst einführen, wenn ein aktiver Adapter genehmigt ist.
- UI zeigt provenance, Revisionen, fehlende/alte Daten und Quellen; keine Fach- oder Persistenzlogik.

## Informationsmodell, Lebenszyklus und Datenhoheit

```mermaid
erDiagram
    PROJECT ||--o{ PROJECT_CHAT : links
    CHAT ||--o{ PROJECT_CHAT : links
    CHAT ||--o{ SUMMARY_REVISION : contains
    CHAT ||--o{ PDF_REFERENCE : archives
    PROJECT ||--o{ PROJECT_REPOSITORY : links
    REPOSITORY ||--o{ PROJECT_REPOSITORY : links
    REPOSITORY ||--o{ DOCUMENT_REFERENCE : provides
    PROJECT ||--o{ PROJECT_REQUIREMENT : owns
    REQUIREMENT_DEFINITION ||--o{ DEFINITION_REVISION : versions
    DEFINITION_REVISION o|--o{ PROJECT_REQUIREMENT : origin
    TEMPLATE ||--o{ TEMPLATE_REVISION : versions
    TEMPLATE_REVISION ||--o{ TEMPLATE_REQUIREMENT : includes
    DEFINITION_REVISION ||--o{ TEMPLATE_REQUIREMENT : pins
    PROJECT ||--o{ PROJECT_TOOL : links
    EXTERNAL_TOOL ||--o{ PROJECT_TOOL : links
    PROJECT ||--o{ TASK_OR_REFERENCE : owns
    TASK_OR_REFERENCE ||--o{ TASK_REQUIREMENT : links
    PROJECT_REQUIREMENT ||--o{ TASK_REQUIREMENT : links
```

Logisches Zielmodell, nicht physische Tabellenfreigabe. Optionalität und Projektbesitz sind in der technischen Spezifikation zu präzisieren; bestehende Anforderungen dürfen ohne Bibliotheksdefinition existieren. Werkzeuginstanzen erst generalisieren, wenn passive Links nicht ausreichen.

**Datenhoheit:** PIMS besitzt Chat-Metadaten/Summary, Projektzuordnung, Bibliothek, Kandidaten, Registerzustand und Abnahmeentscheidung. Der PDF-Export ist die vollständige historische Gesprächsquelle. GitHub-Dokumente sind die freigegebene Spezifikation. PIMS referenziert den genauen Stand und macht Drift sichtbar. Externe Tasks bleiben im Fremdsystem; ein Snapshot enthält Quelle, Abrufzeit, Aktualität und unbekannten Zustand. Keine unabhängige lokale Editierbarkeit externer Statuswerte. Ein Task kann ohne Requirement bestehen, die Projektzuordnung bleibt zwingend. Alle erledigten Tasks sind kein Nachweis einer erfüllten Anforderung.

**Versionsbindung:** Freigegebene Definitionen/Vorlagen und historische Summary-Stände sind unveränderliche logische Revisionen; eine Bearbeitung erzeugt einen neuen Stand. Projektanforderungen bleiben an ihre verwendete Revision gebunden. Vorlagen-Graph ohne Zyklen, Deduplikation nur identischer Definition/Revision, widersprüchliche Fassungen sichtbar. Vorschau/Apply atomar mit expliziter Freigabe. Projektkopie enthält standardmäßig keine Quell-URLs, personenbezogenen Daten, Chats oder historische Tests. Revisions- und Referenzhistorie wird nicht beim Archivieren entfernt.

## Alternativen und Trade-offs

| Alternative | Bewertung |
| --- | --- |
| Alle Chats/Dateien in SQLite importieren | Volltextkomfort, aber Backup-Aufblähung, Datenschutz und DMS-Doppelentwicklung; nicht gewählt. |
| Nur Links ohne lokale Summaries | Sehr schlank, aber kaum Wiederaufnahme-/Suchnutzen; für Chatwissen nicht ausreichend. |
| Reqloom separat mit synchronisiertem Requirements-Bestand | Eigenständiges Produkt möglich, aber doppelte Datenhoheit und Integrationsaufwand. Vorläufig keine parallele Entwicklung; gemeinsame Fachlogik erst bei nachgewiesenem Bedarf prüfen. |
| Vollständiges Kanban in PIMS | Scope-Ausweitung, Workflows/Zeiterfassung und Konkurrenz zu TaskHost/GitHub; verworfen. |
| Ausschließlich externe Taskverwaltung | Minimaler Aufwand; bleibt zunächst Standard. Lokale Minimal-Tasks als mögliche Ergänzung für kleine Offline-Projekte. |
| Manuelle typisierte Links zuerst | Geringe Abhängigkeiten, einfach und robust; keine Live-Statusdaten. Bevorzugte erste Stufe. |
| Aktive Provider-Synchronisation von Anfang an | Offline-/Sicherheits-/Konfliktaufwand ohne belegten Nutzen; zurückgestellt. |

## Qualität, Sicherheit, Migration und Governance

- Lokale Datenhoheit, kein Hintergrundfetch bei Anzeige/Suche; explizite Browser-/Dateiöffnung mit zentraler Target-Policy. Externe Daten sind untrusted; Markdown ohne aktive Inhalte, keine Secrets/Chat-Volltexte in Logs, URL- und Pfadvalidierung, Archiv-Root-Wechsel kontrolliert.
- SQLite-Migration und Austauschformat getrennt versionieren, reale Daten-Roundtrips, Backup/Restore und Regressionstests. Referenzen auf Fremddaten sind kein Backup der Fremddaten; Archivpfade portabel halten, externe Dateien nicht ungefragt einbetten.
- Nachweis der Schichtentrennung durch bestehende Architekturtests, Ergänzung der Acceptance-Tests AT-CR-* aus dem Pflichtenheft. Performance mit realistischen Summary-/Anforderungsmengen messen, FTS erst danach entscheiden.
- Keine automatische ChatGPT-Vollerfassung voraussetzen. KI-Vorschläge optional, mit Herkunft, Review, Kosten-/Datenschutzprüfung und ohne automatische Annahme. Externe API-Zugriffe nur nach eigenem PoC/ADR (Auth/Secrets, Timeouts, Datenminimierung, Offline-Fallback, Idempotenz/Schreibzuständigkeit).
- Freigabepunkte: Scope-Ausnahme interne Tasks, Reqloom/TaskHost-Abgleich, Resource- und Revision-Modell, ArchiveRoot/Sicherungsstrategie, Statussemantik, Austauschformat und Roadmap. Aktiven Milestone nicht stillschweigend ändern; keine Code- oder Schemaänderung durch diesen Nachtrag.

## Rückverfolgbarkeit

CR-ADR-A → LF-KNW-001–007; B → LF-REP-001–003, LF-INT-003; C → LF-RLB-001–007, LF-TPL-001–005; D → LF-TSK-001–005, LF-INT-001–004; E → LF-INT-005–008; F → LF-KNW-006/007, LF-RLB-005/006, LF-TSK-002. Vollständige Prüfmapping-Tabelle im Pflichtenheft-Nachtrag. Implementierungsstatus aller neuen Kandidaten: nicht nachgewiesen. Bereits vorhandene Funktionalität ist durch Code-/Testreview zu identifizieren, nicht aus diesem Dokument abzuleiten.
