# SASD PIMS – Roadmap

**Sprache:** [English](ROADMAP.md) | Deutsch

## Vorgeschlagene Erweiterung – CR-2026-12-14 (nicht eingeplant)

Siehe [Lastenheft-Nachtrag](requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md), [Pflichtenheft-Nachtrag](specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md) und [Architekturvorschlag](architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.de.md) ([#5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5)). Mögliche Reihenfolge nach Umfangs- und Codeprüfung: (1) vorhandene typisierte HTTPS-Referenzen für agile Boards/Issues wiederverwenden, (2) Chat-Zusammenfassungen/externe PDFs und eigenständige Repository-Zuordnungen, (3) Anforderungsbibliothek und versionsgebundene Vorlagen, (4) Aufgabenverknüpfungen und optionales begrenztes lokales Aufgabenregister nach ausdrücklicher Umfangsfreigabe, (5) später optionale Adapter, Statussynchronisierung, PDF-Suche und KI. Dieser Vorschlag ändert keine Release-Nummern, MVP-Verpflichtungen oder aktiven Meilensteine.

Diese Roadmap ist bewusst inkrementell aufgebaut. Sie darf nicht als Zusage verstanden werden, dass alle späteren Funktionen bereits implementiert sind.

## Detaillierte Planungsbaseline

Das detaillierte Planungsdokument ist unter [`planning/roadmap-v0.1/documents/SASD-PIMS-Entwicklungsroadmap-und-Dokumentationsplan-v0.1.md`](planning/roadmap-v0.1/documents/SASD-PIMS-Entwicklungsroadmap-und-Dokumentationsplan-v0.1.md) versioniert. Die Implementierungsbaseline und die P1-Spezifikationen in `baseline/`, `database/`, `ui/`, `testing/` und `implementation/` bestimmen den unmittelbaren Implementierungsstart.

## 0.0.1-internal – Vertikaler Architekturschnitt

**Ziel:** nachweisen, dass die Architektur einen vollständigen, testbaren Ablauf unterstützt.

Angestrebte Nachweise:

- Anwendung startet und beendet sich sauber;
- ein minimales Projekt lässt sich erstellen und validieren;
- Daten werden in SQLite persistiert und können erneut geöffnet werden;
- Protokollierung und benutzersichtbare Fehlerbehandlung sind vorhanden;
- minimaler Export funktioniert;
- Backup und gestufte Wiederherstellung funktionieren mit synthetischen Testdaten;
- automatisierte Unit-, Integrations- und Architekturtests laufen;
- ein reproduzierbares Release-Artefakt kann erstellt werden.

Nicht im Umfang:

- umfassende Benutzeroberfläche für den Projektkatalog;
- Anforderungsverwaltung;
- erweiterte Suche;
- Produktpipeline;
- Dashboards;
- externe API-Integration.

## 0.1.0 – Praktisch nutzbarer Projektkatalog

**Ziel:** erste Version, die für die Pflege lokaler Projektstammdaten nützlich ist.

Geplant:

- Projektliste;
- Projekt erstellen/bearbeiten/anzeigen;
- stabile Projektidentität;
- grundlegende Validierung;
- Archivierungs-/Deaktivierungssemantik, falls von der Anforderungsbaseline verlangt;
- zuverlässiges Wiederöffnen und Neustarten;
- grundlegender Zugang zu Backup/Wiederherstellung;
- nutzbares Tastatur- und DPI-Verhalten.

Nicht geplant:

- vollständiges Anforderungsmodell;
- vollständiges Portfolio/Dashboard;
- Produktlebenszyklus;
- komplexes Berichtswesen.

## 0.2.0 – Status, Reviews und Blocker

**Ziel:** schlanke Projektsteuerung unterstützen, ohne zum Aufgabenmanager zu werden.

Geplant:

- Projektstatus;
- Review- und Zustandsinformationen;
- Blocker und Aufmerksamkeitshinweise;
- fokussierte Statusansichten.

## 0.3.0 – Anforderungen und typisierte Referenzen

**Ziel:** die Grundlage für Rückverfolgbarkeit schaffen.

Geplant:

- strukturierte Anforderungen;
- Abnahmeinformationen;
- typisierte Referenzen auf Repositorys, Chats, Dateien, Dokumente und URLs;
- sicheres Öffnen und Validieren von Referenzzielen;
- manuelle Referenzen als Standardintegrationsmodell.

Keine verpflichtende Online-Anbieter-API.

## 0.4.0 – Suche, Rückverfolgbarkeit und portabler Datenaustausch

**Ziel:** gesammelte Informationen zuverlässig auffindbar und übertragbar machen.

Geplant:

- lokale Suche/Filterung;
- Navigation durch Beziehungen;
- versionierter Export;
- Importvorschau und Validierung;
- Konfliktbehandlung für unterstützte Importfälle.

## 0.5.0 – MVP

**Ziel:** den verbindlichen, für das MVP definierten Umfang vervollständigen und verifizieren.

Schwerpunkte:

- funktionale Vollständigkeit der verbindlichen MVP-Anforderungen;
- Vertrauen in Wiederherstellung und Migration;
- Baseline für Barrierefreiheit und DPI-Skalierung;
- Performancemessungen mit realistischen synthetischen Daten;
- Release-Dokumentation.

## 0.6.0 – Governance-Informationen

Geplante Ergänzungen, soweit weiterhin gerechtfertigt:

- Meilensteine;
- Entscheidungen;
- Risiken;
- unterstützende Ansichten und Rückverfolgbarkeit.

## 0.7.0 – Minimale Produktbeziehung

Die von der Domäne benötigte minimale Projekt-/Produktbeziehung einführen, ohne PIMS zu einer vollständigen Produktmanagementsuite zu machen.

## 0.8.0 – Funktional vollständige Beta

Funktionsstopp für den geplanten 1.0-Umfang. Der Fokus verlagert sich auf Fehler, Benutzerfreundlichkeit, Migration, Dokumentation, Barrierefreiheit, Performance und Wiederherstellung.

## 0.9.0 – Release Candidate

Keine neuen geplanten Funktionen. Ausschließlich Release-Qualifizierung.

## 1.0.0 – Stabiles Release

Einen erfolgreich abgenommenen Release Candidate übernehmen, ohne nicht validierte Funktionen in 1.0 einzuschleusen.

## Optionale Kandidaten nach 1.0

Nur bei gemessenem Bedarf und expliziter Entscheidung:

- umfangreicheres Berichtswesen;
- Diagramme;
- Markdown-Vorschau;
- Anbieter-Metadatenadapter, etwa für GitHub;
- erweiterte Import-/Exportformate;
- weitere wiederverwendbare SASD-UI-Komponenten;
- Updateautomatisierung.

Cloud-Synchronisierung, Teamzusammenarbeit, generisches Kanban, beliebige Plugin-Systeme und umfassende Aufgabenverwaltung sind keine impliziten Zusagen für die Zeit nach 1.0.
