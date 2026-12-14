# Implementierungsnachweise — 0.1.0

**Sprache:** [English](EVIDENCE.md) | Deutsch

**Nachweisdatum:** 2026-08-20  
**Release-Quellcommit:** `f6f92c9`  
**Branch:** `codex/0.1.0`  
**Status:** Automatisierte Meilensteingates bestanden; manuelle Sichtprüfungen unten vermerkt

## Umgesetztes Verhalten

- deutscher Master-Detail-Projektkatalog mit Liste, Auswahl, Schlüssel-/Namenssuche und Archivanzeige;
- vollständige 0.1-Projektstammdaten anlegen, anzeigen und bearbeiten;
- unveränderlicher normalisierter Projektschlüssel und stabile GUID-Identität;
- Ziel, Nutzen, Typ-/Bereichscodes, Verantwortung und normalisierte Tags;
- explizite ganzzahlige Revisionskonflikterkennung; veraltete Schreibvorgänge überschreiben keine neueren Daten;
- reversible Archivierung/Reaktivierung ohne regulären Hard-Delete-Befehl;
- persistentes Wiederöffnen von SQLite, versionierter JSON-Export und verifiziertes Backup/gestufte Wiederherstellung.

## Datenbank- und Migrationsnachweise

Aktuelles Schema: `202608200001_ProjectCatalog`.

Die additive Migration erhält die Tabelle `Projects`, ergänzt nullable bzw. mit Standardwerten versehene Stammdatenspalten sowie die normalisierte Relation `ProjectTags`. Der automatisierte Evolutionstest rekonstruiert das akzeptierte Schema `202608190001_InitialProject`, fügt ein vorhandenes Projekt ein, erstellt ein verifiziertes Prä-Migrationsbackup, migriert, verifiziert das alte Projekt, ergänzt neue 0.1-Daten, rekonstruiert den vollständigen Persistenzstack und verifiziert beide Datensätze nach erneutem Öffnen. Keine Neuerstellung der Datenbank als Migrationsverhalten.

Recovery-Tests laufen gegen das neue Schema und erhalten Prüfsummen-, Manifest-, Kompatibilitäts- und SQLite-Integritätsprüfungen, gestufte Übernahme und Rollback-Schutz einschließlich negativer Ersetzungspfade.

## Automatisiertes Release-Gate

`scripts/build-0.1.0.ps1` wurde von `f6f92c9` aus abgeschlossen:

```powershell
dotnet clean Sasd.Pims.slnx -c Release
dotnet restore Sasd.Pims.slnx
dotnet build Sasd.Pims.slnx -c Release --no-restore
dotnet test Sasd.Pims.slnx -c Release --no-build
dotnet package list --vulnerable --include-transitive
dotnet publish src/Sasd.Pims.WinForms/Sasd.Pims.WinForms.csproj -c Release -r win-x64 --self-contained true
```

Ergebnisse:

- Clean/Restore: bestanden;
- Release-Build: bestanden mit 0 Warnungen und 0 Fehlern;
- Tests: 61 bestanden, 0 fehlgeschlagen, 0 übersprungen;
  - Domain: 22;
  - Application: 9;
  - Integration/Export/Recovery: 18;
  - Architektur: 6;
  - WinForms-Baseline: 6;
- verwundbare Pakete: für alle neun Projekte und deren transitive Abhängigkeiten keine gemeldet;
- Paketprüfung: keine Datenbank, kein Protokoll, kein Backup, keine `.env`-, Token- oder Geheimnisdatei gefunden.

Die Architektursuite erzwingt weiterhin die Richtung der Produktivprojektreferenzen, Zyklenfreiheit,
Isolation der Domain von WinForms/EF Core/Infrastructure und das Fehlen konkreter `DbContext`-Verantwortung im normalen WinForms-Code.

## Release-Artefakt

- `artifacts/release/0.1.0/SASD-PIMS-0.1.0-win-x64.zip`
- Größe: 53.153.544 Byte;
- SHA-256: `1D5E76958463D4755C82341F2012D6382AA631FB4B0BDF219605D710A1DA4517`;
- Prüfsumme vom Release-Skript erzeugt und unabhängig erneut eingelesen;
- Veröffentlichungsmodell: Self-contained-`win-x64`-ZIP.

## Windows-Smoke-Nachweise

Die paketierte EXE startete als reaktionsfähiger Windows-Prozess. Das strukturierte Produktionsprotokoll erfasste `ApplicationStarted` für das Paket, anschließend wurde der Smoke-Prozess kontrolliert beendet. Automatisierte UI-Tests decken Tastaturreihenfolge, deutsche Textvalidierung, barrierefreie Namen und vollständig enthaltene Layouts bei simulierten DPI-Skalierungen von 100 %, 125 %, 150 % und 200 % ab.

In dieser Umgebung nicht automatisiert: Sichtprüfung des Live-Fensters auf physischen Monitoren mit 125/150/200 %, vollständiger manueller Durchlauf Anlegen/Bearbeiten/Archivieren/Wiederherstellen und vierstündiger Dauertest.

## Abhängigkeiten und kleinere Entscheidungen

Keine neue direkte NuGet-Abhängigkeit ergänzt. Der Paket-/Lizenzbestand aus 0.0.1 bleibt unverändert.

- Archivierung ist ein separates reversibles Flag; Phase/Pause/Abbruch verbleiben im Statusumfang 0.2.
- Typ und Bereich verwenden optionale sprachneutrale validierte Codes ohne unbelegten initialen Wortschatz.
- Tags sind eine normalisierte Relation; Referenzdatenverwaltung wird zurückgestellt.
- Katalogfilterung erfolgt für den frühen lokalen Katalog bewusst im Arbeitsspeicher. Serverseitige Abfragen oder Seitennavigation werden zurückgestellt, bis gemessene Datenmengen einen Bedarf zeigen.

## Bekannte Einschränkungen und technische Schulden

- Typ-/Bereichs-/Tag-spezifische Filter existieren in der Application-Abfrage, die erste UI bietet jedoch nur die nützlichsten Schlüssel-/Namens- und Aktiv-/Archivfilter.
- UI-Texte lassen sich zentralisieren, wurden aber noch nicht nach `.resx` verschoben; dies sollte erfolgen, sobald Lokalisierung eingeplant ist, ohne den praktischen frühen Einsatz zu verzögern.
- Kein spezieller Performance-Datenbestand ergänzt; die aktuellen einfachen lokalen Abfragen genügen dem Meilenstein und sollten vor Indexierungs-/Caching-Arbeiten gemessen werden.
- Für 0.1.0 ist kein bekannter Datenverlust-, Recovery-, Sicherheits- oder Architekturfehler offen.

Vor `0.2.0` die exakten unabhängigen Vokabulare für Lebenszyklusphase und Aktivitätszustand sowie den Umfang der Review-Aktualitäts-/Blockerinformationen festlegen. Diese Semantik nicht aus dem Archiv-Flag ableiten.
