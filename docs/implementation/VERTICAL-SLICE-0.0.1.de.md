# `0.0.1-internal` – Implementierungsvertrag für den vertikalen Schnitt

**Sprache:** [English](VERTICAL-SLICE-0.0.1.md) | Deutsch

**Zweck:** Die akzeptierte Architektur mit dem kleinsten vollständigen Ablauf nachweisen.

## Benutzersichtbarer Ablauf

Ein Benutzer kann:

1. SASD PIMS starten;
2. ein minimales Projekt anlegen;
3. konsistente Validierungsrückmeldungen erhalten;
4. das Projekt speichern;
5. SASD PIMS schließen;
6. es erneut starten;
7. dasselbe Projekt finden/laden;
8. das Projekt als versioniertes JSON exportieren;
9. ein verifizierbares Backup erstellen;
10. ein gültiges Backup über eine Zwischenstufe wiederherstellen;
11. beobachten, dass ein beschädigtes/manipuliertes Backup ohne Schaden an aktiven Daten abgelehnt wird.

## Minimale Produktionsprojekte

Mit vier Projekten nur beginnen, wenn jedes eine tatsächliche Rolle hat:

```text
src/
├── Sasd.Pims.Domain/
├── Sasd.Pims.Application/
├── Sasd.Pims.Infrastructure/
└── Sasd.Pims.WinForms/
```

Tests können mit Folgendem beginnen:

```text
tests/
├── Sasd.Pims.Domain.Tests/
├── Sasd.Pims.Application.Tests/
├── Sasd.Pims.IntegrationTests/
└── Sasd.Pims.Architecture.Tests/
```

Wenn eine Testprojekttrennung während der Gerüsterstellung keinen praktischen Wert hat, Tests kleiner halten und erst trennen, wenn die Laufzeit-/Abhängigkeitsgrenze davon profitiert.

## Abhängigkeitsregel

```text
WinForms ─────► Application ─────► Domain
    │                              ▲
    └────────► Infrastructure ─────┘
                  │
                  └────► Application ports
```

Verboten:

- Domain → EF Core/WinForms/Infrastructure
- Application → WinForms
- Formularereignis → SQL/DbContext
- versteckter globaler Service Locator

## Funktionsumfang

### Enthalten

- Projekt-`Id`, stabiler `Key`, `Name`, optionale `ShortDescription`;
- Anlegen/Laden;
- minimale Bearbeitung, falls für Revisions-/Nebenläufigkeitsnachweis nötig;
- echte SQLite-Migration/-Persistenz;
- einfache Projektliste/Öffnen;
- strukturierter Fehlerpfad;
- minimaler JSON-Export;
- Backup-/Wiederherstellungs-PoC;
- Tests/Nachweise;
- ZIP-Publish-Vergleich.

### Explizit ausgeschlossen

- Requirement, Product, Blocker, Milestone, Decision, Risk, Release;
- Tag-/Referenzverwaltung;
- Dashboard;
- Diagramme;
- Ribbon;
- Markdown-Vorschau;
- GitHub-API;
- Cloud;
- Installer;
- automatischer Updater;
- generische Plugin-Architektur.

## Technische Reihenfolge

1. Lösungsgerüst erstellen;
2. SDK-/Paket-/Buildkonfiguration zentralisieren;
3. Architekturtests ergänzen;
4. minimale Projektdomäne implementieren;
5. Use Cases für Anlegen/Laden implementieren;
6. echte SQLite-Persistenz und Migration implementieren;
7. Integrations-Roundtrip nachweisen;
8. minimale WinForms-Shell/Editor ergänzen;
9. Logging/Fehlerkorrelation ergänzen;
10. versionierten JSON-Export ergänzen;
11. verifiziertes Backup/gestufte Wiederherstellung ergänzen;
12. Fault-Injection-Tests ergänzen;
13. Windows-CI-Qualitätsgate ergänzen;
14. Publish-Modelle vergleichen und internes Paket erstellen;
15. Nachweis-/PoC-Bericht erstellen.

## Definition of Done

- [ ] sauberer Checkout baut;
- [ ] alle automatisierten P1-Tests bestehen;
- [ ] Abhängigkeitsgates bestehen;
- [ ] Roundtrip mit echtem SQLite besteht;
- [ ] doppelter Schlüssel wird zurückgewiesen;
- [ ] Migration von leerer Datenbank funktioniert;
- [ ] gültiges Backup/Wiederherstellung funktioniert;
- [ ] manipuliertes Backup wird vor aktivem Ersatz zurückgewiesen;
- [ ] Rollback-Pfad getestet;
- [ ] Kernablauf per Tastatur bedienbar;
- [ ] DPI-Smoke-Checks dokumentiert;
- [ ] keine echten Benutzerdaten/Geheimnisse im Repository oder in Artefakten;
- [ ] Publish-Vergleich dokumentiert;
- [ ] Artefaktprüfsumme erzeugt;
- [ ] Architekturabweichungen und technische Schulden erfasst;
- [ ] Entscheidung getroffen: PoC-Code für `0.1.0` wiederverwenden/refaktorieren/verwerfen.

## Stoppregel

Keinen neuen Domänenbereich ergänzen, nur weil die Architektur ihn bereits beschreibt.

Wenn der vertikale Schnitt ein Problem offenbart, die Architektur korrigieren oder bewusst überarbeiten, bevor der Funktionsumfang erweitert wird.
