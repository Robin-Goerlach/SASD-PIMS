# Implementierungsnachweise — 0.3.0

**Sprache:** [English](EVIDENCE.md) | Deutsch

**Nachweisdatum:** 2026-08-20

**Release-Quellcommit:** `25259e2`

**Branch:** `codex/0.3.0`

**Status:** Automatisierte Meilensteingates und GitHub Quality bestanden; manuelle Prüfungen unten vermerkt

## Umgesetztes Verhalten

- Anforderungen gehören genau einem Projekt und erhalten unveränderliche projektspezifische Schlüssel (`REQ-001`, …);
- kontrollierte Vokabulare für Priority, DecisionStatus und SourceType mit unabhängiger Semantik;
- neue Anforderungen beginnen als Proposed; Deferred und Rejected behalten eine verpflichtende Begründung;
- persistent geordnete Abnahmekriterien einschließlich optionaler Verifikationsreferenzen und mindestens einem Kriterium für Must-Anforderungen;
- Projekt- und Anforderungsreferenzen verwenden die elf kontrollierten Typen und die explizite Zugehörigkeit über `ProjectId` plus optionale `RequirementId`;
- zentrale Same-Project-Prüfungen für Zugehörigkeit, Quellen- und Verifikationsreferenzen;
- zentrale Ziel- und Prüfung offensichtlicher Geheimnisse, erneute Validierung vor Öffnen, ausschließlich HTTPS-Webziele und typisierte GitHub-URL-Validierung;
- fehlende lokale und ungültige Ziele liefern verständliche Fehler ohne Löschen von Referenzdaten;
- native deutsche WinForms-Arbeitsbereiche für Anforderungen und Referenzen mit Menü/primärer Navigation, F1-Glossar, Tooltips, Tastaturzugang und Barrierefreiheitsmetadaten;
- kein endgültiges Löschen von Anforderungen und keine Aufgaben-, Workflow-, Anbieter-API-, automatische Linkprüf-, Dokumentenmanagement- oder 0.4.0-Funktion.

## Datenbank-, Migrations- und Recovery-Nachweise

Aktuelles Schema: `202608200003_RequirementsAndTypedReferences`.

Die additive EF-Core-Migration erstellt `Requirements`, `AcceptanceCriteria` und `ExternalReferences`, deren Fremdschlüssel und Lookup-Indizes sowie die maßgebliche Eindeutigkeitsbedingung auf `(ProjectId, Key)`. Sie erstellt die akzeptierten 0.2-Tabellen nicht neu und transformiert sie nicht destruktiv. Der echte SQLite-Migrationstest rekonstruiert das physische 0.2-Schema und die Historie, fügt vorhandene Projekt-, Steuerungs- und Blockerfakten ein, migriert nach 0.3, verifiziert deren Erhaltung, speichert Anforderungs-/Referenzfakten und öffnet sie über neue Dienstinstanzen erneut.

Die Persistenzsuite prüft außerdem Vergabe und Stabilität der Anforderungsschlüssel, Kriterienreihenfolge/Roundtrip, Same-Project-Regeln, veraltete Schreibkonflikte und fehlende lokale Ziele ohne Datenverlust. Die Recovery-Suite wurde mit neuem Schema für Backup, Prüfsummen-/Schema-/Integritätsvalidierung, gestufte Wiederherstellung, Rollback und negative Ersetzungspfade bestanden. Prä-Migrationsbackup-Verhalten bleibt Teil von `DatabaseMigrator`.

## Automatisiertes Release-Gate

Clean/Restore/Build/Publish/Package von `scripts/build-0.3.0.ps1` wurden von `25259e2` aus abgeschlossen.
Weil die Agent-Sandbox synthetisches `File.Replace` der direkten Testprogramme und verschachtelten NuGet-Netzwerkzugriff blockiert, verwendete derselbe Release-Lauf `-SkipTests -SkipVulnerabilityCheck`; beide übersprungenen Gates wurden anschließend getrennt über den freigegebenen `dotnet`-Pfad ausgeführt:

- Clean und Restore: bestanden;
- Release-Build: bestanden mit 0 Warnungen und 0 Fehlern;
- Tests: 118 bestanden, 0 fehlgeschlagen, 0 übersprungen;
  - Domain: 47;
  - Application: 30;
  - echte SQLite-Integration/Migration/Recovery: 27;
  - Architektur: 6;
  - WinForms-Baseline: 8;
- verwundbare Pakete einschließlich transitiver: keine für alle neun Projekte gemeldet;
- Paketprüfung: keine Datenbank, kein Protokoll, kein Backup, keine `.env`-, Token- oder Geheimnisdatei gefunden;
- `git diff --check`: bestanden.

Architekturtests erhalten Abhängigkeitsrichtung, Zyklenvermeidung, Domain-Isolation und Verbot regulärer WinForms-`DbContext`-Verantwortung.

## Release-Artefakt

- `artifacts/release/0.3.0/SASD-PIMS-0.3.0-win-x64.zip`;
- Größe: 53.250.473 Byte;
- SHA-256: `64E22B463A3DAD06407737D6EE77FA2DBB8B95060EF398912826ACF38D63B31E`;
- Self-contained-`win-x64`; Manifest mit Quellcommit `25259e2`, Schema und Prüfsumme wurden vom Build-Skript erzeugt.

## Windows- und UI-Nachweise

Die paketierte EXE startete, erreichte Input-Idle und meldete einen reaktionsfähigen versteckten Fensterprozess. Die versuchte `LOCALAPPDATA`-Prozessüberschreibung leitet die Windows-Known-Folder-Auflösung auf diesem Host nicht um; daher wurde keine Datenbankpfadisolation aus diesem Start abgeleitet und der synthetische Prozess ausdrücklich beendet. Ein sichtbarer paketierter Start-/Beenden-Durchlauf in einem bewusst isolierten Windows-Profil bleibt manuell.

Automatisierte UI-Prüfungen decken Menü-/Primärzugang, F1/Hilfe und deutsches Vokabular, barrierefreie Namen, Tastatursteuerung und vollständig enthaltene native Layouts bei simulierten Skalierungen von 100 %, 125 %, 150 % und 200 % ab. Physische Mehrmonitor-DPI-Prüfung und vollständiger sichtbarer Anforderungs-/Referenzablauf bleiben manuell.

## GitHub Quality

GitHub Quality für Release-Nachweiscommit `fa663bc` bestanden:

- Workflow: `Quality`;
- Lauf: `32360637405`;
- Ergebnis: `success`;
- URL: <https://github.com/Robin-Goerlach/SASD-PIMS/actions/runs/32360637405>.

## Abhängigkeiten, Einschränkungen und technische Schulden

- Keine neue direkte NuGet-Abhängigkeit ergänzt.
- Referenzen bleiben manuell gepflegt; HTTPS-Ziele werden nie vorab abgerufen, keine Anbieter-Authentifizierung, Token-Handhabung, Anbieter-API oder Hintergrund-Erreichbarkeitszustände.
- Anforderungs-/Referenzlisten werden pro Projekt ohne spekulative Seitennavigation oder Caching geladen; realistische Daten vor Optimierung messen.
- Nebenläufige Schlüsselvergabe ist durch die Datenbank-Eindeutigkeitsbedingung geschützt und liefert einen sichtbaren Konflikt; die lokale Einzelbenutzer-UI kann das Anlegen ausdrücklich wiederholen statt eine Kollision zu verbergen.
- Physische Monitor-DPI, sichtbares Shell-Öffnen, normales Beenden des Pakets und Dauerbetrieb bleiben manuelle Prüfungen.
- UI-Texte können nach `.resx` verschoben werden, wenn Lokalisierung eingeplant wird; das rein deutsche 0.3 erfordert diese Arbeit nicht.
- Kein bekannter Datenverlust-, Recovery-, Sicherheits- oder Architekturfehler bleibt offen.

Suche, portabler Datenaustausch und Beziehungsnavigation aus 0.4.0 wurden nicht begonnen.
