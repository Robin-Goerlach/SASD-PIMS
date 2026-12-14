# SASD PIMS — Entscheidungsnotiz 0.2.0: Semantik der Projektsteuerung

**Sprache:** [English](DECISION-0.2.0-PROJECT-STEERING-SEMANTICS.md) | Deutsch

**Status:** Zur Implementierung freigegeben  
**Meilenstein:** `0.2.0 — Status, reviews and blockers`  
**Datum:** 2026-08-20

## Zweck

Diese Entscheidung legt die fachliche Semantik fest, die vor der Implementierung von `0.2.0` benötigt wird.

PIMS muss Lebenszyklus, Aktivität, Review-Aktualität, Blocker, Terminnähe und Archivierungszustand unterscheiden, statt sie in einem generischen Projekt-`Status` oder einem vagen Feld `Health` zusammenzufassen.

Die folgenden Entscheidungen sind für `0.2.0` verbindlich, sofern sie nicht durch eine spätere explizite Projektentscheidung geändert werden.

## 1. Projektphase

UI-Begriff: **Projektphase**

Kanonische Werte:

| ID | Deutsche Bezeichnung | Bedeutung |
|---|---|---|
| `Idea` | Idee | Eine Projektidee wird untersucht oder geklärt. |
| `Preparation` | Vorbereitung | Voraussetzungen, Umfang und Einrichtung werden vorbereitet. |
| `Execution` | Durchführung | Die eigentliche Projektarbeit wird durchgeführt. |
| `Validation` | Validierung | Ergebnisse werden geprüft, getestet oder abgenommen. |
| `Closure` | Abschluss | Finalisierung, Übergabe und Abschlussarbeiten finden statt. |

Die Phase beantwortet:

> Wo befindet sich das Projekt in seinem Lebenszyklus?

Sie beantwortet nicht, ob gerade jemand daran arbeitet.

Das Vokabular ist endlich und kontrolliert. Eine versionsverwaltete JSON-Ressource kann Beschriftungen, Hilfebeschreibungen, Reihenfolge oder Lokalisierung bereitstellen; Benutzer dürfen jedoch keine beliebigen Phasenwerte ergänzen.

## 2. Aktivitätszustand

UI-Begriff: **Aktivitätszustand**

Kanonische Werte:

| ID | Deutsche Bezeichnung |
|---|---|
| `NotStarted` | Noch nicht begonnen |
| `Active` | Aktiv |
| `Paused` | Pausiert |
| `Completed` | Abgeschlossen |
| `Cancelled` | Abgebrochen |

Der Aktivitätszustand beantwortet:

> Findet gerade Arbeit statt und in welchem allgemeinen Aktivitätszustand befindet sich das Projekt?

Projektphase und Aktivitätszustand sind unabhängig.

Beispiele:

- `Closure + Active` ist gültig, solange Abschlussarbeiten laufen.
- `Execution + Paused` ist gültig.
- `Completed` archiviert das Projekt nicht automatisch.
- Die Reaktivierung eines archivierten Projekts ändert seinen Aktivitätszustand nicht stillschweigend.

Ein generisches konfigurierbares Workflow-/Zustandsmaschinen-Framework ist für `0.2.0` nicht erforderlich.

## 3. Archivierungszustand

Die Archivierung bleibt unabhängig.

Archivierung bedeutet, dass das Projekt aus der normalen aktiven Katalogansicht entfernt wird, aber für späteren Zugriff erhalten bleibt.

Daher:

- `Archived != Completed`
- `Archived != Paused`
- `Archived != Cancelled`

Kein endgültiges Löschen wird eingeführt.

## 4. Review-Aktualität

Fakten persistieren:

- `LastReviewedAtUtc?`
- `NextReviewDueAtUtc?`

Keinen maßgeblichen `ReviewStatus` persistieren.

Ein abgeleitetes Codekonzept wie `ReviewFreshness` wird zur besseren Lesbarkeit empfohlen.

Erwartete abgeleitete Werte:

- `NotScheduled`
- `NotReviewed`
- `Current`
- `DueToday`
- `Overdue`

Der Wert wird aus den persistierten Daten und der aktuellen Zeit neu berechnet.

Begründung:

Ein persistierter Wert wie `Current` könnte nach Verstreichen des Fälligkeitsdatums stillschweigend veralten, ohne dass in die Datenbank geschrieben wurde.

`0.2.0` erfordert kein vollständiges Review-Historien-Subsystem.

## 5. Blocker

Ein Blocker ist ein konkretes Hindernis, das die Projektarbeit wesentlich behindert.

Mindestinformationen:

| Feld | Erforderlich |
|---|---|
| stabile Blockeridentität | ja |
| Projektidentität | ja |
| Summary | ja |
| Details | nein |
| CreatedAtUtc | ja |
| ResolvedAtUtc | nein |
| ResolutionNote | nein |

Ein Blocker ist offen, wenn `ResolvedAtUtc` null ist.

Die UI muss dem Benutzer zeigen, **wodurch das Projekt blockiert ist**, nicht nur `HasBlocker = true`.

Außerhalb des Umfangs von `0.2.0`:

- Zuständiger;
- Prioritätsmatrix;
- Teilaufgaben;
- Kanban-Workflow;
- Kommentare;
- Anhänge;
- Aufgabenverwaltungsfunktionen.

## 6. Zieldatum und Terminlage

Ein Projekt kann ein optionales **Zieldatum / TargetDate** haben.

PIMS leitet eine **Terminlage** ab.

Standardregeln:

| Bedingung | Darstellung |
|---|---|
| kein Zieldatum | neutral |
| mehr als 14 Kalendertage verbleibend | grün + Text `im Plan` |
| 1–14 Kalendertage verbleibend | gelb + Text `bald fällig` |
| heute fällig | gelb + Text `heute fällig` |
| Zieldatum verstrichen | rot + Text `überfällig` |
| Aktivitätszustand Completed oder Cancelled | neutral |

Die Farbe wird niemals ohne erläuternden Text oder gleichwertige barrierefreie Semantik gezeigt.

Die Terminlage bedeutet **ausschließlich Terminnähe**. Sie darf nicht als allgemeiner Projektzustandswert oder als Nachweis dafür dargestellt werden, dass der Umsetzungsfortschritt im Zeitplan liegt.

Farbe oder abgeleiteten Fälligkeitszustand nicht persistieren.

Der Schwellenwert von 14 Tagen ist für `0.2.0` bewusst festgelegt. Noch kein Konfigurations-Subsystem erstellen.

## 7. Kein generisches Projektzustandsfeld

Nicht einführen:

```text
Health = Green / Yellow / Red
```

Eine generische Zustandsfarbe ist zu mehrdeutig.

Wenn ein Benutzer qualitative Kommentare zum Projektzustand wünscht, gehören sie in die Projektdokumentation/Notizen statt in einen unerklärten persistierten Ampelwert.

## 8. Handlungsbedarf

Eine abgeleitete `NeedsAttention`-Projektion ist zulässig.

Für `0.2.0` besteht bei mindestens einer der folgenden Bedingungen Handlungsbedarf:

- Review ist überfällig;
- ein oder mehrere Blocker sind offen;
- Zieldatum ist überschritten.

Die UI sollte die konkreten Gründe anzeigen.

## 9. Menü und lokale Hilfe

PIMS sollte ein konventionelles Menü bereitstellen, damit wichtige Funktionen einen vorhersehbaren Platz haben.

Vorgeschlagene Anfangsstruktur:

```text
Datei
├─ Neues Projekt
├─ Exportieren
├─ Sicherung erstellen
├─ Sicherung wiederherstellen
└─ Beenden

Projekt
├─ Bearbeiten
├─ Archivieren
├─ Reaktivieren
└─ Als geprüft markieren

Ansicht
├─ Aktualisieren
├─ Archivierte Projekte anzeigen
└─ Aufmerksamkeit erforderlich

Hilfe
├─ PIMS-Hilfe (F1)
├─ Glossar
└─ Über SASD PIMS
```

Die genaue Platzierung darf für normale WinForms-Benutzbarkeit angepasst werden; jede Hauptfunktion muss jedoch über Menü oder ein gleichwertig offensichtliches primäres UI-Steuerelement auffindbar bleiben.

PIMS bleibt Local-first/Offline-first. Die Kernhilfe muss lokal mit der Anwendung ausgeliefert werden.

Drei Ebenen verwenden:

1. Tooltip;
2. kurze kontextbezogene Feldhilfe, wo sinnvoll;
3. lokale Hilfe/Glossar.

Die Hilfe muss die Unterscheidung zwischen folgenden Konzepten ausdrücklich erklären:

- Projektphase;
- Aktivitätszustand;
- Review-Aktualität;
- Blocker;
- Archivierung.

## 10. Dokumentation und Lesbarkeit des Quellcodes

Die bestehende Kommentierungsrichtlinie des Repositorys bleibt verbindlich.

Für diesen Meilenstein sind Kommentare besonders wertvoll bei:

- abgeleiteter Review-Aktualität;
- Berechnung der Terminlage;
- Unabhängigkeit von Archivierung und Aktivität;
- Nebenläufigkeit bei der Bearbeitung von Steuerungsinformationen;
- Blockerauflösung;
- Migration von `0.1.0`.

XML-Dokumentation für öffentliche Domain-/Application-APIs und `//`-Kommentare bevorzugen, die das Warum nicht offensichtlicher Logik erklären.

Triviale C#-Syntax nicht übermäßig kommentieren.

## 11. Umfangsgrenze

`0.2.0` darf Folgendes nicht einführen:

- generische Aufgabenverwaltung;
- Anforderungen;
- Produktlebenszyklus;
- Risiken;
- Entscheidungen;
- Meilensteine/Releases als verwaltete Domänenmodule;
- umfangreiche Dashboards/Diagramme;
- GitHub-/Anbieterintegration;
- Cloud-Synchronisierung;
- Plugin-Framework;
- konfigurierbare Workflow-Engine.

Das Ziel ist eine nützliche schlanke Projektsteuerungsschicht auf dem akzeptierten `0.1.0`-Katalog.
