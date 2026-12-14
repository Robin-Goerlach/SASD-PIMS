# Initialer Commit-Plan

**Sprache:** [English](INITIAL-COMMIT-PLAN.md) | Deutsch

Empfohlene Reihenfolge nach der Ready-to-Code-Baseline:

1. `chore(solution): scaffold .NET 10 solution structure`
2. `build(repo): centralize SDK and package configuration`
3. `test(architecture): enforce project dependency rules`
4. `feat(projects): add minimal project domain model`
5. `feat(projects): add create and load project use cases`
6. `feat(persistence): add SQLite project persistence`
7. `test(persistence): verify SQLite project round trip`
8. `feat(ui): add minimal project editor`
9. `feat(diagnostics): add structured error handling and logging`
10. `feat(export): add versioned project JSON export`
11. `feat(recovery): add verified backup and staged restore`
12. `test(recovery): cover backup and restore failure paths`
13. `ci(quality): add Windows build and test workflow`
14. `build(release): evaluate and package vertical slice`

Grundsätze:

- soweit praktikabel eine konzeptionelle Änderung pro Commit;
- keine Massenformatierung mit Verhaltensänderungen vermischen;
- keine zukünftigen Domänentabellen/-steuerelemente „der Vollständigkeit halber“ erstellen;
- jede Schemaänderung enthält Migrations- und Integrationsnachweise;
- jede Wiederherstellungsänderung enthält einen Fehlerpfadtest.
