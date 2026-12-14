# Codex-Meilensteinvertrag – 0.3.0

**Sprache:** [English](MILESTONE-0.3.0.md) | Deutsch

## Ziel

Strukturierte Projektanforderungen, geordnete Abnahmekriterien und manuell gepflegte typisierte Referenzen mit sicherer Validierung und sicherem Öffnen implementieren, ohne externe Inhalte zu kopieren oder Aufgaben-/Dokumentenverwaltung einzuführen.

## Verbindliche Semantik

Vor Änderungen am 0.3.0-Code `docs/implementation/DECISION-0.3.0-REQUIREMENTS-AND-REFERENCES.md` lesen. Die kontrollierten Vokabulare, Zugehörigkeitsregeln, Beschränkungen auf dasselbe Projekt, Schlüsselvergabe und Sicherheitsregeln sind verbindlich.

## Erforderlicher vertikaler Umfang

- Anforderungen im ausgewählten Projekt auflisten, anlegen, anzeigen und bearbeiten;
- unveränderliche projektlokale Anforderungsschlüssel;
- Priorität, Entscheidungsstatus/-begründung und Quelleninformationen;
- persistent geordnete Abnahmekriterien;
- Projekt- und Anforderungsreferenzen einschließlich Quellen- und Verifikationsreferenzen;
- zentrale Ziel-/Geheimnisvalidierung und kontrolliertes Öffnen durch das Betriebssystem;
- native WinForms-Menü-/Hilfe-/Tastatur-/Barrierefreiheits-/DPI-Integration;
- additive EF-Core-Migration `0.2.0 → 0.3.0`;
- Nachweise für Migration, Wiederöffnen, Wiederherstellung und Nebenläufigkeit mit echtem SQLite;
- reproduzierbares eigenständiges `win-x64`-ZIP und SHA-256.

## Umfangsgrenze

Keine Anforderungsbeziehungen/-importe, globale Suche, neuen Austauschverträge, Anhänge, kopierten Dokumente/Chats, Aufgaben, Workflow-Engines, Anbieter-APIs/-Authentifizierung, persistierte Erreichbarkeit oder Hintergrundprüfungen implementieren. 0.4.0 nicht beginnen.

## Abschlussgrenze

Einen sauberen Branch `codex/0.3.0` pushen und GitHub Quality verifizieren. Ohne ausdrückliche Freigabe weder nach `main` mergen, `v0.3.0` erstellen, ein GitHub Release veröffentlichen noch 0.4.0 beginnen.
