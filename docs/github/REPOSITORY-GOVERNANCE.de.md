# Vorbereitung des GitHub-Repositorys

**Sprache:** [English](REPOSITORY-GOVERNANCE.md) | Deutsch

## Empfohlener Repository-Name

`SASD-PIMS`

Warum:

- prägnant;
- konsistent mit dem Produktnamen;
- sofort als SASD-Repository erkennbar;
- legt die Implementierungstechnologie nicht unnötig fest;
- lässt Raum für Dokumentation, Tests und spätere Paketierung im selben Repository.

Betrachtete Alternativen:

- `sasd-pims`: übliche Kleinschreibung, aber weniger konsistent mit der vorhandenen SASD-Produktnamensgebung.
- `SASD-Project-Information-Management-System`: explizit, aber unnötig lang.
- `PIMS`: zu generisch und anfällig für Namenskollisionen.

## GitHub-Kurzbeschreibung

Englischer Originaltext (für GitHub):

> Local-first Windows desktop application under development for managing SASD projects, products, requirements, milestones, decisions, risks and related references. Built with .NET 10, Windows Forms and SQLite, with emphasis on traceability, low operational overhead, data integrity and reliable backup/restore.

Zeichenanzahl laut Original: 309 / 350.

Deutsche Übersetzung: Local-first-Windows-Desktopanwendung in Entwicklung zur Verwaltung von SASD-Projekten, Produkten, Anforderungen, Meilensteinen, Entscheidungen, Risiken und zugehörigen Referenzen. Entwickelt mit .NET 10, Windows Forms und SQLite; Schwerpunkt auf Rückverfolgbarkeit, geringem Betriebsaufwand, Datenintegrität sowie zuverlässigem Backup und Wiederherstellung.

## Empfohlene Topics

```text
sasd
pims
project-information-management
requirements-management
traceability
decision-log
risk-management
local-first
offline-first
desktop-app
windows
winforms
dotnet
dotnet-10
csharp
sqlite
ef-core
```

Topics wie `jira-clone`, `task-manager` oder `kanban` vermeiden, da sie den vorgesehenen Umfang falsch darstellen würden.

## Empfohlene Repository-Einstellungen

Anfängliche Empfehlung:

| Einstellung | Empfehlung | Grund |
| --- | --- | --- |
| Sichtbarkeit | Privat bis Lizenz-/Veröffentlichungsentscheidung | Unbeabsichtigte Quellcodelizenzierung/-offenlegung verhindern |
| Standardbranch | `main` | Ein releasefähiger Hauptentwicklungszweig |
| Wiki | Anfangs aus | Maßgebliche Dokumentation in Git versionieren |
| Discussions | Anfangs aus | Derzeit kein Community-Bedarf |
| Issues | An | Backlog, Entscheidungen und Fehler |
| Projects | Optional | Nur bei Nutzen verwenden; PIMS darf nicht von GitHub Projects abhängen |
| Releases | An, sobald erstes Artefakt existiert | Versionierte Verteilung |
| Private Schwachstellenmeldung | Vor öffentlichem Release aktivieren | Sicherheitskanal |
| Dependabot-Alerts | Aktivieren, wenn Abhängigkeiten existieren | Lieferkettentransparenz |
| Secret Scanning | Aktivieren, soweit verfügbar | Offenlegung von Zugangsdaten verhindern |
| Branch-Schutz | Bei stabiler CI ergänzen | Initialen Aufbau nicht selbst blockieren |

## Branch-Strategie

Trunk-based Development mit kurzlebigen Branches verwenden.

`main` soll stets baubar sein und ist die Quelle der Release-Tags.

Kein dauerhafter `develop`-Branch.

Empfohlene Branch-Muster:

```text
feat/42-project-create
fix/71-restore-validation
docs/18-readme-installation
test/33-sqlite-roundtrip
refactor/55-domain-status
chore/12-repository-bootstrap
```

Bei einem einzelnen Maintainer:

- Bootstrap-Commits dürfen direkt nach `main` gehen;
- nach funktionsfähiger erster CI-Pipeline sollten Architektur-, Schema- und releasekritische Änderungen Pull Requests verwenden;
- Feature-Branches per Squash Merge zusammenführen, um den Hauptverlauf lesbar zu halten;
- Branches nach dem Merge löschen.

## Commit-Strategie

Conventional Commits mit optionalem Scope verwenden:

```text
feat(projects): add project creation use case
fix(backup): reject invalid manifest checksum
docs(architecture): record import adapter boundary
test(persistence): add project round-trip test
refactor(ui): extract project editor presenter
build(deps): update EF Core
ci(quality): add test and formatting gates
chore(repo): add issue forms
```

Empfohlene Regeln:

- soweit praktikabel eine konzeptionelle Änderung pro Commit;
- keine „misc fixes“-Commits;
- Massenformatierung nicht mit Verhaltensänderungen vermischen;
- Issues im Commit- oder PR-Text referenzieren;
- inkompatible Schema-/Dateiformatänderungen müssen offensichtlich sein;
- generierte Build-Artefakte werden nicht eingecheckt.

## Merge-Strategie

Bevorzugt: **Squash Merge** für normale Feature-/Fix-Branches.

Normale Merge-Commits nur verwenden, wenn das Erhalten der Branch-Historie wesentlich nützlich ist. Rebase-Merges nicht als Standard verwenden, weil sie die ursprüngliche geprüfte Änderungsgrenze weniger sichtbar machen.

## Tags

```text
v0.0.1-internal
v0.1.0
v0.2.0
...
v0.9.0
v1.0.0
```

GitHub-Prerelease-Status für interne/Alpha-/Beta-/RC-Releases verwenden.
