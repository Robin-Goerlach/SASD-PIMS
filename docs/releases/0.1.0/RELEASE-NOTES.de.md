# SASD PIMS 0.1.0 – Versionshinweise

**Sprache:** [English](RELEASE-NOTES.md) | Deutsch

`0.1.0` ist die erste praktisch nutzbare lokale Projektkatalog-Version für Windows 11 x64.

Verfügbare Funktionen:

- Projektstammdaten anlegen, auflisten, auswählen, anzeigen und bearbeiten;
- stabile Projektschlüssel und explizite Behandlung von Revisionskonflikten;
- Suche nach Schlüssel oder Name;
- Typ-/Bereichscodes und Tags ohne ein unbewiesenes festes Vokabular;
- reversible Archivierung/Reaktivierung; kein endgültiges Löschen von Projekten;
- erneutes Öffnen persistierter SQLite-Daten und additive Migration von `0.0.1-internal`;
- versionierter JSON-Export;
- verifiziertes Backup und gestufte Wiederherstellung mit Rollback-Schutz;
- native deutsche WinForms-Oberfläche mit Baseline für Tastaturbedienung, Barrierefreiheit und DPI-Skalierung.

Nicht enthalten: Status/Reviews/Blocker, Anforderungen, Risiken, Entscheidungen, Meilensteine, Releases,
Produkte, Dashboards, Cloud-Synchronisierung, Plugins oder ein Installationsprogramm.

Bekannte Einschränkungen:

- Projekttyp/-bereich sind validierte technische Codes; die kontrollierte Referenzdatenverwaltung wird zurückgestellt;
- Tags können eingegeben und angezeigt werden; eigene Katalogfilter für Tags/Typ/Bereich sind in der Application-Schicht verfügbar, die erste UI bietet jedoch nur die praktischen Schlüssel-/Namens- und Archivfilter;
- visuelle DPI-Prüfungen auf mehreren physischen Monitoren und ein vierstündiger Dauertest bleiben manuelle Abnahmegates.
