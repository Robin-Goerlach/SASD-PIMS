# SASD PIMS — Implementierungsbaseline

**Sprache:** [English](BASELINE.md) | Deutsch

> **Änderungskontrollnachweis (14. Dezember 2026):** Der [Architekturvorschlag CR-2026-12-14](../architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.de.md), der [fachliche Nachtrag](../requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md) und der [technische Nachtrag](../specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md) sind zur [Umfangsprüfung #5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5) dokumentiert. Sie ersetzen diese freigegebene Baseline nicht, aktivieren keinen Meilenstein und autorisieren keine Implementierung. Ein begrenztes lokales Aufgabenregister erfordert eine ausdrückliche Ausnahme vom Projektumfang; bestehende typisierte Referenzen sind der erste Integrationsweg.

**Baseline-ID:** PIMS-IMPLEMENTATION-BASELINE-2026-08  
**Status:** Freigegeben für `0.0.1-internal` und die Vorbereitung von `0.1.0`  
**Datum:** 7. August 2026  
**Ziel:** Kontrollierter Übergang von der Planung zur Implementierung

## 1. Zweck

Dieser Nachweis legt die Dokumente fest, die als Implementierungsgrundlage für den ersten vertikalen Schnitt und das anschließende Projektkatalog-Release `0.1.0` verwendet werden dürfen.

Die Quelldokumente behalten ihren ursprünglichen Dokumentstatus und Versionstext. Diese Baseline schreibt ihre Historie nicht um; sie dokumentiert, dass SASD sie vorbehaltlich der nachstehenden expliziten Abstimmungen als Arbeitsgrundlage für den genannten Implementierungsumfang akzeptiert.

## 2. Normative Quellen

| Priorität | Artefakt | Version | Rolle |
| ---: | --- | --- | --- |
| 1 | Lastenheft | 0.1 | Fachliche Zielsetzung, Anforderungspriorität, Abnahmeabsicht und Umfangsgrenzen |
| 2 | Pflichtenheft | 0.1 | Technische Auslegung, Test-IDs und Implementierungsrandbedingungen |
| 3 | Softwarearchitekturdokumentation | 1.0 | Systemgrenzen, Abhängigkeitsregeln, Qualitätsgates und Architekturentscheidungen |
| 4 | Entwicklungsroadmap | 0.1 | Release-Stufen und Reihenfolge; ändert keine Anforderungspriorität |
| 5 | Datenbank-/UI-/Testspezifikationen | 0.1 | Implementierungsnahe Definition für `0.0.1-internal` und `0.1.0` |

Die Repository-Pfade sind in [docs/README.de.md](../README.de.md) aufgeführt.

## 3. Baseline-Regeln

1. Das Lastenheft bleibt maßgeblich dafür, *was* erreicht werden muss.
2. Das Pflichtenheft darf das *Wie* präzisieren, aber keine MUSS-Anforderung des Lastenhefts abschwächen.
3. Architektur v1.0 ist die akzeptierte Zielarchitektur. Eine dokumentierte Architekturentscheidung ist nicht automatisch durch Code nachgewiesen.
4. Die Roadmap steuert ausschließlich die Reihenfolge. Eine einem späteren Vorabrelease zugeordnete Funktion verliert ihre ursprüngliche MUSS-/SOLL-/KANN-Priorität nicht.
5. Die P0-/P1-Spezifikationen modellieren bewusst nur den ersten Schnitt. Das Fehlen im physischen P1-Schema hebt keine MVP-Anforderung auf.
6. Widerspricht die Implementierung einem Baseline-Artefakt, wird entweder die Implementierung korrigiert oder die Baseline ausdrücklich geändert.
7. Kein neues Framework, keine neue Datenbank, Cloud-Abhängigkeit, kein Plugin-System und keine UI-Suite ohne nachgewiesenen Bedarf und Abhängigkeits-/ADR-Prüfung einführen.

## 4. Explizite Abstimmungen

### BL-R-001 — Unterstützte Plattform

**Entscheidung:** Die Implementierungsbaseline ist **Windows 11 x64**.

Das Repository-README erwähnte zuvor Windows 10/11. Dieser Text wird durch diesen Änderungssatz korrigiert. Windows-10-Kompatibilität kann später untersucht werden, ist aber keine zugesicherte Produkteigenschaft.

### BL-R-002 — Lizenz

**Entscheidung:** Das Repository veröffentlicht SASD PIMS derzeit unter der **Apache License 2.0**. Das README muss die Lizenz als tatsächlichen Repository-Sachverhalt benennen, nicht als zukünftige Entscheidung.

Drittanbieterpakete erfordern weiterhin eine individuelle Lizenz- und Wartungsprüfung.

### BL-R-003 — Anzahl externer Referenzen für Performancetests

Die Abnahmemenge des Lastenhefts fordert mindestens **20.000 Referenzen**, während der technische Referenzdatensatz im Pflichtenheft zuvor 10.000 nannte.

**Auflösung:** Performancetests müssen **mindestens 20.000 Referenzen** verwenden, damit der technische Test die fachliche Abnahmebaseline nicht unterschreitet.

Dies blockiert den vertikalen Schnitt nicht, da Anforderungen/Referenzen dort noch nicht physisch implementiert werden.

### BL-R-004 — Veröffentlichungsmodell

Frameworkabhängige gegenüber eigenständiger `win-x64`-Veröffentlichung bleibt eine nachweisbasierte Entscheidung für `0.0.1-internal`.

**Auflösung:** Beide Varianten vergleichen, Größe, Voraussetzungen und betriebliche Abwägungen dokumentieren; den Standard für `0.1.0` erst nach der Messung wählen. Portables ZIP bleibt die erste Paketierungsform. Ein Installer blockiert P1 nicht.

### BL-R-005 — Logging-Provider

Der Vertrag auf Anwendungsebene soll `Microsoft.Extensions.Logging` verwenden.

**Auflösung:** Der konkrete lokale Dateiprovider bleibt eine P1-Entscheidung. Serilog darf erst nach Lizenz-, Aktivitäts- und Abhängigkeitsprüfung übernommen werden. Application-/Domain-Code darf nicht von Serilog-Typen abhängen.

## 5. Bewusst offene Entscheidungen, die das Grundgerüst nicht blockieren

| ID | Entscheidung | Spätester Entscheidungszeitpunkt |
| --- | --- | --- |
| OD-P1-003 | Frameworkabhängiges oder eigenständiges Standardpaket | Ende von `0.0.1-internal` |
| OD-01-001 | Endgültige Semantik von Projektlebenszyklus/Archivierung/Löschung | Vor der Lebenszyklusfunktion von `0.1.0` |
| OD-01-002 | Genaue kontrollierte Vokabulare für Projekttyp/-bereich | Vor der Initialisierung der Referenzdaten von `0.1.0` |

Diese Entscheidungen dürfen nicht in UI-Ereignishandlern oder Persistenz-Mappings erraten werden.

### Aufgelöste P1-Implementierungsentscheidung

`OD-P1-001` wird vor der Implementierung des Project-Aggregats aufgelöst. P1-Projektschlüssel werden getrimmt, in kulturunabhängige Großschreibung normalisiert, auf 1–64 Zeichen aus `A-Z`, `0-9` und `-` begrenzt, beginnen und enden mit einem alphanumerischen Zeichen und enthalten keine aufeinanderfolgenden Bindestriche. Der normalisierte Wert wird gespeichert und auf Eindeutigkeit verglichen. Die Datenbankspezifikation enthält die Regel auf Persistenzebene.

`OD-P1-002` wird für P1 mit einem kleinen lokalen JSON-Lines-Provider hinter `Microsoft.Extensions.Logging.ILoggerProvider` aufgelöst. Er schreibt tägliche Dateien mit einer Aufbewahrungsfrist von 14 Tagen und erfasst bewusst keine Projektinhalte oder vollständigen lokalen Pfade. Serilog wird nicht eingeführt, da der P1-Loggingbedarf die zusätzliche Abhängigkeit nicht rechtfertigt; der Anwendungsvertrag bleibt providerneutral.

`OD-P1-003` wird am Ende von P1 zugunsten eines eigenständigen `win-x64`-ZIP als Standardpaket für `0.1.0` aufgelöst. Die gemessene P1-Veröffentlichung betrug 125,10 MiB eigenständig gegenüber 8,20 MiB frameworkabhängig. Das größere Paket wird für die interne/Local-first-Verteilung akzeptiert, weil es die separate .NET-Desktop-Runtime-Voraussetzung beseitigt. Die frameworkabhängige Veröffentlichung bleibt ein unterstütztes Evaluierungsergebnis, nicht das Standardartefakt.

### Aufgelöste 0.1-Implementierungsentscheidungen

`OD-01-001` wird für `0.1.0` als separates reversibles Archivkennzeichen aufgelöst. Archivierung entfernt ein Projekt aus dem normalen aktiven Katalog, ohne seine Stammdaten zu löschen; archivierte Projekte bleiben auffindbar und können reaktiviert werden. Die normale UI bietet keine physische Projektlöschung. Weitergehende Phasen-, Pausen- und Einstellungssemantik bleibt bis zum statusorientierten Meilenstein `0.2.0` zurückgestellt.

`OD-01-002` wird ohne Initialisierung eines unbelegten organisationsweiten Vokabulars aufgelöst. `0.1.0` speichert optionale, sprachneutrale Projekttyp- und Projektbereichscodes und validiert ihre stabile technische Syntax. Benutzer können Projekte anhand dieser Codes klassifizieren und filtern; kontrollierte Referenzdatenkataloge und deren Administration werden zurückgestellt, bis reale Katalognutzung das Vokabular liefert. Einfache Tags werden als normalisierte Relation und nicht als durch Trennzeichen getrennte Projektdaten gespeichert.

## 6. Freigegebener erster Implementierungsumfang

`0.0.1-internal` muss Folgendes nachweisen:

1. kontrollierter Start und Datenpfade;
2. Anlegen eines minimalen Project;
3. zentrale Validierung;
4. transaktionale Persistenz in echtem SQLite;
5. sauberes Beenden;
6. erneutes Öffnen/Laden nach vollständiger Rekonstruktion der Dienste;
7. minimaler versionierter JSON-Export;
8. verifiziertes Backup und gestufte Wiederherstellung;
9. negative Recovery-Tests;
10. strukturierte Diagnostik/Fehlerkorrelation;
11. DPI-/Tastatur-/Barrierefreiheitsbaseline;
12. reproduzierbare Build-/Test-/Paketierungsnachweise.

Alles andere bleibt außerhalb des vertikalen Schnitts, sofern es nicht für den Nachweis eines dieser Punkte erforderlich ist.

## 7. Änderungskontrolle

Änderungen an folgenden Punkten erfordern eine explizite Prüfung und normalerweise einen ADR oder Baseline-Nachtrag:

- Semantik von Projekt/Produkt/Anforderung/Aufgabe/Meilenstein/Release;
- Datenbanktechnologie oder Eigentümerschaft;
- Projektabhängigkeitsregeln;
- Persistenz-/Migrations-/Backup-Semantik;
- Kompatibilität öffentlicher Austauschformate;
- Sicherheits-/Vertrauensgrenzen;
- unterstützte Plattform;
- Release-/Update-Modell;
- verpflichtende externe Abhängigkeiten.

## 8. Baseline-Abschluss

Nach `0.0.1-internal` dokumentieren:

- welche Architekturentscheidungen tatsächlich nachgewiesen wurden;
- welche Annahmen sich nicht bestätigt haben;
- Erkenntnisse zu Schema/Migration;
- Erkenntnisse zur UI-Benutzbarkeit;
- Erkenntnisse zu Wiederherstellung/Fault-Injection;
- Paketierungsentscheidung;
- in `0.1.0` akzeptierte technische Schulden.

Das Ergebnis ist Implementierungsnachweis, kein Grund, einen weiteren allgemeinen Architekturband zu erstellen.
