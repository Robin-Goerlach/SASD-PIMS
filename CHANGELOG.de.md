# Änderungsprotokoll

**Sprache:** [English](CHANGELOG.md) | Deutsch

Alle wesentlichen Änderungen an SASD PIMS werden in dieser Datei dokumentiert.

Das Projekt beabsichtigt, [Semantic Versioning](https://semver.org/) zu folgen, sobald Release-Artefakte existieren. Vor 1.0 können Minor-Versionen noch bewusst Kompatibilitätsänderungen enthalten; diese müssen jedoch in Versionshinweisen und Migrationsdokumentation ausdrücklich benannt werden.

## [Unreleased]

## [0.4.0] - 2026-08-20

### Hinzugefügt
- Serverseitige lokale Suche über Projekte, Anforderungen, Blocker und externe Referenzen mit Projekt-/Typfiltern, Sortierung und begrenzten Ergebnissen.
- Projektrückverfolgbarkeitsprojektion über vorhandene Quellen-, Verifikations-, Referenz- und Blockerbeziehungen.
- Selektive, nur ergänzbare ChangeEvents mit expliziter Positivliste und maskierten sensiblen Werten.
- Öffentliches deterministisches `sasd-pims-exchange`-JSON-Format 1.0, JSON-Schema und atomares Schreiben.
- Deterministischer Markdown-Projektsteckbrief und native WinForms-Such-/Export-/Rückverfolgbarkeitsabläufe.
- Reproduzierbare Performance-Baseline mit 500 Projekten, 10.000 Anforderungen und 20.000 Referenzen.

### Geändert
- Aktuelles Datenbankschema ist `202608200004_SearchTraceabilityAndExchange`.

### Sicherheit
- Vollständige Referenzziele und sensible Freitexte werden von alten/neuen Auditwerten ausgeschlossen; lokale Exportziele werden als rechnerlokal markiert und niemals gelesen oder eingebettet.

## [0.3.0] - 2026-08-20

### Hinzugefügt
- Projektgebundene Anforderungen mit unveränderlichen projektlokalen Schlüsseln, kontrollierter Priorität, Entscheidungsstatus und Quelle.
- Persistent geordnete Abnahmekriterien mit optionalen Verifikationsreferenzen.
- Projekt- und Anforderungsreferenzen mit kontrollierten semantischen Typen und Regeln zur Zugehörigkeit zum selben Projekt.
- Zentrale HTTPS-/lokale-/GitHub-Zielvalidierung, Zurückweisung von Geheimnissen in Zielzeichenfolgen und sicheres Öffnen durch das Betriebssystem.
- Nativer deutscher Arbeitsbereich für Anforderungen/Referenzen, Menüeintrag, F1-Glossar und Barrierefreiheitsmetadaten.
- Additive Migration mit echtem SQLite vom veröffentlichten 0.2-Schema.

### Geändert
- Aktuelles Datenbankschema ist `202608200003_RequirementsAndTypedReferences`.

### Sicherheit
- Referenzziele werden je Typ anhand einer Positivliste zugelassen und vor dem Öffnen erneut validiert; PIMS führt keine Netzwerkprüfung durch.

## [0.2.0] - 2026-08-20

### Hinzugefügt
- Unabhängige kontrollierte Projektphase und Aktivitätszustand.
- Abgeleitete Review-Aktualität, 14-Tage-Zielterminanzeige und konkrete Gründe für Handlungsbedarf.
- Erstellen und Lösen von Projektblockern mit beibehaltener Lösungshistorie.
- Deutscher Steuerungsarbeitsbereich, Handlungsbedarfsfilter und lokales F1-Glossar.
- Additive SQLite-Migration vom akzeptierten 0.1-Schema.

### Geändert
- Aktuelles Datenbankschema ist `202608200002_ProjectSteering`.

### Sicherheit
- Sicherung vor Migration, gestufte Wiederherstellung und Integritätsprüfung decken das erweiterte Schema ab.

## [0.1.0] - 2026-08-20

### Hinzugefügt
- Praktischer deutscher Master-Detail-Projektkatalog mit Anlegen, Anzeigen, Bearbeiten, Suche und Auswahl.
- Ziel, Nutzen, Projekttyp-/Bereichscodes, Verantwortung und normalisierte Tags.
- Reversible Archivierung/Reaktivierung ohne reguläre endgültige Löschoperation.
- Optimistische Revisionskonflikterkennung bei Projektaktualisierungen.
- Additive SQLite-Migration vom akzeptierten 0.0.1-Schema mit verifizierter Sicherung vor Migration.
- Vollständiges Projektdaten-JSON-Exportschema `1.1-internal`.

### Geändert
- Eigenständiges `win-x64`-ZIP ist das lokale Standardpaket.
- Aktuelles Datenbankschema ist `202608200001_ProjectCatalog`.

### Sicherheit
- Migration, Backup und Wiederherstellung erhalten Prüfungen von Prüfsumme, Schema, Integrität und Rollback.

## [0.0.1-internal] - 2026-08-19

Interner Architekturnachweis; kein unterstütztes Produktionsrelease.

### Hinzugefügt
- Minimale Projekterstellung, Validierung, SQLite-Persistenz und erneutes Laden.
- Nativer WinForms-Projekteditor mit Tastatur-/Barrierefreiheitsmetadaten und Per-Monitor-V2-DPI-Modus.
- Strukturierte lokale JSON-Lines-Diagnostik mit sicherer Fehlerkorrelation.
- Versionierter JSON-Projektexport.
- Verifizierte SQLite-Sicherungspakete und gestufte Wiederherstellung mit Rollback-Schutz.
- Domänen-, Anwendungs-, Integrations-, Wiederherstellungs- und Architekturtests.
- Windows-Build-/Testworkflow und reproduzierbares `win-x64`-Paketierungsskript.

### Geändert
- Eigenständiges `win-x64`-ZIP anhand gemessener Nachweise als Standardpaket für `0.1.0` auswählen.

### Behoben

### Sicherheit
- Fehler bei Backup-Prüfsumme, Format, Schema und SQLite-Integrität vor dem Ersetzen aktiver Daten zurückweisen.
