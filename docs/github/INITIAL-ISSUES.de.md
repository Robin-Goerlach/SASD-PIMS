# Initiale Issues

**Sprache:** [English](INITIAL-ISSUES.md) | Deutsch

Die folgenden Issues sind als erstes Implementierungsbacklog vorgesehen. Die Titel sind für GitHub vorbereitet; die Abnahmekriterien sollen in den jeweiligen Issue übernommen werden.

## Vorbereitung — Ready-to-Code-Baseline

Dies sind Repository-/Dokumentationsaufgaben, keine Produktfunktionen. Wird dieses Baseline-Paket als ein geprüfter Änderungssatz eingecheckt, können sie ohne Erstellung separater GitHub-Issues als abgeschlossen gelten.

### P0-A. `docs(baseline): establish implementation baseline`

Abnahme:

- normative Quellenhierarchie dokumentiert;
- Lizenz-/Plattformwidersprüche aufgelöst;
- bekannte Abstimmung zwischen Pflichten- und Lastenheft explizit dokumentiert;
- offene, nicht blockierende Entscheidungen haben späteste Entscheidungszeitpunkte.

### P0-B. `docs(database): specify vertical-slice persistence model`

Abnahme:

- P1-Project-Schema/Invarianten definiert;
- SQLite-Pfad-/Kontext-/Migrationsregeln definiert;
- Backup-/Restore-Datenfluss definiert;
- Erweiterung für 0.1 beschrieben, ohne zukünftige Domänentabellen vorab anzulegen.

### P0-C. `docs(ui): specify vertical-slice workflows and states`

Abnahme:

- P1-Verhalten von MainForm und ProjectEditor definiert;
- Validierungs-/Fehler-/DPI-/Tastaturregeln vorhanden;
- Konzept-Screenshot wird nicht als implementierte UI behandelt.

### P0-D. `docs(test): define vertical-slice verification plan`

Abnahme:

- Domain-/Application-/SQLite-/Recovery-/Architektur-/UI-/Build-Tests identifiziert;
- echtes SQLite für Integrationstests verpflichtend;
- Definition of Done und Nachweisanforderungen explizit.

## Meilenstein `0.0.1-internal — Vertical Slice`

### 1. `chore(repo): scaffold .NET 10 solution and project structure`

**Labels:** `type:chore`, `area:build-release`, `priority:p1`, `status:ready`

Abnahme:

- Solution lässt sich in einer sauberen unterstützten Windows-Entwicklungsumgebung bauen;
- Verantwortlichkeiten von Domain, Application, Infrastructure und WinForms sind abgebildet;
- Projekte existieren nur, wenn sie bereits einen konkreten Zweck erfüllen;
- Einstiegspunkte für `dotnet restore`, `dotnet build` und `dotnet test` sind dokumentiert.

### 2. `build(repo): add global SDK and central build/package configuration`

**Labels:** `type:chore`, `area:build-release`, `priority:p1`

Abnahme:

- .NET-10-SDK-Anforderung explizit;
- Nullable Reference Types für selbst geschriebenen C#-Code aktiviert;
- Warnungsrichtlinie dokumentiert;
- Paketversionen haben eine maßgebliche Stelle.

### 3. `test(architecture): enforce project dependency rules`

**Labels:** `type:test`, `type:architecture`, `priority:p1`

Abnahme:

- Domain darf WinForms, EF Core oder Infrastructure nicht referenzieren;
- Application darf nicht von WinForms abhängen;
- unzulässige Abhängigkeiten führen zum Fehlschlagen eines automatisierten Tests.

### 4. `feat(domain): implement minimal Project aggregate`

**Labels:** `type:feature`, `area:domain`, `priority:p1`

Abnahme:

- stabile Identität vorhanden;
- minimale Projektstammdaten des vertikalen Schnitts abgebildet;
- Invarianten werden in Domain-/Application-Logik durchgesetzt, nicht in WinForms-Ereignishandlern;
- Domänentests decken gültiges und ungültiges Anlegen ab.

### 5. `feat(application): implement CreateProject and LoadProject use cases`

**Labels:** `type:feature`, `area:domain`, `priority:p1`

Abnahme:

- UI-unabhängige Request-/Response-Modelle vorhanden;
- Validierungsfehler werden gezielt zurückgegeben;
- Use Cases kennen keine EF-Core- oder WinForms-Typen.

### 6. `feat(persistence): add SQLite/EF Core project persistence`

**Labels:** `type:feature`, `area:persistence`, `priority:p1`

Abnahme:

- Datenbank aus definierter Migration/Baseline erstellbar;
- Projekt speicher- und ladbar;
- Transaktionsgrenzen explizit;
- synthetischer Integrationstest weist Persistenz-Roundtrip nach.

### 7. `feat(ui): create minimal WinForms project editor for vertical slice`

**Labels:** `type:feature`, `area:ui`, `priority:p1`

Abnahme:

- Anlegen/Speichern per Tastatur bedienbar;
- Validierung sichtbar, ohne allein auf Farbe angewiesen zu sein;
- UI greift nicht direkt auf DbContext zu;
- kein externes UI-Framework eingeführt.

### 8. `feat(app): compose startup, database initialization and controlled shutdown`

**Labels:** `type:feature`, `type:architecture`, `priority:p1`

Abnahme:

- eine Composition Root verbindet die Anwendungsdienste;
- Startfehler werden ohne unbemerkte Datenbeschädigung behandelt;
- beim Beenden werden eigene Ressourcen deterministisch freigegeben.

### 9. `feat(logging): add structured local logging and error correlation`

**Labels:** `type:feature`, `priority:p1`

Abnahme:

- benutzersichtbare Fehler haben gegebenenfalls eine Korrelations-/Fehlerkennung;
- Geheimnisse und Projektinhalte werden standardmäßig nicht protokolliert;
- Log-Speicherort und Aufbewahrungsbaseline dokumentiert.

### 10. `feat(export): implement minimal versioned project export`

**Labels:** `type:feature`, `area:import-export`, `priority:p1`

Abnahme:

- Export enthält explizite Formatversion;
- Ausgabe ist, soweit praktikabel, ausreichend deterministisch für Testvergleiche;
- Verhalten bei nicht unterstützten/neueren Formaten definiert.

### 11. `feat(backup): implement verified backup and staged restore PoC`

**Labels:** `type:feature`, `area:backup-recovery`, `priority:p0`

Abnahme:

- Backup wird aus konsistentem Zustand erstellt;
- Integritäts-/Prüfsummenmetadaten werden erfasst;
- Restore validiert Kandidaten vor Ersetzung aktueller Daten;
- Restore erstellt oder erhält einen Rollback-Pfad;
- Integrationstests für Fehlerpfade vorhanden.

### 12. `test(persistence): add create-close-reopen round-trip scenario`

**Labels:** `type:test`, `area:persistence`, `priority:p1`

Abnahme:

- Test verwendet echtes SQLite, nicht nur Mocks;
- Anwendungsdaten überstehen Prozess-/Dienstrekonstruktion;
- Bereinigung auf synthetische Testverzeichnisse beschränkt.

### 13. `test(recovery): add fault-injection cases for backup/restore`

**Labels:** `type:test`, `area:backup-recovery`, `priority:p0`

Abnahme:

- ungültige Prüfsumme wird abgelehnt;
- fehlende Datei wird behandelt;
- unterbrochene/fehlgeschlagene Wiederherstellung hinterlässt wiederherstellbaren aktuellen Zustand;
- Testnachweis reproduzierbar.

### 14. `test(ui): establish DPI, keyboard and accessibility baseline`

**Labels:** `type:test`, `area:ui`, `priority:p1`

Abnahme:

- Oberflächen des vertikalen Schnitts bei 100 %, 125 %, 150 % und 200 % geprüft, soweit verfügbar;
- Tab-Reihenfolge benutzbar;
- Steuerelemente besitzen erforderlichenfalls aussagekräftige barrierefreie Namen;
- keine abgeschnittenen Pflichtinhalte akzeptiert.

### 15. `ci(quality): add Windows build and test quality gate`

**Labels:** `type:chore`, `area:build-release`, `priority:p1`

Abnahme:

- sauberer Checkout baut in CI;
- automatisierte Tests laufen;
- fehlgeschlagene Tests lassen den Workflow fehlschlagen;
- Release-Paketierung wird noch nicht stillschweigend veröffentlicht.

### 16. `build(release): evaluate and package win-x64 vertical slice`

**Labels:** `type:chore`, `area:build-release`, `priority:p1`

Abnahme:

- frameworkabhängige und eigenständige Veröffentlichung werden verglichen, soweit praktikabel;
- Größe und Laufzeitvoraussetzung dokumentiert;
- Standardmodell für `0.1.0` nachweisbasiert entschieden;
- ausgewähltes Artefakt reproduzierbar aus Tag/Commit erzeugbar;
- Version sichtbar;
- SHA-256-Prüfsumme erzeugt;
- keine echte Benutzerdatenbank oder Geheimnisse paketiert;
- Release als Vorabrelease/intern gekennzeichnet.

## Meilenstein `0.1.0 — Project Catalog`

### 17. `feat(projects): implement project list and selection`

**Labels:** `type:feature`, `area:ui`, `priority:p1`

Abnahme:

- Projekte können aufgelistet und ausgewählt werden;
- Leerzustand verständlich;
- Liste lädt keine unbegrenzten unnötigen Daten;
- Sortier-/Filteranforderungen werden dokumentiert statt erraten.

### 18. `feat(projects): implement project edit workflow`

**Labels:** `type:feature`, `area:ui`, `area:domain`, `priority:p1`

Abnahme:

- bestehendes Projekt bearbeit- und speicherbar;
- Validierungs- und Konfliktverhalten explizit;
- Persistenz- und UI-Tests decken den Hauptpfad ab.

### 19. `feat(projects): define archive/deactivate behaviour`

**Labels:** `type:feature`, `area:domain`, `status:needs-decision`, `priority:p1`

Vor der Implementierung bestätigen, ob Projektlöschung, Archivierung oder Deaktivierung durch die Anforderungsbaseline erforderlich ist.

Abnahme nach Entscheidung:

- Lebenszyklusregel dokumentiert;
- irreversible Löschung wird nicht versehentlich eingeführt;
- UI- und Persistenzsemantik entsprechen der Entscheidung.

### 20. `docs(0.1): create first user quick-start and release checklist`

**Labels:** `type:documentation`, `area:build-release`, `priority:p1`

Abnahme:

- Installations-/Startanleitung entspricht dem tatsächlichen Artefakt;
- Screenshots verwenden synthetische Daten;
- bekannte Einschränkungen explizit;
- Backup-/Recovery-Erwartungen dokumentiert.
