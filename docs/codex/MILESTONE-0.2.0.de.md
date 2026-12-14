# Autonome Codex-Meilensteinaufgabe — 0.2.0

**Sprache:** [English](MILESTONE-0.2.0.md) | Deutsch

Den vollständigen Meilenstein implementieren:

`0.2.0 — Status, reviews and blockers`

Autonom arbeiten, bis dieser Meilenstein vollständig implementiert und technisch verifiziert ist.

**Nicht** mit `0.3.0` beginnen.

## 1. Maßgebliche Anweisungen

Vor Codeänderungen:

1. `/AGENTS.md` lesen;
2. `docs/implementation/DECISION-0.2.0-PROJECT-STEERING-SEMANTICS.md` lesen;
3. relevante Lastenheft-, Pflichtenheft-, Architektur-, Datenbank-, UI-, Test- und Roadmap-Dokumente lesen, auf die `AGENTS.md` verweist;
4. den aktuellen `main`-Stand, die Git-Historie und den Nachweis-/Release-Stand von `v0.1.0` untersuchen.

Widerspricht die neu freigegebene Entscheidungsnotiz einer älteren implementierungsnahen Statusaussage, die Entscheidungsnotiz und das aktualisierte `AGENTS.md` als freigegebene Klarstellung für `0.2.0` behandeln, sofern keine höherrangige Anforderung abgeschwächt würde. In diesem Fall anhalten und den Konflikt melden.

## 2. Git-Ausgangszustand

Von sauberem, aktuellem `main` ausgehen.

Prüfen:

```bash
git status -sb
git fetch
git pull --ff-only
```

Erstellen und verwenden:

```text
codex/0.2.0
```

Kein Force-Push und kein Umschreiben gemeinsamer Historie.

Für diesen Meilenstein autorisiert:

- Meilensteinbranch erstellen;
- Meilensteinarbeit autonom implementieren;
- logisch zusammenhängende Commits erstellen, nachdem deren relevante Gates bestanden sind;
- `codex/0.2.0` nach origin pushen;
- `gh` zur ausschließlich lesenden Überprüfung des GitHub-Workflow-Zustands verwenden.

Nicht nach `main` mergen, kein endgültiges Release/Tag erstellen und `0.3.0` nicht beginnen. An der Grenze des Meilensteins `0.2.0` zur Benutzerprüfung anhalten.

## 3. Entwicklungspriorität

Auf **praktische Benutzbarkeit und zügige Bereitstellung** optimieren, nicht auf theoretische Perfektion.

Der Code muss korrekt, verständlich, wartbar, wiederherstellbar und getestet sein, braucht aber nicht maximal optimiert zu sein.

Keine Meilensteinzeit auf Folgendes verwenden:

- Mikrooptimierung;
- spekulatives Caching;
- generische Workflow-Frameworks;
- verfrühte Parallelisierung;
- breite Refaktorierungen ohne funktionalen Nutzen;
- Performancearbeit ohne Messnachweis.

Wesentliche Optimierungsmöglichkeiten als technische Schulden dokumentieren und fortfahren.

Eine bewusste Optimierungs-/Refaktorierungsschleife ist nach `0.8.0` vorgesehen.

## 4. Quellcodeverständlichkeit

XML-/Kommentierungsrichtlinie aus `AGENTS.md` befolgen.

Insbesondere:

- englische Bezeichner verwenden;
- englische XML-Dokumentation für öffentliche Domain-/Application-Verträge verwenden, wo die Semantik relevant ist;
- mit `//`-Kommentaren das nicht offensichtliche **Warum** erklären;
- abgeleitete Review-Logik, Fälligkeitslogik, Migrationsentscheidungen, Unabhängigkeit von Archiv/Aktivität, Nebenläufigkeit und Blocker-Auflösungsverhalten kommentieren;
- triviale Methoden nicht mit Kommentaren füllen, die nur C#-Syntax wiederholen.

Der Quellcode soll lehrreich und für einen Entwickler verständlich bleiben, der ihn nicht selbst geschrieben hat.

## 5. Erforderliche Funktionen von `0.2.0`

Das freigegebene Projektsteuerungsmodell implementieren, ohne die Konzepte in einem generischen `Status` zusammenzufassen.

### 5.1 Projektphase

Ausschließlich kontrollierte Werte:

- Idea / Idee
- Preparation / Vorbereitung
- Execution / Durchführung
- Validation / Validierung
- Closure / Abschluss

Eine versionsverwaltete JSON-Ressource darf für Anzeigebeschriftungen/Hilfe/Sortierreihenfolge verwendet werden, wenn dies die Implementierung vereinfacht; Benutzer dürfen jedoch keine beliebigen Werte hinzufügen.

Kein generisches zur Laufzeit erweiterbares Statussystem erstellen.

### 5.2 Aktivitätszustand

Ausschließlich kontrollierte Werte:

- NotStarted / Noch nicht begonnen
- Active / Aktiv
- Paused / Pausiert
- Completed / Abgeschlossen
- Cancelled / Abgebrochen

Unabhängig von Projektphase und Archivierung halten.

Abgeschlossene Projekte nicht automatisch archivieren.

Beim Reaktivieren eines archivierten Projekts den Aktivitätszustand nicht stillschweigend ändern.

### 5.3 Review

Persistieren:

- `LastReviewedAtUtc?`
- `NextReviewDueAtUtc?`

Eine verständliche Review-Aktualität aus Fakten und aktueller Zeit ableiten.

Erwartete abgeleitete Werte:

- NotScheduled
- NotReviewed
- Current
- DueToday
- Overdue

Keine maßgebliche Momentaufnahme des Review-Status persistieren.

Eine praktische Aktion wie **Als geprüft markieren** bereitstellen, welche die relevanten Fakten sicher aktualisiert.

Kein vollständiges Review-Historiensubsystem bauen.

### 5.4 Blocker

Blocker-Details implementieren, nicht lediglich einen Boolean.

Minimum:

- Id
- ProjectId
- Summary
- Details?
- CreatedAtUtc
- ResolvedAtUtc?
- ResolutionNote?

Die UI muss Benutzern Folgendes ermöglichen:

- offene Blocker eines Projekts sehen;
- Blocker-Details prüfen;
- einen Blocker hinzufügen;
- einen Blocker mit optionalem Auflösungshinweis auflösen;
- die Historie aufgelöster Blocker für den aktuellen Projektkontext ausreichend erhalten.

Blocker nicht zu Aufgaben machen.

### 5.5 Zieldatum und Fälligkeitsanzeige

Optionales `TargetDate` an der passenden Stelle des Project-Modells/der Spezifikation hinzufügen.

Fälligkeitsanzeige ableiten:

- kein Datum → neutral;
- >14 Kalendertage verbleibend → grün + `im Plan`;
- 1–14 Tage verbleibend → gelb + `bald fällig`;
- heute → gelb + `heute fällig`;
- Zieldatum überschritten → rot + `überfällig`;
- Completed/Cancelled → neutral.

Farbe/Icon dürfen nie die einzige Information sein.

Ampelzustand nicht persistieren.

Nicht behaupten, Grün stehe für den gesamten Projektzustand oder gemessenen Fortschritt.

### 5.6 Handlungsbedarf

`NeedsAttention` aus aktuellen Fakten ableiten.

Für `0.2.0` besteht Handlungsbedarf, wenn:

- ein Review überfällig ist; oder
- mindestens ein Blocker offen ist; oder
- das Zieldatum überschritten ist.

Konkrete Gründe anzeigen.

### 5.7 Archiv

Das akzeptierte reversible Archivierungs-/Reaktivierungsverhalten von allen neuen Statuskonzepten getrennt halten.

Keine physische Löschung.

## 6. Menü und Hilfe

Ein einfaches, professionelles natives WinForms-Anwendungsmenü hinzufügen.

Jede wichtige Benutzerfunktion muss über das Menü oder ein gleichermaßen offensichtliches primäres UI-Steuerelement erreichbar sein.

Die freigegebene Entscheidungsnotiz als semantischen Leitfaden für Menüinhalte verwenden.

Mindestens geeigneten Zugriff ermöglichen auf:

- Projekt anlegen/bearbeiten;
- archivieren/reaktivieren;
- als geprüft markieren;
- Export;
- Backup;
- Restore;
- Aktualisierung/Ansichtsoptionen;
- Handlungsbedarfsansicht/-filter;
- Hilfe/Glossar/Info;
- Beenden.

Lokale/Offline-Hilfe ergänzen:

- Tooltips für potenziell missverständliche Felder/Aktionen;
- F1-Hilfe;
- kurze lokale Glossar-/Hilfeseiten;
- Erläuterungen zu Projektphase gegenüber Aktivitätszustand, Review-Aktualität, Blocker und Archiv.

Kein WebView-/Hilfeserver-Framework lediglich für diesen Meilenstein hinzufügen. Die kleinste robuste lokale Lösung bevorzugen.

## 7. UI-Benutzbarkeit

`0.2.0` muss eine benutzbare Windows-Forms-Anwendung bleiben, nicht nur eine Backend-/Domain-Änderung.

Zuerst native Steuerelemente verwenden.

Erhalten:

- Tastaturbedienbarkeit;
- logische Tab-Reihenfolge;
- barrierefreie Namen/Beschreibungen;
- Text zusätzlich zu Farbe;
- erforderliches DPI-Verhalten;
- deutschsprachige Benutzerterminologie.

Ribbon, Diagramme, aufwendige individuelle Themes und UI-Framework-Abhängigkeiten vermeiden.

## 8. Datenbankentwicklung

Die akzeptierte `0.1.0`-Datenbank als reale Benutzerdaten behandeln.

Eine additive EF-Core-Migration implementieren.

Erforderlicher Migrationsnachweis:

```text
0.1.0-Datenbank
→ 0.2.0-Migration
→ bestehende Projekte erhalten
→ Funktionen für Phase/Aktivität/Review/Zieldatum/Blocker benutzbar
→ speichern
→ vollständige Anwendungs-/Dienstrekonstruktion
→ erneut öffnen
→ bestehende und neue Daten erhalten
→ Backup/Restore weiterhin gültig
```

Datenbanklöschung/-neuanlage nicht als Upgrade-Strategie verwenden.

Migrations-/Recovery-Tests weiterhin mit echtem SQLite durchführen.

## 9. Tests

Tests risikoorientiert ergänzen, nicht aus Eitelkeit über Testzahlen.

Mindestens soweit anwendbar abdecken:

- endliche Projektphasenwerte;
- endliche Aktivitätszustandswerte;
- Unabhängigkeit von Phase/Aktivität;
- Unabhängigkeit von Archiv/Aktivität;
- Ableitung der Review-Aktualität;
- Review-Grenzen heute fällig/überfällig;
- 14-Tage-Grenze des Zieldatums;
- neutraler Fälligkeitszustand bei Abschluss/Abbruch;
- NeedsAttention-Gründe;
- Anlegen/Auflösen/Historie von Blockern;
- ungültige Blocker-Daten;
- Nebenläufigkeits-/Revisionsverhalten bei Änderung von Steuerungsdaten;
- Migration `0.1.0 → 0.2.0`;
- erneutes Öffnen/Roundtrip;
- Backup/Restore nach Migration;
- Architekturgrenzen;
- UI-Verträge zu Menü/Hilfe, soweit sinnvoll automatisierbar.

Bei datumsabhängigen Regeln die Zeit steuerbar/testbar machen. Tests nicht von der tatsächlichen Systemzeit abhängig machen.

## 10. Arbeitsmethode

Den Meilenstein eigenständig in die kleinste sinnvolle Abfolge zerlegen.

Für jeden logischen Schritt:

1. relevante Quellen/Spezifikationen prüfen;
2. nur aktuellen Meilensteinumfang implementieren;
3. fokussierte Tests ausführen;
4. normale Implementierungs-/Compiler-/Testfehler autonom debuggen;
5. relevantes umfassenderes Gate ausführen;
6. Diff prüfen;
7. erst committen, wenn der Schritt kohärent und verifiziert ist.

Den Benutzer nicht unterbrechen wegen:

- Klassennamen;
- privater Methodenstruktur;
- unkomplizierter UI-Layout-Entscheidungen;
- kleiner reversibler Refaktorierungen;
- Testorganisation;
- normaler Compiler-/Testfehler.

Nur bei strategischen Blockern gemäß `AGENTS.md` anhalten.

## 11. Qualitätsgates

Vor der Vollständigkeitserklärung mindestens ausführen:

```bash
dotnet clean Sasd.Pims.slnx -c Release
dotnet restore Sasd.Pims.slnx
dotnet build Sasd.Pims.slnx -c Release --no-restore
dotnet test Sasd.Pims.slnx -c Release --no-build
git diff --check
git status -sb
```

Zusätzlich ausführen:

- NuGet-Schwachstellenprüfung einschließlich transitiver Pakete;
- relevante Architekturtests;
- Migrationstests mit echtem SQLite;
- Backup-/Restore-/Recovery-Tests;
- Release-Paketierung und SHA-256-Verifikation;
- Windows-Smoke-Test, soweit sicher automatisierbar;
- GitHub-Quality-Workflow nach Push des Meilensteinbranches.

Schlägt ein Gate fehl, autonom diagnostizieren und korrigieren, außer der Fehler erfordert eine strategische Entscheidung.

## 12. Dokumentation und Nachweise

Nur Dokumentation aktualisieren, die durch tatsächliche Implementierung veraltet ist.

Dokumentieren:

- Schema-/Migrationsfakten;
- direkte Abhängigkeitsänderungen;
- wesentliche technische Entscheidungen;
- bewusst zurückgestellte technische Schulden;
- Release-/Nachweisergebnisse.

Keinen weiteren allgemeinen Architekturband schreiben.

Meilensteinnachweise gemäß bestehender Release-/Nachweiskonvention erstellen/aktualisieren.

## 13. Meilensteinabschluss

Wenn `0.2.0` abgeschlossen ist:

- sauberen Branch `codex/0.2.0` pushen;
- Übereinstimmung lokaler und entfernter Branch-Heads verifizieren;
- GitHub-Quality-Workflow verifizieren;
- Working Tree sauber hinterlassen;
- nicht nach `main` mergen;
- `v0.2.0` nicht erstellen;
- Meilensteinbranch nicht löschen;
- `0.3.0` nicht beginnen.

Berichten:

- alle Commits;
- tatsächliche benutzersichtbare Funktionen;
- Schema-/Migrationsstand;
- Build-/Testzahlen;
- GitHub-CI-Ergebnis;
- Release-Artefaktpfad, Größe und SHA-256;
- direkte Abhängigkeitsänderungen;
- Schwachstellenergebnis;
- bewusst zurückgestellte Optimierungs-/Refaktorierungspositionen;
- technische Schulden;
- bekannte Fehler;
- noch erforderliche manuelle Prüfungen;
- vor `0.3.0` erforderliche Entscheidungen.

Anschließend anhalten und auf Benutzerprüfung warten.
