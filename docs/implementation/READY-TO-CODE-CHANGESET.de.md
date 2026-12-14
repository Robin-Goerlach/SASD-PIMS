# Ready-to-Code-Änderungssatz

**Sprache:** [English](READY-TO-CODE-CHANGESET.md) | Deutsch

Diese Repository-Ergänzung ist vor dem ersten Commit mit Produktquellcode anzuwenden.

## Ergänzt

- `.gitattributes`;
- Implementierungsbaseline;
- versionierte Markdown-Quellen von Lastenheft/Pflichtenheft und deren eingebettete Grafiken;
- Architektur-v1.0-Hauptdokument, Diagramme und Register;
- detaillierte Entwicklungsroadmap;
- Datenbankspezifikation für P1/0.1;
- UI-/UX-Spezifikation für P1/0.1;
- Test-/Abnahmespezifikation;
- Vertrag zum vertikalen Schnitt;
- initialer Commit-Plan;
- Dokumentationsindex.

## Aktualisiert

- Haupt-README:
  - Status wird Ready-to-Code/vor Implementierung;
  - Windows 11 x64 ist die unterstützte Baseline;
  - Lizenz korrekt als Apache-2.0 angegeben;
  - ungültiger Verweis auf `LICENSE-DECISION.md` entfernt;
  - Links zur Dokumentationsbaseline hinzugefügt;
- Architektur-README verweist auf die tatsächliche Baseline;
- kompakte Roadmap verweist auf detaillierte Planung;
- initialer Issue-Backlog dokumentiert den abgeschlossenen P0-Dokumentationsblock und den evidenzbasierten Publish-Vergleich;
- Änderungsprotokoll dokumentiert die Baseline.

## Bewusst nicht ergänzt

- Anwendungsquellcode;
- unechte Implementierungsscreenshots;
- CI-Workflow vor Vorhandensein einer Solution;
- Installer-/Updateframework;
- neue Drittanbieterpakete;
- generierte PDF-/DOCX-Kopien der Quelldokumente;
- vollständiges zukünftiges physisches Datenbankschema für 1.0.

## Vorgeschlagener Commit

```text
chore(repo): establish ready-to-code implementation baseline
```

Vorgeschlagener Nachrichtentext:

```text
Version the approved requirements and architecture sources, add the
vertical-slice database/UI/test specifications, define repository
line-ending policy, and align README licence/platform statements.

Prepare milestone 0.0.1-internal without adding product code or
premature runtime dependencies.
```
