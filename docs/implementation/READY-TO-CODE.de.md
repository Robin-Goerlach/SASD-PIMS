# SASD PIMS – Ready-to-Code-Bewertung

**Sprache:** [English](READY-TO-CODE.md) | Deutsch

**Entscheidung:** `READY TO CODE` nach dem Commit dieses Baseline-Änderungssatzes.  
**Umfang:** Beginn von `0.0.1-internal — Vertical Slice`.

## Warum

Das Projekt verfügt über:

- funktionale Anforderungen;
- technische Spezifikation;
- freigegebene Architektur v1.0;
- stufenweise Roadmap;
- Repository-Governance;
- implementierungsnahe Datenbank-/UI-/Testspezifikationen;
- expliziten Umfang des vertikalen Schnitts.

Die verbleibenden Unsicherheiten lassen sich nun besser durch Code und Nachweise reduzieren als durch weitere allgemeine Planung.

## Durch diese Baseline geklärt

- README-Lizenzformulierung an tatsächliche Apache-2.0-Repository-Lizenz angeglichen;
- unterstützte Plattform auf Windows 11 x64 abgestimmt;
- `.gitattributes` hinzugefügt;
- funktionale/technische/Architektur-Quelldokumente unter Versionskontrolle gestellt;
- formale Implementierungsbaseline erstellt;
- Abweichung der Performance-Referenz zwischen Lastenheft und Pflichtenheft dokumentiert;
- Datenbankentwurf für P1 definiert;
- UI-Verhalten für P1 definiert;
- P1-Test-/Abnahmesuite definiert;
- Publish-Modellwahl als expliziten PoC-Vergleich statt als Annahme definiert.

## Offen, aber nicht blockierend

- exakte endgültige Projektschlüsselgrammatik;
- konkreter Dateilogging-Anbieter;
- Framework-abhängige gegenüber eigenständiger Standardbereitstellung für 0.1;
- vollständige 0.1-Lebenszyklus-/Archivierungssemantik;
- endgültig initialisierte Projekttyp-/Bereichswerte.

Für jeden Punkt gibt es in `docs/baseline/BASELINE.md` einen spätesten Entscheidungszeitpunkt.

## Gate für Implementierungsbeginn

Vor dem ersten `feat(...)`-Commit:

- [ ] dieser Änderungssatz ist eingecheckt;
- [ ] GitHub-Meilenstein `0.0.1-internal — Vertical Slice` existiert;
- [ ] relevante initiale Implementierungsissues wurden erstellt oder anderweitig erfasst;
- [ ] sauberer `git status`;
- [ ] kein ungeklärter Lizenz-/Plattformwiderspruch.

Danach ist kein weiteres allgemeines Dokument vor der Implementierung erforderlich.

## Erster empfohlener Implementierungscommit

```text
chore(solution): scaffold .NET 10 solution structure
```

Anschließend [`VERTICAL-SLICE-0.0.1.de.md`](VERTICAL-SLICE-0.0.1.de.md) folgen.
