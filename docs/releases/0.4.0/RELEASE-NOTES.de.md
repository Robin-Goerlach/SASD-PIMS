# SASD PIMS 0.4.0 – Versionshinweise

**Sprache:** [English](RELEASE-NOTES.md) | Deutsch

`0.4.0` macht die gesammelten lokalen Informationen durchsuchbar, navigierbar und übertragbar.

- begrenzte serverseitige SQLite-Suche über Projekte, Anforderungen, Blocker und externe Referenzen;
- globaler und projektbezogener Kontext, Sortierung und kontrollierte Filter;
- nativer Rückverfolgbarkeitsbaum, abgeleitet aus vorhandenen Quellen-, Verifikations-, Referenz- und Blockerbeziehungen;
- selektive, nur ergänzbare Änderungsereignisse (ChangeEvents) mit Maskierung sensibler Werte;
- deterministischer, atomarer `sasd-pims-exchange`-JSON-Export 1.0 samt versioniertem JSON-Schema;
- deterministischer Markdown-Projektsteckbrief;
- additive Migration von 0.3 auf 0.4 und Performancenachweis mit realistischen synthetischen Daten.

Es gibt keinen Import, kein Merge-Framework, kein Anforderungsbeziehungsmodell, keine generische Beziehungs-/Auditplattform, keinen externen Suchdienst, kein FTS5, keine Anbieterintegration, keine eingebetteten Dateien, keine Berichtssnapshots und kein Event Sourcing.
