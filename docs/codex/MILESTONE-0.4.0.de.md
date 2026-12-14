# Codex-Meilensteinvertrag – 0.4.0

**Sprache:** [English](MILESTONE-0.4.0.md) | Deutsch

## Ziel

Gesammelte PIMS-Informationen lokal durchsuchbar, über vorhandene Rückverfolgbarkeit navigierbar, selektiv auditierbar und mittels deterministischer JSON- und Markdown-Exporte übertragbar machen.

## Verbindliche Semantik

Vor Änderungen am 0.4.0-Code `docs/implementation/DECISION-0.4.0-SEARCH-TRACEABILITY-AND-EXCHANGE.md` lesen. Die Beschränkung auf Export, Suchfelder, Beziehungsprojektion, Audit-Positivliste/-Maskierung und Austauschvertrag 1.0 sind verbindlich. Die Entscheidungen zu 0.2.0 und 0.3.0 bleiben für die vorhandene Domänensemantik verbindlich.

## Erforderlicher vertikaler Umfang

- serverseitige globale und projektbezogene Suche mit kombinierbaren Filtern, Sortierung und sichtbarer Ergebnisbegrenzung;
- native WinForms-Suche/Navigation sowie Projektrückverfolgbarkeitsbaum;
- additive Persistenz von ChangeEvents, geschrieben durch normale Use Cases;
- deterministischer atomarer vollständiger JSON-Austausch 1.0 mit versioniertem JSON-Schema;
- deterministischer Markdown-Projektsteckbrief;
- additive Migration `0.3.0 → 0.4.0` und gezielte Indizes;
- Nachweise für Upgrade/Wiederöffnen/Wiederherstellung mit echtem SQLite;
- reproduzierbare synthetische Performance-Baseline 500/10.000/20.000;
- Baseline für Menü, Strg+F, F1/Hilfe, Barrierefreiheit, Tastatur und DPI;
- reproduzierbares eigenständiges `win-x64`-ZIP und SHA-256.

## Umfangsgrenze

0.4.0 unterstützt ausschließlich Export. Keinen Import/Vorschau/Merge, keine Anforderungsbeziehungen, generische Beziehungs-/Auditplattform, kein FTS5 ohne verfehlten gemessenen Nachweis, keine externen Dienste/Anbieter, kopierten Dateien, Berichtssnapshots, kein Event Sourcing und keine 0.5.0-Funktion implementieren.

## Abschlussgrenze

Einen sauberen Branch `codex/0.4.0` pushen und GitHub Quality verifizieren. Ohne ausdrückliche Freigabe weder nach `main` mergen, `v0.4.0` erstellen, ein GitHub Release veröffentlichen noch `0.5.0` beginnen.
