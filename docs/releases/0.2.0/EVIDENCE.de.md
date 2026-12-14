# Implementierungsnachweise — 0.2.0

**Sprache:** [English](EVIDENCE.md) | Deutsch

**Nachweisdatum:** 2026-08-20

**Release-Quellcommit:** `9090d50`

**Branch:** `codex/0.2.0`

**Status:** Automatisierte Meilensteingates bestanden; manuelle Sicht- und Dauerprüfungen unten vermerkt

## Umgesetztes Verhalten

- kontrollierte Projektphase und Aktivitätszustand bleiben unabhängig voneinander und vom Archiv;
- Review-Fakten werden persistiert, während Aktualität aus kontrollierter UTC-Zeit abgeleitet wird;
- optionale Zieltermine verwenden die feste 14-Kalendertage-Grenze und neutrale Darstellung bei Abschluss/Abbruch;
- NeedsAttention zeigt Gründe für überfällige Reviews, offene Blocker und überschrittene Zieltermine;
- Blocker können ergänzt, geprüft und bedingt gelöst werden, wobei die Lösungshistorie erhalten bleibt;
- deutsche Katalogindikatoren, Handlungsbedarfsfilter, Steuerungsarbeitsbereich und lokales F1-Glossar;
- keine Anforderungs-, typisierte Referenz- oder spätere Meilensteinfunktion eingeführt.

## Datenbank-, Migrations- und Recovery-Nachweise

Aktuelles Schema: `202608200002_ProjectSteering`.

Die additive Migration bewahrt die akzeptierten 0.1-Daten `Projects` und `ProjectTags`, ergänzt konservative Standardwerte `Idea`/`NotStarted` und nullable Review-/Zieldatumsfakten, erstellt dann `ProjectBlockers`. Der echte SQLite-Evolutionstest rekonstruiert das exakte physische 0.1-Schema und die Migrationshistorie, fügt ein vorhandenes Projekt ein, erstellt ein verifiziertes Prä-Migrationsbackup, migriert, verifiziert alte Daten, ergänzt 0.2-Daten, rekonstruiert Dienste und verifiziert das erneut geöffnete Ergebnis. Blockerauflösung verwendet ein bedingtes Datenbankupdate, damit zwei Bearbeiter erhaltene Lösungsnachweise nicht stillschweigend ersetzen können.

Die Recovery-Suite wurde für Schema `202608200002_ProjectSteering` bestanden, einschließlich Manifest-/Prüfsummen-/Schemakompatibilität, SQLite-Integrität, gestufter Übernahme, Rollback und negativer Ersetzungspfade.

## Automatisiertes Release-Gate

`scripts/build-0.2.0.ps1` wurde von `9090d50` aus abgeschlossen:

- Clean und Restore: bestanden;
- Release-Build: bestanden mit 0 Warnungen und 0 Fehlern;
- Tests: 86 bestanden, 0 fehlgeschlagen, 0 übersprungen;
  - Domain: 41;
  - Application: 12;
  - Integration/Export/Migration/Recovery: 20;
  - Architektur: 6;
  - WinForms-Baseline: 7;
- verwundbare Pakete: keine für alle neun Projekte einschließlich transitiver Abhängigkeiten gemeldet;
- Paketprüfung: keine Datenbank, kein Protokoll, kein Backup, keine `.env`-, Token- oder Geheimnisdatei gefunden.

Architekturtests erhalten Projektreferenzrichtung, Zyklenvermeidung, Domain-Isolation und Verbot regulärer WinForms-`DbContext`-Verantwortung.

## Release-Artefakt

- `artifacts/release/0.2.0/SASD-PIMS-0.2.0-win-x64.zip`;
- Größe: 53.185.986 Byte;
- SHA-256: `DBD2251391E5D20E3922682539F6B9D28068EFAF5293E0E27237EA402261F40B`;
- Self-contained-`win-x64`; Prüfsumme vom Build-Skript erzeugt und unabhängig erneut eingelesen.

## Windows-Smoke-Nachweise

Die paketierte EXE startete gegen ein isoliertes synthetisches `LOCALAPPDATA`, erreichte Input-Idle und meldete einen reaktionsfähigen Fensterprozess. `CloseMainWindow` schloss das versteckte Smoke-Fenster nicht innerhalb von zehn Sekunden, daher wurde dieser synthetische Prozess ausdrücklich beendet. Reguläres sichtbares Beenden über Datei/Fenster schließen bleibt eine manuelle Release-Prüfung; auf Produktivbenutzerdaten wurde nicht zugegriffen.

Automatisierte UI-Prüfungen decken Tastatursteuerung, barrierefreie Namen, deutsche Validierungs-/Hilfesemantik und vollständig enthaltene Layouts bei simulierten Skalierungen von 100 %, 125 %, 150 % und 200 % ab. Sichtprüfungen auf physischen Monitoren, ein vollständiger manueller Durchlauf Anlegen/Steuern/Review/Blocker/Archivieren/Wiederherstellen und der Dauertest bleiben manuell.

## Abhängigkeiten und Entscheidungen

Keine neue direkte NuGet-Abhängigkeit ergänzt. Review-Aktualität, Terminanzeige und Handlungsbedarf werden weiterhin abgeleitet statt persistiert. Katalogfilterung bleibt für den frühen lokalen Katalog im Arbeitsspeicher. Die Sortierung der SQLite-Blockerhistorie erfolgt nach dem Laden des kleinen projektspezifischen Ergebnisses, weil SQLite `DateTimeOffset`-Sortierung nicht übersetzt. Kein Caching, keine Seitennavigation und kein generisches Workflow-Framework eingeführt.

Der JSON-Export bleibt Schema `1.1-internal`; die Ergänzung von 0.2-Feldern ohne gesondert freigegebene Austauschformatrevision würde eine undokumentierte Kompatibilitätsänderung erzeugen.

## Bekannte Einschränkungen und technische Schulden

- Physische Mehrmonitor-DPI-Prüfung, vollständiger manueller Ablauf und Dauertest sind nicht automatisiert.
- Die Smoke-Testumgebung mit verstecktem Fenster kann normales sichtbares Beenden nicht belegen; Reaktionsfähigkeit beim Start ist belegt.
- Katalogfilterung im Arbeitsspeicher und clientseitige Blockerhistoriensortierung sollten vor Optimierung durch serverseitige Abfragen/Seitennavigation gemessen werden.
- UI-Texte können nach `.resx` verschoben werden, wenn Lokalisierung eingeplant wird; für deutsches 0.2 ist das nicht erforderlich.
- Kein bekannter Datenverlust-, Recovery-, Sicherheits- oder Architekturfehler bleibt offen.

Vor 0.3.0 die Semantik für typisierte Referenzen und Anforderungen dieses Meilensteins freigeben. Das 0.2-Blockermodell nicht zu Aufgaben ausbauen oder die 0.3-Implementierung vor ausdrücklicher Abnahme beginnen.
