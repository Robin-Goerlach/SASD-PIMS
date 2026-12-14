# SASD PIMS — Lastenheft-Nachtrag: Projektwissen, Vorlagen und Werkzeugverknüpfungen

**Sprache:** [English](Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md) | Deutsch

| Merkmal | Wert |
| --- | --- |
| Änderungsantrag | CR-2026-12-14 / [Issue #5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5) |
| Stand | 14.12.2026 |
| Status | Fachlicher Änderungsvorschlag, zur Scope-Freigabe; kein Implementierungsnachweis |
| Grundlage | [Lastenheft v0.1](lastenheft-v0.1/documents/SASD-PIMS-Lastenheft-v0.1.md) |
| Herkunft | PIMS-Projektdiskussion über lange Chats, PDF-Archiv, Repository-Zuordnung, Requirements, Projektvorlagen, Tasks und agile Werkzeuge |
| Technische Ableitung | [Pflichtenheft-Nachtrag](../specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md) |
| Architektur | [Architektur-Nachtrag](../architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.de.md) |

## 1. Ziel und Grenzen

PIMS soll der zentrale, lokal nutzbare Einstiegspunkt in SASD-Projekte sein. Nach langer Projektpause soll der Anwender in wenigen Minuten den letzten belastbaren Stand, Entscheidungen, offene Fragen, Anforderungen und nächsten Schritte finden, ohne sämtliche Chats erneut lesen zu müssen. Informationen werden erschlossen und verknüpft, nicht pauschal repliziert. GitHub bleibt führend für Quellcode, freigegebene Lasten-/Pflichtenhefte, technische Dokumentation, Issues und Releases; das externe PDF-Archiv bleibt Quelle der vollständigen Gesprächsfassung. PIMS führt lokale Summaries, Anforderungskandidaten, Nachverfolgung und Projektinformationen. Der ChatGPT-Zugriff ist keine Betriebsbedingung.

Expliziter Nutzerwunsch: manuell erstellte PDF-Exporte und Chat-Summaries zentral erschließen, Repository-Zuordnung unabhängig vom Projektnamen, wiederkehrende Basisanforderungen in Vorlagen nutzbar machen und mindestens optionale HTTPS-Verknüpfungen auf agile Werkzeuge ermöglichen. Die nachfolgenden Detailfunktionen, Prioritäten und Ausbaustufen sind zur Prüfung vorgeschlagen. Muss/Soll/Kann gelten für den jeweiligen *freigegebenen* Ausbau, nicht rückwirkend für den aktuellen MVP.

## 2. Funktionale Anforderungen und fachliche Abnahme

| ID | Priorität | Anforderung | Prüffähiges Akzeptanzkriterium |
| --- | --- | --- | --- |
| LF-KNW-001 | Muss | Chats mit stabiler ID, Titel, Zeitangaben, Kategorie/Tags, Status und optionaler Original-URL projektbezogen erfassen; mehrere Projekte zuordnen. | Ein Chat ist ohne Kopie zwei Projekten zugeordnet, bleibt nach Umbenennung auffindbar. |
| LF-KNW-002 | Muss | Durchsuchbare, lokal gespeicherte Markdown-Summaries manuell erfassen und aktualisieren; Quellenstand, Erstellungsdatum und Bearbeitungsstand getrennt führen. | Ein Suchbegriff aus einer Summary findet den Chat; frühere Fassung und Quelle bleiben identifizierbar. |
| LF-KNW-003 | Muss | Chat-PDFs extern verlinken; mehrere Fassungen mit Archivdatum, optionaler Prüfsumme und konfigurierbarem Archivspeicherort dokumentieren. | Zwei Exporte desselben Chats bleiben getrennt zuordenbar; ein Archivumzug verändert die fachliche Identität nicht; fehlende Datei wird angezeigt. |
| LF-KNW-004 | Soll | Standardisierte Summary-Struktur unterstützen: Kurzfassung, Ziel, Themen, Erkenntnisse, Entscheidungen, Anforderungen, Architektur, Ideen, verworfene Ansätze und Gründe, offene Fragen, Aufgaben, Entwicklungsstand, nächste Schritte, Quellen und Projektbezüge. | Eine Summary mit unbekannten oder nicht belegten Informationen kennzeichnet diese statt sie zu erfinden. |
| LF-KNW-005 | Soll | Verwandte, vorhergehende und nachfolgende Chats sowie Konsolidierungsstand verknüpfen; bei Fortsetzung neue Summary-/PDF-Fassung erfassen. | Ein fortgesetzter Chat kann erneut als zu konsolidieren markiert werden; alte Quellen bleiben erreichbar. |
| LF-KNW-006 | Soll | Eine Wiederaufnahmeübersicht über Ziele, aktuellen belegten Stand, Entscheidungen, offene Fragen, Blockaden, unerledigte Aufgaben, nicht konsolidierte Anforderungen und nächste Schritte bereitstellen. | Übersicht zeigt Informationsstand, fehlende Quellen und Unbekanntes; Detailnavigation ist möglich. |
| LF-KNW-007 | Soll | Aus Summaries manuell oder später KI-gestützt Vorschläge für Erkenntnisse, Anforderungen, Entscheidungen, Risiken, offene Fragen und Aufgaben erfassen, prüfen und übernehmen. | Ein Vorschlag wird erst nach Bestätigung zum entsprechenden Fachobjekt; Ablehnung bleibt nachvollziehbar. |
| LF-REP-001 | Muss | Repository als eigenständige Ressource mit stabiler ID, Name, Anbieter, URL, Status und optionaler Provider-ID führen; Projekte und Repositories n:m zuordnen. | Projekt ohne Repo, Projekt mit zwei Repos und gemeinsam genutztes Repo sind möglich; SASD Research Notebook kann ein anders benanntes Repository (z.B. SASD Workbench) referenzieren. |
| LF-REP-002 | Soll | Wichtige Repo-Dokumente typisieren und sowohl bewegliche als auch versionsgebundene Bezüge (Branch/Tag bzw. Commit) hinterlegen; mehrere Repos, fremde und archivierte Repos unterstützen. | Ein Pflichtenheft-Link auf aktuellen Branch und ein historischer Commit-Link sind separat aufrufbar. |
| LF-REP-003 | Soll | Repo-Umbenennung/Archivierung, Teilprojekte und Projektbeziehungen ohne Verlust fachlicher Zuordnungen berücksichtigen. | Aktualisierung des Repo-Namens löst keine Projektkopie oder Linklöschung aus. |
| LF-RLB-001 | Muss | Zentrale Bibliothek wiederverwendbarer Anforderungen mit stabiler ID, Titel, Beschreibung, Begründung, Kategorie, Anwendbarkeit, Priorität, Akzeptanzkriterien und Verifikationsmethode bereitstellen. | Dieselbe Architekturregel wird einmal gepflegt und in zwei Vorlagen verwendet. |
| LF-RLB-002 | Muss | Projektanforderungen aus Bibliotheksfassungen mit Herkunft und projektspezifischer Konkretisierung übernehmen; funktionale, nichtfunktionale, technische, Sicherheits-, Datenschutz-, Betriebs-, Qualitäts-, wirtschaftliche, organisatorische, Forschungs- und Projektanforderungen unterscheidbar machen. | Projektlokaler Schlüssel bleibt stabil; Abweichung von einer Bibliotheksregel ist begründet, nicht auf andere Projekte übertragen. |
| LF-RLB-003 | Muss | Bibliotheksfassungen und Vorlagen versionieren; bestehende Projektanforderungen dürfen sich bei Bibliotheksänderungen nicht stillschweigend ändern. | Nach Freigabe v2 behält Projekt A v1; Vergleich und ausdrückliche Migration sind möglich. |
| LF-RLB-004 | Soll | Anforderungen projektübergreifend referenzieren und Beziehungen (benötigt, ersetzt, widerspricht, konkretisiert, dupliziert) dokumentieren; Nichtanwendbarkeit und Ausnahmen begründen. | Abweichung bleibt prüfbar; Verweise bleiben bei Projektarchivierung erhalten. |
| LF-RLB-005 | Soll | Entscheidungs-, Dokumentations-, Umsetzungs-, Verifikations- und Abnahmestand getrennt verfolgen; Spezifikationsabschnitt/Version, Issue, Testnachweis, Abnahme und Release verlinken. | Eine implementierte Anforderung ohne Verifikation wird nicht als abgenommen dargestellt; ein fehlender Lastenheftbezug ist sichtbar. |
| LF-RLB-006 | Soll | Projektübergreifende Anforderungsmatrix und Änderungsvergleich mit nachvollziehbaren Quellen bereitstellen. | Aus der Matrix kann zu Projektanforderung, Ausnahme, Nachweis und Version navigiert werden; unbekannt ist nicht erfüllt. |
| LF-RLB-007 | Soll | Freigegebene Anforderungsstände als Markdown bzw. kontrollierten Änderungsvorschlag für Lasten-/Pflichtenhefte exportieren. | Export enthält stabile IDs, Revisionen und Quellen; GitHub wird nicht ungefragt geändert. |
| LF-TPL-001 | Muss | Neue oder bestehende Projekte anhand auswählbarer versionierter Projektvorlagen und kombinierbarer Anforderungsprofile initialisieren; leeres Projekt bleibt möglich. | Ein Desktopprojekt erhält nach Vorschau nur bestätigte Anforderungen. |
| LF-TPL-002 | Soll | Vorlagenhierarchie (Basis, Software, Desktop, Technologie) und kombinierbare Profile (z.B. Offline, SQLite, Mehrsprachigkeit, Sicherheit, Backup) mit Dubletten- und Konflikterkennung unterstützen. | Mehrfach referenzierte identische Bibliotheksfassungen werden einmal übernommen; Versions-/Inhaltskonflikte erfordern ausdrückliche Auflösung. |
| LF-TPL-003 | Soll | Versionierte Vorlagenänderungen vergleichen und bestehende Projekte kontrolliert aktualisieren. | Vorschau zeigt Ergänzungen, Änderungen, Rücknahmen und Konflikte; keine stille Änderung. |
| LF-TPL-004 | Soll | Bestehendes Projekt selektiv als Vorlage speichern; allgemeine Anforderungen, Architektur-/Qualitäts-/Dokumentationsregeln und Akzeptanzkriterien übernehmen; projektspezifische Daten standardmäßig ausschließen. | Export enthält keine Chats, Repo-Links, historischen Nachweise, persönlichen Daten oder offenen Tasks ohne explizite Auswahl und Prüfung. |
| LF-TPL-005 | Kann | Repository-, Architektur-, Dokumentations-, Test-, CI/CD- und Release-Templates bzw. RDS referenzieren. | Vorlage verweist auf spezialisierte Generatoren; PIMS muss keinen Quellcodegenerator implementieren. |
| LF-TSK-001 | Soll | Begrenztes lokales Aufgabenregister als Scope-Erweiterung: stabile ID, Titel, Beschreibung, Projekt, Herkunft, Priorität, einfacher Status, optional Verantwortlicher, Zeitangaben und Ergebnisverweis. | Kleine lokale Forschungsprojekte bleiben ohne externes Werkzeug nutzbar. |
| LF-TSK-002 | Muss | Aufgaben und Anforderungen getrennt führen; Aufgaben können keiner, einer oder mehreren Anforderungen zugeordnet sein; eine Anforderung kann mehrere Aufgaben haben. | Abschluss aller Tasks ändert nicht automatisch Verifikation/Abnahme einer Anforderung. |
| LF-TSK-003 | Soll | Aufgabenabhängigkeiten und Projektübersicht einschließlich offener/blockierter Aufgaben, fehlender Zuordnungen und nächster Schritte abbilden. | Zirkuläre Abhängigkeit wird erkannt; Übersicht unterscheidet unbekannten externen Status von lokalem Status. |
| LF-TSK-004 | Soll | Wiederverwendbare Aufgabenvorlagen zu Anforderungen/Projektvorlagen und aus Chats ableitbare Aufgabenkandidaten unterstützen. | Vorschläge werden erst nach Prüfung aktiviert; erneute Übernahme erzeugt nicht ungefragt Dubletten. |
| LF-TSK-005 | Soll | Pro Projekt interne, externe, hybride oder deaktivierte Aufgabenverwaltung wählen können; je Aufgabe genau ein führendes System. | Extern geführter Status ist nicht unabhängig lokal editierbar, Herkunft und Stand sind sichtbar. |
| LF-INT-001 | Muss | Externe agile Werkzeuge mindestens als optionale, frei konfigurierbare HTTPS-Verknüpfung am Projekt hinterlegen und aus PIMS öffnen; keine API erforderlich. | Ein Kanban-Board ist mit zwei Klicks aus dem Projekt erreichbar; ohne Link oder Internet bleiben lokale Funktionen nutzbar. |
| LF-INT-002 | Muss | Anbieterunabhängige Links auf Boards, Epics, User Stories, Karten, Issues und bei Bedarf Meilensteine, Releases, Fehler, Tests speichern. | Projekt und Anforderung können unterschiedliche Ziele referenzieren; GitHub Projects, Jira oder selbstgehostete HTTPS-Tools benötigen keine Provider-Integration. |
| LF-INT-003 | Soll | Mehrere typisierte Werkzeuge pro Projekt und gemeinsame Nutzung eines Werkzeugs durch mehrere Projekte ermöglichen; Werkzeugtyp, Anbieter (optional), Titel, Basis-URL, Beschreibung, Aktivität und Hosting erfassen. | Zwei Projekte nutzen ein Werkzeug, besitzen aber verschiedene Board-Links; Deaktivieren löscht die Historie nicht. |
| LF-INT-004 | Soll | Projektcockpit bietet kontextbezogene Links zu Repo, Lasten-/Pflichtenheft, Chats/PDF, Aufgaben, agilem Board, Issue-Tracker, Tests, Releases, CI/CD und weiteren typisierten Werkzeugen. | Nur vorhandene Links werden angeboten; fehlende Links blockieren nicht. |
| LF-INT-005 | Kann | Nach gesonderter Freigabe URL-Vorlagen, lesende API-Adapter und kontrollierte Status-Snapshots ermöglichen. | Adapter ist optional; Zeitpunkt, Quelle und veralteter/fehlender Status sind sichtbar; Ausfall blockiert keine lokale Arbeit. |
| LF-INT-006 | Kann | Später externe Tasks auf explizite Benutzeraktion anlegen oder kontrolliert synchronisieren; bidirektionale Synchronisation nur nach gesondertem Scope-/ADR-Beschluss. | Vorschau, Bestätigung, Idempotenz, Konfliktbehandlung und eindeutige Schreibzuständigkeit sind nachgewiesen. |
| LF-INT-007 | Muss | Ziele validieren, nur sichere erlaubte Linktypen öffnen, keine Geheimnisse in URLs/Logs/Exports speichern und keine Projektdaten ungefragt übertragen. | Ungültige/gefährliche URI und eingebettete Zugangsdaten werden zurückgewiesen; keine automatische Netzabfrage beim Speichern oder Anzeigen. |
| LF-INT-008 | Muss | Lokale Datenhoheit, Offline-Betrieb, Backup/Restore, Suche und portable Referenzen auch mit neuen Fachobjekten erhalten. | Roundtrip- und Recovery-Test erhalten Zusammenfassungen, Versionen und Zuordnungen; externes Archiv und Fremdsystem bleiben als separate Sicherungsverantwortung erkennbar. |

## 3. Wiederverwendbare Inhalte und Beispiele

Erste Vorlagenkandidaten: SASD Basisprojekt, Software, Desktop (WinForms/WPF/Qt/JavaFX), CLI, Mobile, Web, API, Dienst, Bibliothek, Datenbank, Embedded, Infrastruktur, Forschung, historische Reproduktion, Security, Research Notebook und Rapid Development. Profile: Offline First, SQLite/MariaDB, Synchronisation, Mehrsprachigkeit, Cross Platform, Barrierefreiheit, Multi User, API, Plugin, Backup, Shared Hosting, minimale Abhängigkeiten. Nicht alle müssen initial ausgeliefert werden.

Beispiel für einen Bibliothekseintrag (kein bereits verbindlicher SASD-Standard): **SASD-ARCH-001 — Trennung von UI und Verarbeitungsschicht**, Muss-Kandidat, anwendbar auf Desktop/Web/Mobile/CLI. Fachlogik ist ohne GUI aufrufbar und testbar; Domain referenziert keine GUI-/DB-Frameworks; UI greift nicht unter Umgehung der Application-Schicht direkt auf Persistenz zu. Nachweis durch Architekturtest und Review. Ergänzende Kandidaten: definierte Abhängigkeitsrichtung, keine Zyklen, lange UI-Operationen nicht blockierend, Abbruch soweit sinnvoll, verständliche Fehler, getrennte Einstellungen, Tastatur/DPI, Austauschbarkeit der UI, Mehrsprachigkeit, SOLID soweit angemessen, dokumentierte Schnittstellen, minimale Abhängigkeiten, keine eingebetteten Secrets, Eingabevalidierung, Tests, Backup/Recovery und reproduzierbare Builds.

Aufgabenvorlagen hierzu können Architekturentwurf, Schichtstruktur, Schnittstellen, Architekturtests und Dokumentation vorschlagen; nicht ungeprüft erzeugen. Anforderungen und ihre langfristige Gültigkeit bleiben von kurzlebigen Aufgaben unabhängig.

## 4. Führende Systeme und Nichtziele

| Information | Führende Quelle |
| --- | --- |
| Chat-Volltext/PDF | Originalchat bzw. archivierter PDF-Stand |
| Chat-Summary, Projektzuordnung, Kandidaten, Register, Abnahmeentscheidung | PIMS |
| Freigegebene fachliche/technische Spezifikation | Versionierte GitHub-Dokumente |
| Lokaler einfacher Task (nur nach Scope-Freigabe) | PIMS |
| Externer Task/Board/Workflow | Externes agiles System (z.B. GitHub Issues/Projects, TaskHost, Kanban) |
| Implementierung, CI-Nachweis, Release-Artefakt | Repository, CI, Release-System |

Keine parallele editierbare Wahrheit. Bei Abweichung zwischen Register und freigegebenem Dokument ist der Konsolidierungskonflikt sichtbar; PIMS schreibt nicht ungefragt zurück. Keine vollständige Kanban-/Sprint-/Zeiterfassungs-/Tagesplanung, kein Issue-Tracker, DMS, automatische Vollarchivierung oder verpflichtender Cloudbetrieb. Kein automatischer vollständiger Zugriff auf ChatGPT-Projekte vorausgesetzt. Keine zweite unabhängige Requirements-Implementierung neben Reqloom: Übernahme/Wiederverwendung oder Ruhenlassen erst nach Abgleich und Entscheidung; TaskHost ebenfalls vor internem Task-Ausbau prüfen. Die bestehende Referenzfunktion (LF-REF-001/002) ist zuerst zu nutzen und zu erweitern, nicht parallel nachzubauen.

## 5. Ausbaureihenfolge und Scope-Klärung

1. Vorhandene Requirements/ExternalReferences und Exportfähigkeit prüfen; minimalen Board-HTTPS-Link und Repository-/Chat-Links nutzen, wo bereits unterstützt.
2. Chat-Summary, PDF-Referenzen, Repository-Zuordnung, Suche/Wiederaufnahme als erster eigenständig nützlicher Schnitt.
3. Bibliothek und einfache Vorlagen mit Versionsbindung; danach Kombination, Vergleich und Nachverfolgung.
4. Externe Task-Referenzen zuerst; lokale Minimal-Tasks und Task-Templates erst nach Freigabe der Abweichung von der bisherigen Aufgabensystemgrenze.
5. API, Statusabgleich, Volltext-PDF, semantische Suche/KI erst bei belegtem Bedarf und separater Sicherheits-/Architekturprüfung.

Dieser Nachtrag konkretisiert LF-PRO-006, LF-REQ-001–006, LF-REF-001/002, LF-SRH-001/002 und LF-EXP-001/002. Er schlägt bei LF-KNW und LF-TSK eine Erweiterung von Systemgrenzen, LA-003/AX-001 und bisheriger Task-Zuständigkeit vor, ohne diese vor Freigabe zu überschreiben. AX-002–009 bleiben bestehen, sofern nicht ausdrücklich später geändert. Stufen und Nummern der Alt-Roadmap werden nicht automatisch verändert.
