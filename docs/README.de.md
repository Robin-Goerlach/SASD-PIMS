# SASD PIMS – Dokumentation

**Sprache:** [English](README.md) | Deutsch

## Offene Änderungsanträge

- CR-2026-12-14 / [#5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5): [Lastenheft-Nachtrag](requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md), [Pflichtenheft-Nachtrag und Zuordnung der Abnahmekriterien](specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md), [Architekturnachtrag / ADR-Kandidaten](architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.de.md). Vorgeschlagener Umfang, keine akzeptierte Implementierungsbaseline. Die vorhandenen Dokumentversionen bleiben unverändert.

Dieses Verzeichnis enthält die versionsverwalteten Quellen, die für die Implementierung maßgeblich sind.

## Quellenhierarchie

1. `requirements/` – funktionale Anforderungen / Lastenheft.
2. `specification/` – technische Spezifikation / Pflichtenheft.
3. `architecture/` – freigegebene Softwarearchitektur und ADR-bezogene Register.
4. [`baseline/BASELINE.de.md`](baseline/BASELINE.de.md) – Implementierungsfreigabe und Regeln zur Auflösung von Widersprüchen.
5. `database/`, `ui/`, `testing/` – implementierungsnahe Spezifikationen.
6. `implementation/` – Umfang des vertikalen Schnitts, Ready-to-Code-Status und initialer Umsetzungsplan.
7. `planning/roadmap-v0.1/` und [ROADMAP.de.md](ROADMAP.de.md) – stufenweise Auslieferungsplanung.

Bei Widersprüchen zwischen Dokumenten gilt:

- Das Lastenheft ist für die funktionale Zielsetzung und Priorität maßgeblich.
- Das Pflichtenheft bestimmt die technische Auslegung, sofern diese dem Lastenheft nicht widerspricht.
- Die Architekturbaseline bestimmt Systemgrenzen sowie Abhängigkeits- und Qualitätsregeln.
- [`baseline/BASELINE.de.md`](baseline/BASELINE.de.md) dokumentiert explizite Abstimmungen und Implementierungsfreigaben.
- Code setzt ein maßgebliches Dokument nicht stillschweigend außer Kraft: Ein Widerspruch ist ein Fehler oder erfordert eine explizite Änderung bzw. einen ADR.

## Bearbeitungsregeln

- Bearbeitbare Markdown- und Diagrammquellen in Git aufbewahren.
- Generierte PDF-/DOCX-Kopien nicht allein deshalb einchecken, weil sie existieren.
- Freigegebene Quelldokumente nicht stillschweigend umschreiben. Nachträge, Korrekturen oder ablösende Versionen dokumentieren.
- Architekturabnahme und Implementierungsnachweise sind getrennte Zustände.
- Bei Änderungen an Anforderungen, Schemata, Formaten oder Architekturentscheidungen die Rückverfolgbarkeit aktualisieren.

## Sprach- und Übersetzungsrichtlinie

- Englisch ist die Standardsprache der Dokumentation: `NAME.md`. Die deutsche Fassung liegt unmittelbar daneben als `NAME.de.md`, mit demselben Basisnamen im selben Verzeichnis.
- Beide Fassungen müssen direkt unter der Überschrift aufeinander verweisen. Links zu anderen Dokumenten sollen nach Möglichkeit zur jeweiligen Sprachfassung führen.
- Beide Fassungen sind im selben Änderungsvorgang synchron zu halten. Eine Übersetzung ist keine neue Anforderung, Architekturentscheidung, Abnahme oder Release-Freigabe.
- Anforderungs- und ADR-Kennungen, Versionen, Befehle, Code, Pfade, Datenformate und tatsächliche UI-Beschriftungen unverändert lassen. Erläuternde Texte und gegebenenfalls Diagrammbeschriftungen ohne Änderung der technischen Bedeutung übersetzen.
- Historische Nachweise und bestehende Dateipfade erhalten. Bei der Übersetzung eines freigegebenen Originals bleiben Freigabe und Herkunft unverändert; Abweichungen sind ausdrücklich anhand dieses Originals zu prüfen.
- Vor dem Merge einer Dokumentationsänderung beide Fassungen auf Vollständigkeit, einheitliche Terminologie, gültige relative Links und Überschriftenanker prüfen. Eine Zusammenfassung darf eine vollständige Übersetzung nicht stillschweigend ersetzen.

Die Sprachmigration ist erst abgeschlossen, wenn alle ursprünglichen Markdown-Dokumente in geprüfter englischer und deutscher Fassung vorliegen. Offene Arbeiten sind in [Entwurfs-PR #7](https://github.com/Robin-Goerlach/SASD-PIMS/pull/7) dokumentiert.
