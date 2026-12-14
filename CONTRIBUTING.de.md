# Zu SASD PIMS beitragen

**Sprache:** [English](CONTRIBUTING.md) | Deutsch

Vielen Dank für dein Interesse an einer Mitarbeit.

SASD PIMS wird bewusst als kleine, wartbare Windows-Desktopanwendung entwickelt. Beiträge sollen das Produkt verbessern, ohne es in eine allgemeine Projektmanagementplattform zu verwandeln.

## Vor dem Einstieg

Bei Änderungen, die über eine kleine Dokumentations- oder Fehlerkorrektur hinausgehen:

1. vorhandene Issues durchsuchen;
2. einen Issue eröffnen oder kommentieren, der das Problem und das gewünschte Ergebnis beschreibt;
3. den betroffenen Roadmap-Meilenstein benennen;
4. auf Änderungen an Architektur, Datenbankschema, Dateiformat oder Abhängigkeiten hinweisen;
5. die Klärung des Umfangs abwarten, wenn eine dokumentierte Systemgrenze betroffen ist.

## Entwicklungsgrundsätze

Beiträge sollen die folgenden Vorgaben erhalten, sofern keine explizite Entscheidung sie ändert:

- Windows Forms ist die UI-Technologie.
- Die Anwendung arbeitet nach dem Local-first-/Offline-first-Prinzip.
- Die Domäne muss unabhängig von UI- und Persistenzframeworks bleiben.
- SQLite ist die maßgebliche lokale Persistenztechnologie.
- Externe Anbieter werden über optionale Adapter angebunden und sind keine Voraussetzung für Kernfunktionen.
- Neue Abhängigkeiten erfordern einen nachgewiesenen Bedarf, eine Lizenzprüfung und eine Bewertung der Wartbarkeit.
- PIMS ist weder ein Aufgabenmanager noch ein Jira-Ersatz.

## Branches

Kurzlebige Branches von `main` verwenden:

- `feat/<issue>-<short-name>`
- `fix/<issue>-<short-name>`
- `docs/<issue>-<short-name>`
- `refactor/<issue>-<short-name>`
- `test/<issue>-<short-name>`
- `chore/<issue>-<short-name>`

Keinen dauerhaften `develop`-Branch anlegen.

## Commit-Nachrichten

Den Stil von Conventional Commits verwenden:

```text
feat(projects): add project creation use case
fix(persistence): prevent duplicate project codes
docs(readme): clarify pre-release installation status
test(backup): cover restore checksum failure
refactor(domain): isolate project status transition rule
build(deps): update EF Core
```

Wenn sinnvoll, im Nachrichtentext oder Footer auf den Issue verweisen:

```text
Refs #42
```

Inkompatible Änderungen an Architektur oder Datenformaten müssen explizit gekennzeichnet sein.

## Pull Requests

Ein Pull Request sollte:

- das Benutzerproblem bzw. technische Problem erläutern;
- betroffenen Issue und Meilenstein benennen;
- wesentliche Abwägungen beschreiben;
- der Änderung angemessene Tests enthalten;
- bei Änderungen an Verhalten oder Architektur die Dokumentation aktualisieren;
- keine echten Benutzerdaten, Geheimnisse oder persönlichen Diagnosedateien enthalten;
- die Änderung so klein wie praktikabel halten.

Auch in einem Repository mit nur einem Maintainer sind Pull Requests bei Architekturänderungen, Schemaänderungen und releasekritischen Änderungen wertvoll, weil sie eine klare Review-Grenze schaffen. Unwesentliche Dokumentationskorrekturen dürfen in der frühen Aufbauphase direkt eingecheckt werden.

## Tests

Mindestens die Build- und Testbefehle des Repositorys ausführen, sobald sie vorhanden sind.

Änderungen an Persistenz, Migration, Import/Export, Backup/Wiederherstellung oder der Verarbeitung externer Referenzen erfordern Integrations- oder Fehlerpfadtests, nicht nur Unit-Tests.

Bei Änderungen an WinForms-Layouts prüfen:

- Tastaturnavigation;
- Fokusreihenfolge;
- aussagekräftige Beschriftungen und zugängliche Namen;
- gegebenenfalls 100 %, 125 %, 150 % und 200 % DPI-Skalierung;
- keinen abgeschnittenen Text;
- Bedienung ohne alleinige Abhängigkeit von Farben.

## Abhängigkeiten

Ein NuGet-Paket nicht nur hinzufügen, weil es einige Zeilen Code einspart.

Ein Vorschlag für eine Abhängigkeit sollte dokumentieren:

- konkret fehlende Funktion;
- Alternative mit Framework-Steuerelementen;
- Lizenz;
- aktuelle Wartungs- und Releaseaktivität;
- unterstützte .NET-Version;
- transitive Abhängigkeiten;
- Auswirkungen auf Sicherheit und Lieferkette;
- Herstellerbindung und Austauschkosten.

## Dokumentation

Architekturentscheidungen sollten als ADRs dokumentiert werden, wenn sie Folgendes betreffen:

- Projekt- bzw. Modulgrenzen;
- Persistenz- bzw. Schemastrategie;
- Datei- oder Austauschformate;
- Sicherheits- und Vertrauensgrenzen;
- wesentliche Abhängigkeiten;
- Bereitstellungs- bzw. Updatemodell;
- nach außen sichtbare Kompatibilität.

## Sicherheit

Keine ausnutzbaren Schwachstellen in einem normalen Issue veröffentlichen. Die [Sicherheitsrichtlinie](SECURITY.de.md) beachten.

## Lizenz

Die Beitragsbedingungen hängen von der endgültigen Lizenzentscheidung des Repositorys ab. Externe Codebeiträge erst akzeptieren, wenn das Lizenz- und Vertriebsmodell ausdrücklich freigegeben wurde.
