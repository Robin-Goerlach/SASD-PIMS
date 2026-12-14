# Implementierungsnachweise – 0.4.0

**Sprache:** [English](EVIDENCE.md) | Deutsch

**Nachweisdatum:** 2026-08-20

**Commit der paketierten Quelle:** `43f1d26`

**Branch:** `codex/0.4.0`

**Status:** lokale automatisierte Meilensteingates und GitHub Quality bestanden; manuelle Prüfungen sind unten vermerkt

## Umgesetztes Verhalten

- lokale globale und projektbezogene Suche nach Projekten, Anforderungen, Blockern und externen Referenzen;
- serverseitige Filterung über begrenzte Lesemodelle, stabile Sortierung, Typ- und Projektfilter, kontrollierte Anforderungs-/Referenzfilter und sichtbarer Hinweis auf weitere Ergebnisse;
- kombinierbare Projektfilter für Aktivität, Phase, Review-Aktualität, Typ, Bereich und Tags mit gut sichtbarer Rücksetzfunktion;
- Projektrückverfolgbarkeit, ausschließlich aus vorhandenen Beziehungen von Project, Requirement, AcceptanceCriterion, VerificationReference, SourceReference, ExternalReference und Blocker abgeleitet;
- direkte Navigation von Such- und Rückverfolgbarkeitsergebnissen zum passenden nativen WinForms-Arbeitsbereich;
- selektive, nur ergänzbare ChangeEvents für die freigegebene Positivliste von Project, Requirement, Blocker und ExternalReference, ohne Event Sourcing oder sensible Volltextwerte;
- atomarer, deterministischer vollständiger JSON-Austauschexport mit `formatId` `sasd-pims-exchange` und `formatVersion` `1.0`;
- versioniertes JSON-Schema unter `docs/exchange/sasd-pims-exchange-1.0.schema.json`;
- deterministischer Markdown-Projektsteckbriefexport;
- lokale absolute Datei-/Verzeichnisreferenzen bleiben unverändert und werden ausdrücklich als rechnerlokal gekennzeichnet;
- kein Import, Merge-Framework, Anforderungsbeziehungen, generischer Beziehungsmechanismus, externer Suchdienst, FTS5, eingebettete Dateien, Anbieterintegration, Synchronisierung oder Berichtsarchiv.

## Nachweise zu Datenbank, Migration und Wiederherstellung

Aktuelles Schema: `202608200004_SearchTraceabilityAndExchange`.

Die additive Migration erstellt ausschließlich `ChangeEvents` und gezielte Such-/Auditindizes. Sie erstellt keine Suchergebnis-, Rückverfolgbarkeits-, Export- oder FTS-Tabelle. Der Migrationstest stellt die exakte physische 0.3-Ausgangslage einschließlich des Migrationshistorieneintrags und repräsentativer Projekt-, Anforderungs- und Referenzdaten her, aktualisiert sie über den produktiven `DatabaseMigrator`, prüft die Datenerhaltung und öffnet die aktualisierte Datenbank erneut über neu erzeugte Dienste.

Tests mit echtem SQLite für Migration, Wiederöffnen, Sicherung vor der Migration, Manifest-/Prüfsummen-/Schema-/Integritätsvalidierung, gestufte Wiederherstellung, Rollback und Wiederherstellungsfehlerpfade wurden bestanden. Integrationsprüfungen für Suche, Rückverfolgbarkeit und Austausch verwenden ebenfalls echte isolierte SQLite-Dateien statt EF Core InMemory.

## Automatisiertes Release-Gate

`scripts/build-0.4.0.ps1` wurde vom paketierten Quellcommit `43f1d26` ausgeführt:

- Clean und Restore: bestanden;
- Release-Build: bestanden mit 0 Warnungen und 0 Fehlern;
- Tests: 126 bestanden, 0 fehlgeschlagen, 0 übersprungen;
  - Domain: 47;
  - Application: 30;
  - Integration/Migration/Wiederherstellung/Performance mit echtem SQLite: 34;
  - Architektur: 6;
  - WinForms-Baseline: 9;
- Architekturabhängigkeiten und WinForms-`DbContext`-Verantwortungsregeln: bestanden;
- verwundbare Pakete einschließlich transitiver Abhängigkeiten: für alle neun Projekte keine gemeldet;
- eigenständiger `win-x64`-Restore und Publish: bestanden;
- Paketprüfung: keine Datenbank-, Protokoll-, Backup-, `.env`-, Token- oder Geheimnisdatei gefunden;
- `git diff --check`: bestanden.

## Suchperformance-Baseline

Die eingecheckte reproduzierbare xUnit-Baseline befüllt und durchsucht eine isolierte echte SQLite-Datenbank.

- Umgebung: Microsoft Windows NT 10.0.26200.0, 8 logische CPUs, .NET 10.0.11, x64;
- Datenbestand: 500 Projekte, 10.000 Anforderungen, 20.000 externe Referenzen, 2.000 Blocker und 10.000 ChangeEvents;
- Operationen: 20 repräsentative globale/projektbezogene Suchen und kombinierte Filter nach Aufwärmen;
- Befüllung: 6.637,1 ms;
- Minimum: 8,5 ms;
- Median: 36,8 ms;
- P95: 90,0 ms;
- Maximum: 110,8 ms;
- Ziel: P95 unter 2.000 ms – bestanden.

Die Implementierung bleibt daher bei parametrisierten EF-Core-/SQLite-Teilzeichenfolgenabfragen und gezielten Indizes. Für FTS5 gibt es keine messtechnische Rechtfertigung. Das ChangeEvent-Volumen ist bewusst unabhängig von den durchsuchten Entitäten; der Testdatenbestand bildet die additive Auditstruktur ab und kann in Richtung 100.000 Ereignisse vergrößert werden, ohne die Suchlast zu ändern.

## Austausch- und Sicherheitsnachweise

Tests verifizieren stabile Beziehungs-IDs, kanonische sprachneutrale kontrollierte Werte, deterministische Reihenfolge der Sammlungen, Format-ID/-Version, Parsing des JSON-Schemas und repräsentative Schemakonformität, Kennzeichen lokaler Referenzen, unveränderte lokale Ziele, Markdown-Determinismus, atomaren Ersatz und Bereinigung bei Fehlern. Exporte lesen oder betten referenzierte lokale Dateien nicht ein. ChangeEvent-Tests prüfen die Erzeugung gemäß Positivliste und stellen sicher, dass Beschreibungen, Begründungen und vollständige Referenzziele nicht in alte/neue Auditwerte gelangen.

## Release-Artefakt

- `artifacts/release/0.4.0/SASD-PIMS-0.4.0-win-x64.zip`;
- Größe: 53.300.432 Bytes;
- SHA-256: `C156C77ED8F0736E85A92357F60C43C5E35480B88435E46F3488687AF367F644`;
- eigenständiges `win-x64`; Manifest, Schemakennung und Prüfsumme wurden erzeugt und unabhängig erneut geprüft.

## Windows- und UI-Nachweise

Automatisierte WinForms-Prüfungen decken den Menüzugang zur globalen Suche und Rückverfolgbarkeit, Strg+F, F1/Hilfe und Glossartext, zugängliche Namen/Beschreibungen, Tastaturbedienung, native Layouts mit vollständig enthaltenen Steuerelementen sowie die vorhandene simulierte Skalierungsbaseline von 100 %, 125 %, 150 % und 200 % ab. Release-Publish und Paketierung wurden unter Windows x64 abgeschlossen.

Ein sichtbarer Durchlauf von Start/Speichern/Navigation/Schließen des paketierten Programms wurde nicht automatisiert, da die Anwendung den echten Windows-Known-Folder-Datenbankpfad ermittelt; ein Start unter der Build-Identität könnte vorhandene Benutzerdaten gefährden. Physische DPI-Prüfung mit mehreren Monitoren (Per-Monitor V2), Interaktion mit dem Speicherdialog, Screenreader-Verhalten und visuelle Fokusreihenfolge bleiben explizite manuelle Abnahmeprüfungen.

## GitHub Quality

GitHub Quality wurde für den gepushten Implementierungs-/Nachweiscommit `e89838f` bestanden:

- Workflow: `Quality`;
- Lauf: `32384961184`;
- Ergebnis: `success`;
- URL: <https://github.com/Robin-Goerlach/SASD-PIMS/actions/runs/32384961184>.

## Abhängigkeiten, Einschränkungen und technische Schulden

- Keine neue direkte NuGet-Abhängigkeit wurde ergänzt.
- Die globale Suche führt je ausgewähltem Objekttyp eine begrenzte serverseitige Abfrage aus und führt nur diese Projektionen für die endgültige typübergreifende Sortierung zusammen; sie lädt keine vollständigen Domänensammlungen. Ein SQL-Union oder FTS bleibt nicht gerechtfertigt, solange die gemessene Baseline deutlich innerhalb des Ziels liegt.
- Die Suche liefert höchstens 200 Ergebnisse in der UI (harte Anwendungsgrenze 500) und weist klar auf weitere Treffer hin; interaktives Blättern wird zurückgestellt, bis gemessene Nutzung es erfordert.
- Der Benchmark enthält 10.000 statt 100.000 ChangeEvents, weil Auditzeilen in 0.4.0 keine Sucheingaben sind; ein größerer reiner Audit-Dauertest bleibt eine zukünftige Skalierungsprüfung und keine verdeckte Aufweichung des gemessenen Suchziels.
- JSON-Import, Vorschau, Zusammenführung und Konfliktannahme bleiben ausdrücklich außerhalb von 0.4.0 geplant.
- Es ist kein bekannter Fehler in Bezug auf Datenverlust, Wiederherstellung, Sicherheit, Performanceziel oder Architektur offen.

0.5.0 wurde nicht begonnen. Es wurde kein Merge, kein `v0.4.0`-Tag und kein GitHub Release erstellt.
