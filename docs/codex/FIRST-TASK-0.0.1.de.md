# Erste Codex-Aufgabe – `0.0.1-internal`

**Sprache:** [English](FIRST-TASK-0.0.1.md) | Deutsch

Als ersten Entwicklungsauftrag verwenden, nachdem `AGENTS.md` eingecheckt wurde.

## Zielcommit

```text
chore(solution): scaffold .NET 10 solution structure
```

## Auftrag

**Ausschließlich** das initiale .NET-10-Lösungsgerüst implementieren, das für den aktuellen vertikalen Schnitt `0.0.1-internal` benötigt wird.

Vor Änderungen:

1. `/AGENTS.md` lesen;
2. die dort genannten relevanten Architektur-/Baselinedokumente lesen;
3. `git status -sb` ausführen;
4. vorhandene Repository-Struktur untersuchen.

Nur die freigegebene Produktionsprojektstruktur erstellen:

```text
src/
├── Sasd.Pims.Domain/
├── Sasd.Pims.Application/
├── Sasd.Pims.Infrastructure/
└── Sasd.Pims.WinForms/
```

Nur Testprojekte erstellen, die bereits eine konkrete Verantwortung für diesen ersten Schnitt haben. Keine leeren Projekte anlegen, um lediglich eine zukünftige Architektur abzubilden.

Anforderungen:

- Zielplattform .NET 10;
- Windows Forms ausschließlich in `Sasd.Pims.WinForms`;
- Domain ohne WinForms-/EF-Core-/SQLite-/Infrastructure-Abhängigkeit;
- Application ohne WinForms-Abhängigkeit;
- noch keine Domänenfunktionen;
- noch kein Datenbankschema und keine Migration;
- keine UI-Implementierung über Vorlagen-/Gerüstanforderungen hinaus;
- keine spekulativen NuGet-Pakete;
- kein Installer/Updater;
- keine Funktionen späterer Meilensteine.

Zentrale Build-/Paketdateien dürfen nur ergänzt werden, wenn sie für ein stimmiges Gerüst erforderlich sind; andernfalls bleiben sie der unmittelbar folgenden eigenen Build-Baseline-Aufgabe vorbehalten.

## Verifikation

Soweit zutreffend ausführen:

```bash
dotnet --info
dotnet restore
dotnet build
dotnet test
git diff --check
git status -sb
```

Falls WinForms-Cross-Targeting aus WSL eine Projekteinstellung erfordert, die kleinste erforderliche dokumentierte Änderung verwenden und im Ergebnis erläutern.

## Ergebnisbericht

Berichten:

- erstellte Dateien/Projekte;
- erstellte Projektreferenzen;
- exakte ausgeführte Build-/Testbefehle;
- bestanden/nicht bestanden;
- Warnungen;
- nicht verifizierte Punkte;
- Abweichungen von `AGENTS.md`.

**Nicht** automatisch committen.

Nach Implementierung und Verifikation des Gerüsts stoppen.
