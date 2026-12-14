# SASD PIMS 0.0.1-internal

**Sprache:** [English](RELEASE-NOTES.md) | Deutsch

Dies ist ein interner Architekturnachweis für Windows 11 x64. Es handelt sich nicht um ein unterstütztes Produktionsrelease.

## Enthalten

- ein minimales Projekt anlegen und zentral validieren;
- über EF-Core-Migrationen in echtem SQLite persistieren und erneut öffnen;
- gespeicherte Projekte in einer minimalen nativen WinForms-Oberfläche auflisten und öffnen;
- korrelierte, datensparsame JSON-Lines-Diagnostik schreiben;
- ein Projekt als versioniertes JSON exportieren;
- ein prüfsummenverifiziertes Backup-ZIP erstellen;
- ein Backup über eine Zwischenstufe validieren und sicher wiederherstellen, mit Rollback-Nachweis.

## Ausführen

Das eigenständige ZIP entpacken und `Sasd.Pims.WinForms.exe` ausführen. Eine separate .NET-Laufzeit ist nicht erforderlich.

Laufzeitdaten verbleiben außerhalb des Programmverzeichnisses:

- Datenbank: `%LOCALAPPDATA%\SASD\PIMS\data\pims.db`;
- Protokolle: `%LOCALAPPDATA%\SASD\PIMS\logs`;
- automatische Sicherungen vor Migration und für Wiederherstellungs-Rollback: `%LOCALAPPDATA%\SASD\PIMS\backups`.

Vom Benutzer gewählte Exporte und Sicherungen werden nur an den ausgewählten Pfad geschrieben.

## Migration und Wiederherstellung

Der erste Start erstellt das P1-Schema über die EF-Core-Migration `202608190001_InitialProject`. Bevor eine spätere Migration eine vorhandene Datenbank verändert, erstellt die Anwendung ein verifiziertes Backup vor der Migration. Wiederherstellungskandidaten werden in einer Zwischenstufe validiert, bevor aktive Daten geändert werden.

## Bekannte Einschränkungen

- ausschließlich der vertikale Ablauf `0.0.1-internal` ist implementiert;
- Projektbearbeitung und der umfassendere Projektkatalog gehören zu `0.1.0`;
- ZIP und ausführbare Datei sind nicht codesigniert;
- Smoke-Nachweise unter sauberer Umgebung und mehreren Windows-Konfigurationen werden weiterhin separat dokumentiert;
- kein Installer oder automatischer Updater enthalten.
