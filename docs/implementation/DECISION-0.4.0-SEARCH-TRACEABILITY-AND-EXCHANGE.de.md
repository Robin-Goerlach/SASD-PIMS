# SASD PIMS — Entscheidungsnotiz 0.4.0: Suche, Rückverfolgbarkeit und portabler Datenaustausch

**Sprache:** [English](DECISION-0.4.0-SEARCH-TRACEABILITY-AND-EXCHANGE.md) | Deutsch

**Status:** Zur Implementierung freigegeben  
**Meilenstein:** `0.4.0 — Search, traceability and portable exchange`  
**Datum:** 2026-08-20

## Zweck

Diese Entscheidung legt die kleinsten öffentlichen Verträge für Suche, Rückverfolgbarkeit, Audit und Export in 0.4.0 fest. Sie ersetzt die Roadmap-Reihenfolge zur Importvorschau für diesen Meilenstein: 0.4.0 unterstützt ausschließlich Export; Import bleibt für Release 1.1 geplant.

## Suche

Die Suche erfolgt lokal über parametrisierte EF-Core-/SQLite-Lesemodellabfragen. Sie umfasst Projects, Requirements, ProjectBlockers und ExternalReferences global und innerhalb eines Projekts. Durchsuchbar sind Projektschlüssel, Name, Kurzbeschreibung, Ziel, Nutzen, Verantwortung und Tags; Anforderungsschlüssel, Titel, Beschreibung, Begründung und Quellenzusammenfassung; die vorhandene Blocker-Zusammenfassung, Details und Lösungsnotiz; sowie Titel und Ziel der ExternalReference.

Objekttyp und Projekt sind globale Filter. Bestehende Projektfilter bleiben kombinierbar. Ergebnisse haben stabile Entitäts-/Projektidentitäten, Objekttyp, Projektkontext, Schlüssel/Titel und einen knappen Trefferhinweis. Sortierung und Ergebnisbegrenzung/Seitennavigation erfolgen im Abfragevertrag. WinForms darf keine vollständigen Aggregate zur Filterung laden. Mit LIKE und gezielten normalen Indizes beginnen; FTS5 erfordert Benchmark-Nachweise, dass dies nicht ausreicht.

## Rückverfolgbarkeit

Rückverfolgbarkeit ist eine schreibgeschützte Projektion ausschließlich vorhandener Beziehungen:

- Project → Requirement → AcceptanceCriterion → VerificationReference;
- Requirement → SourceReference;
- Requirement → ExternalReferences;
- Project → ExternalReferences;
- Project → Blockers.

Es gibt keine Anforderungsbeziehung, generische Beziehungstabelle, Graph-Engine oder Abhängigkeitsvokabular. Die UI bietet eine native hierarchische Ansicht und Navigation zu den dargestellten Fachobjekten.

## Selektive Änderungsereignisse

`ChangeEvent` ist additiv, bei normalen Benutzeroperationen nur ergänzbar und kein Event Sourcing. Es enthält stabile Id, ProjectId, EntityType, EntityId, EventType, OccurredAtUtc und optional kurze maskierte alte/neue Werte.

Die Positivliste ist beschränkt auf Projektphase, Aktivitätszustand, Review-Steuerungsfakten, relevante Zieldatumsänderungen und Archivieren/Reaktivieren; Anforderungspriorität, Entscheidungsstatus und Entscheidungsbegründung; Blockererstellung/-auflösung; sowie relevante Änderungen an ExternalReference-Metadaten. Vollständige Beschreibungen, Begründungen, Ziele, Dokument-/Chatinhalte und sonstiger sensibler Volltext werden niemals als alte/neue Werte gespeichert. Zieländerungen von ExternalReference dürfen vermerken, dass sich das Ziel geändert hat, aber keines der beiden Ziele speichern. Benutzer können Änderungsereignisse weder bearbeiten noch löschen.

## Portabler Datenaustausch 1.0

Die öffentliche Hülle verwendet `formatId = "sasd-pims-exchange"` und `formatVersion = "1.0"`. Produkt-, Datenbankschema- und Austauschversion sind unabhängig. Der vollständige Export enthält portable Projects, Tags, Steuerungs-/Review-/Zieldatumsfakten, Requirements, geordnete AcceptanceCriteria, Blockers und Lösungsfakten, ExternalReferences, Quellen-/Verifikationsbeziehungen und ChangeEvents. Beziehungen verwenden stabile IDs; lesbare Schlüssel dürfen diese ergänzen, aber niemals ersetzen. Kontrollierte Werte sind kanonische sprachneutrale Werte; jede Sammlung ist deterministisch sortiert.

Der JSON-Vertrag wird von einem versionierten JSON-Schema begleitet. Geschrieben wird über eine temporäre Datei im selben Verzeichnis, vollständige Serialisierung und Validierung, Flush und anschließenden atomaren Ersatz/Umbenennung. Fehler dürfen kein unvollständiges Ziel sichtbar machen. Geheimnisse und verbotene Daten sind ausgeschlossen.

Absolute lokale Datei-/Verzeichnisziele bleiben unverändert und tragen ein explizites rechnerlokales Kennzeichen. Export liest, kopiert, bettet, relativiert oder transformiert referenzierte Dateien nicht. Relative Workspace-Pfade bleiben außerhalb des Umfangs.

## Markdown-Projektsteckbrief

Der deterministische menschenlesbare Projektexport enthält Identität/Stammdaten, Phase/Aktivität, Review- und Terminfakten, Tags, Anforderungen mit Priorität/Entscheidungszustand und Abnahmekriterien, offene/gelöste Blocker sowie Projekt-/Anforderungsreferenzen. Es ist ein generierter Export, keine gespeicherte Berichtshistorie oder Markdown-Vorschau innerhalb der Anwendung.

## Performance-Baseline

Der reproduzierbare synthetische Testdatenbestand umfasst ungefähr 500 Projekte, 10.000 Anforderungen, 20.000 externe Referenzen, repräsentative Blocker und lässt sich auf 100.000 ChangeEvents erweitern. Ziel ist, dass 95 % typischer Such-/Filteroperationen in der dokumentierten Umgebung in weniger als zwei Sekunden abgeschlossen werden. Eine Zielverfehlung wird transparent berichtet und untersucht, bevor FTS5 oder eine andere spezialisierte Optimierung eingesetzt wird.

## Explizite Nichtziele

In 0.4.0 werden kein JSON-/CSV-Import, keine Vorschau, kein Merge-/Konfliktframework, keine Anforderungsbeziehungen, kein generischer Beziehungsmechanismus, kein externer Suchdienst, kein ungemessenes FTS5, kein DMS/keine eingebetteten Dateien, keine Anbieterintegration, automatische Linkprüfung, Synchronisierung, Mehrbenutzer-Konfliktlösung, kein Portfolio-Dashboard, keine Product Pipeline, keine Berichtssnapshots und kein Event Sourcing eingeführt.
