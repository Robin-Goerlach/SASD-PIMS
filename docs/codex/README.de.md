# Codex-Projektanweisungen für SASD PIMS

**Sprache:** [English](README.md) | Deutsch

Dieses Paket enthält ausschließlich Repository-relevante Codex-Anweisungen. Es enthält **keine** Paketmanifeste, Dateiinventare oder ausschließlich für den Transport bestimmten Metadaten, die für Git vorgesehen wären.

## Dateien

```text
AGENTS.md
docs/codex/
├── README.md
└── FIRST-TASK-0.0.1.md
```

## Anwenden

Den ZIP-Inhalt in das Stammverzeichnis des Repositorys `SASD-PIMS` kopieren.

Anschließend prüfen:

```bash
git status -sb
git diff --check
git diff -- AGENTS.md docs/codex/
```

Vorgeschlagener Commit:

```text
chore(agent): add Codex repository instructions
```

Beim Anwenden dieses Pakets die vorhandenen Projektbaselines nicht verändern.

## Pflege

`AGENTS.md` enthält die vollständige derzeit geplante Meilensteinfolge von `0.0.1-internal` bis `1.0.0`.

Bei der Abnahme einer Release-Stufe sollte normalerweise nur der Abschnitt **Current active milestone** geändert werden. Die Roadmap-Zusammenfassung sollte sich nur bei einer formalen Überarbeitung der zugrunde liegenden Roadmap ändern.

Codex-Aufgaben sollten klein bleiben. Jeweils eine geprüfte Aufgabe bzw. einen Issue bevorzugen und Codex innerhalb des Repositorys bauen, testen und debuggen lassen, bevor ein Commit angefordert wird.
