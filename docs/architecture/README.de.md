# SASD PIMS – Architektur

**Sprache:** [English](README.md) | Deutsch

Die freigegebene Architekturbaseline wird in diesem Repository versioniert unter:

```text
docs/architecture/baseline-v1.0/
├── documents/
├── diagrams/
└── register/
```

Zentraler Einstiegspunkt:

[`baseline-v1.0/documents/SASD-PIMS-Software-Architecture-Document-v1.0.md`](baseline-v1.0/documents/SASD-PIMS-Software-Architecture-Document-v1.0.md)

Die Baseline enthält:

- das Architekturhauptdokument;
- Mermaid-Diagrammquellen;
- gerenderte SVG-/PNG-Diagramme;
- Register für ADRs, Qualitätsgates, Rückverfolgbarkeit, offene Entscheidungen und technische Schulden.

Die acht historischen Detailbände bleiben Teil des Architekturquellpakets außerhalb dieses schlanken Repository-Abzugs. Das Hauptdokument ist der Einstiegspunkt für die Implementierung im Repository. Wird eine Regel aus einem Detailband für den Code relevant und ist sie im Hauptdokument bzw. den Registern nicht ausreichend abgebildet, ist die entsprechende bearbeitbare Quelle zu übernehmen, statt sich auf eine ausschließlich als PDF verfügbare Kopie zu stützen.

Architekturstatus und Implementierungsstatus sind getrennt. Eine Entscheidung kann architektonisch freigegeben sein, obwohl der Implementierungsnachweis noch fehlt.

Neue übergreifende Entscheidungen sollten durch einen ADR bzw. eine Aktualisierung des zuständigen Registers dokumentiert werden, nicht durch stillschweigende Änderungen am Code.
