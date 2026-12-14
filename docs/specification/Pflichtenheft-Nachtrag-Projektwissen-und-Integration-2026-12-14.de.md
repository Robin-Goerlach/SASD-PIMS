# SASD PIMS — Pflichtenheft-Nachtrag: Projektwissen, Vorlagen und Werkzeugverknüpfungen

**Sprache:** [English](Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md) | Deutsch

**Stand:** 14.12.2026 · **Status:** Technischer Änderungsvorschlag / nicht zur Implementierung freigegeben · **Änderung:** CR-2026-12-14 ([#5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5))

Grundlagen: [Lastenheft-Nachtrag](../requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md), [Pflichtenheft v0.1](pflichtenheft-v0.1/documents/SASD-PIMS-Pflichtenheft-v0.1.md), [Architektur-Nachtrag](../architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.de.md). Bestehende Projekt-/Requirement-/ExternalReference-Use-Cases, Sicherheits-, Migrations- und Exportverträge bleiben maßgeblich; die folgenden Entitäten sind logische Kandidaten, keine genehmigte physische Schemaänderung.

## 1. Technische Umsetzung

| Bereich | Lösungsvorschlag |
| --- | --- |
| Chat | Chat mit stabiler ID, normalisierter ProjectChat-Zuordnung (n:m), optionalen ChatRelations, Zeit-/Statusfeldern und Tags. SummaryRevision mit Markdown, Quellenstand, Revisionsnummer, Erfassungsdatum, Prüfflag; konsolidierte Revision getrennt von neuester Revision. Keine Volltranskriptpflicht. |
| PDF | ArchiveRoot (lokal konfigurierbar), ArchiveReference mit relativem Pfad, Chat-ID, Versionsnummer, Exportdatum, optionaler SHA-256, Größe/Prüfstatus. Keine automatische Kopie oder Verschiebung. Anzeige fehlender/unzugänglicher Datei; explizite Verifikation, keine ungefragte Suche. Alte absolute lokale ExternalReferences weiterhin unterstützen. |
| Repositories | RepositoryResource und ProjectRepository n:m; Anbieter-/Remote-ID optional, URI-Validierung; nicht aus Projektname ableiten. DokumentReference referenziert Resource und Pfad plus Ref-Art (Branch, Tag, Commit), alternativ externe URL. Commitbezug unveränderlich; Branch/Tag kann sich ändern. |
| Quellen | Bestehende ExternalReference/RequirementSource erweitern oder auf gemeinsame Ressourcen referenzieren; Chat-/Summary-Revision, PDF-Seite oder Dokument-/Commitbezug optional verknüpfen. Kein paralleler allgemeiner Linkbestand. Bestehende projektlokale Referenz-Ownership nicht ohne Migration aufheben. |
| Bibliothek | RequirementDefinition und unveränderliche freigegebene DefinitionRevision; ProjectRequirement bleibt bestehende projektlokale Entität mit stabiler Kennung, verweist auf konkrete Bibliotheksrevision und hält eigene Konkretisierung/Abweichung. Statusdimensionen unabhängig. Prüf-/Abnahmekriterien, Verifikation und Abnahme mit Datum und Nachweis. |
| Vorlagen | ProjectTemplate, TemplateRevision, TemplateRequirement (Referenz auf DefinitionRevision), optionale Parent/Profile-Referenzen. Zusammensetzung als azyklischer Graph; Versionen und IDs explizit. Neue Revision statt Überschreiben veröffentlichter Vorlage. Preview berechnet Vereinigung, erkennt Konflikte und zeigt Diff. Apply transaktional und explizit, ohne stille Updates. |
| Tasks | Nach Scope-ADR: LocalTask mit Projektbezug, Status, Priorität, optionaler Verantwortung, Herkunft/Ergebnis, Datum; ExternalTaskReference mit führendem System und externer ID/URL, optionalem lesendem Status-Snapshot. Gemeinsame fachliche Zuordnung über TaskRequirement n:m; Aufgabe ohne Anforderung zulässig. Keine automatisierte Requirement-Abnahme. |
| Task-Vorlagen | TaskTemplateRevision, Zuordnung zur Vorlage/Anforderungsdefinition, Vorschau und explizite Übernahme; nachvollziehbare Herkunft; idempotente Wiederanwendung. |
| Tools | Zunächst bestehendes ExternalReference-Modell für Projekt-/Requirement-Links verwenden (Semantik Board, Epic, Story, Issue etc. ergänzen, falls nötig). Später ExternalToolResource und ProjectTool n:m für gemeinsame Instanzen; projektspezifische Ziel-URL, optionaler Provider, Kategorie und Aktivitätszustand. Ein Task/Projekt kann unterschiedliche Ziele besitzen. Kein Provider-SDK für einfache Links. |

Project, Product, Requirement, Task, Milestone, Release, Decision, Risk bleiben unterschiedliche Fachkonzepte. Projektbezug ist für projektbezogene Instanzen erforderlich, globale Definitionen und Ressourcen können unabhängig existieren. Referenzielle Integrität, Archivierung, Löschschutz historischer Versionen und Konfliktprüfung sind zentral in Domain/Application zu behandeln. Projektübergreifende Links dürfen nicht zu unkontrollierter Änderung anderer Projekte führen.

## 2. UI und Arbeitsabläufe

- Projektcockpit: Status, Standdatum/Review, Ziele, zuletzt konsolidierte Chat-Summary, offene Fragen/Blockaden, nächste Schritte, Anforderungen mit Konsolidierungsstatus und optional lokale/externe Tasks. Links zu Repository, Spezifikationen, PDF-Archiv, agilem Board, Issues, CI, Tests und Releases kontextbezogen öffnen.
- Chat-Aufnahme: Titel/Datum/Quelle, Projekt(e), Summary einfügen, PDF-Datei auswählen und optional Hash ermitteln; Status und Version sichtbar. Summary-Vorlage als editierbarer Markdown-Text; keine externen Inhalte automatisch laden oder rendern. Volltextsuche über lokal gespeicherte Summaries; PDF-Inhaltsindex später optional.
- Anforderungstriage: extrahierte/manuelle Kandidaten prüfen, duplizierte/widersprüchliche Aussagen markieren, Quellenrevision festhalten, bestehende Anforderung verknüpfen oder neue anlegen. Konsolidiert bedeutet dokumentiert/abgeglichen, nicht implementiert.
- Vorlagenassistent: leeres Projekt oder Vorlage/Profil auswählen, erforderliche und optionale Einträge anzeigen, Konflikte lösen, Abweichungen begründen, Übernahme bestätigen. Bestehendes Projekt selektiv als Vorlage exportieren, projektspezifische/sensible Inhalte standardmäßig ausschließen.
- Aufgaben/Tools: Board-Link auch ohne Tasks; Links am Projekt und Requirement öffnen; bei externer Aufgabe Statusquelle/-datum anzeigen oder unbekannt. Modus intern/extern/hybrid/deaktiviert konfigurierbar, ohne Datenverlust beim Wechsel. Kein Kanban-Editor.
- Wiederaufnahme: aus aktuellen Fachdaten und Summaries eine datierte Ansicht/Markdown-Übersicht ableiten; fehlende oder alte Informationen deutlich markieren. Keine KI erforderlich.

## 3. Schnittstellen und Datenhoheit

PIMS ist führend für lokale Registerdaten und freigegebene lokale Entscheidungen/Abnahmen; GitHub ist führend für versionierte fachliche und technische Spezifikation, Quellcode, Issues und Releases. Spezifikationsbezug enthält mindestens Dokument-ID/URI, Version/Commit und optional Abschnitt/Requirement-ID. Unterschiedliche Revisionen bzw. Abweichungen werden als ausstehender Abgleich sichtbar. Export erzeugt kontrollierten Markdown-Änderungsvorschlag mit stabilen IDs und Revisionen; kein automatischer Commit. CI/Testsystem bleibt führend für technische Nachweise. Externer Task bleibt im Fremdsystem führend; ein lokaler Cache ist nur lesender Snapshot mit Zeitpunkt, Quelle und Aktualitätskennzeichen.

Integrationsstufen:
1. Manuelle HTTPS-Links über vorhandenen Safe-Open-Use-Case, ohne Netzwerkprobe.
2. Typisierte Referenzen und Zuordnungen zu Anforderungen/Tasks; Werkzeuginstanz nur bei belegtem Bedarf.
3. Konfigurierbare URL-Vorlagen mit sicherer Parameterkodierung.
4. Separat genehmigter lesender Adapter, begrenzte Antworten, Timeout/Abbruch, expliziter Abruf und Offline-Fallback.
5. Kontrollierte Anlage externer Tasks mit Vorschau, Bestätigung und Idempotenz; Synchronisation nur mit gesonderter Konflikt-/Berechtigungsentscheidung.

Kein paralleler Provider-/Task-Status, keine gemeinsam beschreibbare Fremddatenbank. Reqloom und SASD-TaskHost-Local auf tatsächlich nutzbare Fachlogik/Verträge prüfen, bevor neuer Code entsteht; keine Kopplung an deren UI oder Datenbank.

## 4. Persistenz, Suche und Sicherheits-/Qualitätsanforderungen

SQLite/EF Core, additive migrationssichere Erweiterungen; bestehende IDs, Historie und Referenzen erhalten. Vor Migration verifizierter Backup, atomare Anwendung, Fehlermeldung und Recovery gemäß Baseline. Export-/Importformat erst nach Schema-/Kompatibilitätsreview erweitern: Referenzen, Revisionsbindungen, Beziehungen und Statusquellen vollständig abbilden; lokale Pfade maschinenlokal kennzeichnen. Externe PDF-Dateien nicht automatisch in JSON/DB-Backup einbetten, separate Archivsicherung dokumentieren. Unbekannte oder nicht auflösbare Ressourcen in Import-Vorschau anzeigen, keine Daten ungeprüft überschreiben. Suche begrenzen, paginieren, nach Projekt/Typ/Status filtern; FTS/semantische Suche nur bei Bedarf. Projektübergreifende Matrix ist abgeleitete Ansicht, keine duplizierte Datenhaltung.

HTTPS-Link validieren über bestehende zentrale Policy; keine eingebetteten Credentials, Secret-Parameter, unsichere Schemes oder ungeprüfte Shell-Argumente; nur explizites Öffnen per OS-Browser, kein Hintergrundfetch. Lokale Archivpfade auf gültige konfigurierte Roots/zulässige Ziele prüfen, Traversal und unerwartete Pfadumleitung verhindern. Markdown als nicht vertrauenswürdigen Inhalt behandeln, keine Skripte oder automatischen Remote-Ressourcen. Keine Chat-/PDF-Inhalte, Zugangsdaten oder sensible Ziel-URLs in Logs; Audit selektiv und datensparsam. Adapter-Credentials später über genehmigte OS-Secret-Speicherung, nicht in SQLite/Export. Alle Kernfunktionen bleiben ohne Netzwerk und Providerkonto nutzbar. Neue UI respektiert Tastatur, DPI, Screenreader-Grundlagen und bestehende Lokalisierung.

## 5. Rückverfolgbarkeit und Abnahmeplan

Test-IDs sind Vorschläge; alle folgenden Prüfungen sind **offen**, nicht als bestanden zu interpretieren. Ergänzen bestehende AT-F-REQ/PRO/REF/SRH/EXP/SEC, ersetzen sie nicht. Die jeweiligen Akzeptanzkriterien des Lastenheft-Nachtrags gelten zusätzlich einzeln.

| Test-ID | Lastenheft-ID | Prüfverfahren / erwarteter Nachweis |
| --- | --- | --- |
| AT-CR-KNW-01 | LF-KNW-001, 002, 005 | Real-SQLite: Chat mehreren Projekten zuordnen, zweite Revision speichern, vorherige und nachfolgende verlinken, Suche, Reload, Konsolidierungsstand erhalten. |
| AT-CR-KNW-02 | LF-KNW-003 | Zwei PDF-Exporte, Root-Wechsel, fehlende Datei, manipulierte Prüfsumme, Traversal-Negativtest; keine ungewollte Kopie. |
| AT-CR-KNW-03 | LF-KNW-004, 006, 007 | UI: Summary-Standard, nicht belegter Status, Wiederaufnahme-Drilldown und Kandidatenübernahme erst nach Bestätigung. |
| AT-CR-REP-01 | LF-REP-001, 003 | Repo n:m, unterschiedlicher Name, Projekt ohne Repo, Teilprojekt, Archivieren/Umbenennen ohne Verlust; Reload/Export. |
| AT-CR-REP-02 | LF-REP-002 | Beweglicher Branch-/Tag-Bezug und historischer Commit-Link getrennt öffnen; ungültiger Ref/URI abweisen. |
| AT-CR-RLB-01 | LF-RLB-001, 002, 003 | Bibliothek/Projektanforderung, Version pinnen, Konkretisierung, alte Fassung unverändert; Projekt A/B unabhängig. |
| AT-CR-RLB-02 | LF-RLB-004, 005, 006 | Projektübergreifende Relation, Ausnahme, Statusdimensionen unabhängig, fehlende Spezifikation/Nachweise sichtbar, Matrix-Drilldown. |
| AT-CR-RLB-03 | LF-RLB-007 | Reproduzierbarer Markdown-Export mit IDs/Revisionen/Quellen, keine Remote-Schreiboperation. |
| AT-CR-TPL-01 | LF-TPL-001, 002 | Leeres Projekt und kombinierte Vorlage, Dublette, widersprüchliche Version und Zyklus; Preview/Cancel/atomarer Apply. |
| AT-CR-TPL-02 | LF-TPL-003, 004 | Vorlagen-Diff, explizites Upgrade, alte Projektfassung intakt; selektive Extraktion ohne sensible Daten. |
| AT-CR-TPL-03 | LF-TPL-005 | Link zu RDS/Repo-/CI-Template ohne eingebauten Generator. |
| AT-CR-TSK-01 | LF-TSK-001, 002, 003 | Task ohne Requirement und n:m; Status, Abhängigkeit/Zyklus, Historie, keine automatische Abnahme bei Task-Abschluss. |
| AT-CR-TSK-02 | LF-TSK-004, 005 | Kandidat/Task-Template kontrolliert übernehmen, erneute Anwendung ohne Dubletten; externe Statusänderung nicht lokal editierbar, Moduswechsel erhält Daten. |
| AT-CR-INT-01 | LF-INT-001, 002, 003, 004 | Board-Link und direkte Issue-/Story-Links mehrerer Anbieter, gemeinsame Instanz; Projektcockpit ohne Link/offline weiterhin nutzbar; kein API-Call. |
| AT-CR-INT-02 | LF-INT-005, 006 | Nur falls freigegeben: Fake-Adapter, Timeout, ungültige Antwort, abgelaufener Snapshot, Schreibbestätigung/Idempotenz/Konflikt. |
| AT-CR-SEC-01 | LF-INT-007 | Negative URI-/Credential-/Markdown-/Pfadtests, Logs/Export ohne Geheimnisse, keine ungefragte Netzübertragung. |
| AT-CR-OPS-01 | LF-INT-008 | Real-SQLite-Migration, Export/Import-Roundtrip soweit freigegeben, Backup/Restore mit Beziehungen und Revisionen, getrennte Archivverantwortung, Offline- und UI-Smoke-Test. |

Zusätzlich Architekturtests für Abhängigkeitsrichtung und Domain-Unabhängigkeit, Performance-Baseline mit realistischer Chat-/Requirement-Menge vor FTS-Entscheidung sowie Regressionstests der bestehenden Version. Kein neuer Test gilt allein durch diesen Plan als implementiert.

## 6. Umsetzungsgrenzen und offene Entscheidungen

Aktuellen Code-/Teststand (README und Changelog weichen voneinander ab) vor Implementierungsplanung prüfen. Keine Migration, API, neue Library oder automatische Synchronisation aus diesem Dokument allein ableiten. Vor Scope-Freigabe klären: lokale Tasks versus TaskHost, Reqloom-Abgrenzung, Modell/Versionierung externer Referenzen, Aufbewahrung/Backup des PDF-Archivs, fachliche Statusvokabulare, Zuordnung der Ausbaustufen zum bestehenden Releaseplan. Bestehende Baseline und AGENTS-Milestone gelten bis zur expliziten Entscheidung.
