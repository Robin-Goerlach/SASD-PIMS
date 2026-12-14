# Screenshot- und Demokonzept

**Sprache:** [English](README.md) | Deutsch

Dieses Verzeichnis unterscheidet strikt zwischen **Entwurfskonzepten** und **verifizierten Screenshots implementierter Funktionen**.

`00-ui-concept-project-dashboard.png` ist ein generiertes Entwurfskonzept. Es darf im Repository-README nur angezeigt werden, wenn es eindeutig als Konzept und nicht als Implementierungsnachweis gekennzeichnet ist.

Echte Produkt-Screenshots dürfen erst ergänzt werden, wenn die entsprechende Funktion tatsächlich funktioniert.

## Grundsätze

- ausschließlich synthetische Demoprojektdaten verwenden;
- keine persönlichen Dokumente, Chats, Tokens, Dateisystempfade oder echten Kunden-/Projektinformationen zeigen;
- keine Entwurfsskizze als implementierte Funktion ausgeben;
- Konzeptbilder müssen einen Dateinamen nach dem Muster `00-ui-concept-*` und eine ausdrückliche Konzeptbeschriftung verwenden;
- verifizierte Screenshots müssen die tatsächliche Anwendung zeigen;
- einheitliche Fenstergröße und Windows-Skalierung beibehalten;
- PNG für statische UI-Screenshots bevorzugen;
- bewusst zuschneiden, aber ausreichend Fensterrahmen und Bedienelemente für den Kontext erhalten;
- aussagekräftige Alternativtexte im README und in der Dokumentation bereitstellen;
- veraltete Screenshots aktualisieren oder entfernen, wenn sich die UI wesentlich ändert.

## Aktuelles Konzeptbild

| Datei | Status | Zweck |
| --- | --- | --- |
| `00-ui-concept-project-dashboard.png` | Entwurfskonzept | Nur visuelle Orientierung; enthält Funktionen späterer Roadmap-Stufen |

Das Konzept ist **nicht verbindlich**. Insbesondere stellt der menübandartige Befehlsbereich keine Genehmigung für eine Ribbon-Abhängigkeit oder ein externes UI-Framework dar.

## Geplante verifizierte Screenshots

| Datei | Früheste Version | Inhalt |
| --- | --- | --- |
| `01-project-catalog.png` | 0.1.0 | Hauptprojektliste mit synthetischen Projekten |
| `02-project-editor.png` | 0.1.0 | Projekt anlegen/bearbeiten |
| `03-status-review.png` | 0.2.0 | Status-/Review-Ansicht |
| `04-requirements.png` | 0.3.0 | Anforderungsliste/-details |
| `05-references.png` | 0.3.0 | Typisierte Repository-/Chat-/Dokumentenreferenzen |
| `06-search.png` | 0.4.0 | Such-/Filterergebnis |
| `07-import-preview.png` | 0.4.0 | Sichere Importvorschau |
| `08-backup-restore.png` | 0.5.0 | Verifizierter Backup-/Wiederherstellungsablauf |

Diese Namen sind reservierte Platzhalter. Die Dateien selbst sollten erst existieren, wenn die Screenshots wahrheitsgemäß aufgenommen werden können.

## Haupt-Screenshot im README

Erst einen zentralen Screenshot ergänzen, wenn `0.1.0` so stabil ist, dass das Hauptfenster das beabsichtigte Produkt repräsentiert.

Empfohlen:

- 1400–1800 px Breite;
- 16:9 oder ähnliches Querformat;
- 100 % oder 125 % DPI-Skalierung;
- ein realistischer, aber synthetischer Datensatz;
- keine fest in den Screenshot eingebetteten Anmerkungen, sofern die Dokumentation sie nicht benötigt.

## Demo

Nach `0.1.0` eine kurze Demo von 15–30 Sekunden erwägen, die Folgendes zeigt:

1. Projektkatalog öffnen;
2. ein synthetisches Projekt anlegen;
3. speichern;
4. schließen und erneut öffnen oder zur Liste zurückkehren;
5. das persistierte Ergebnis zeigen.

Ein kleines GIF nur bevorzugen, wenn Dateigröße und Lesbarkeit des Textes akzeptabel bleiben. Andernfalls ein kurzes MP4 in einem GitHub Release bereitstellen und im README statische Screenshots verwenden.

Spätere Demos sollten funktionsbezogen sein, statt ein langes Marketingvideo zu bilden.

## Barrierefreiheit

Jeder in Markdown eingebettete Screenshot sollte einen hilfreichen Alternativtext besitzen. Wichtige Produktinformationen dürfen niemals ausschließlich über den Screenshot verfügbar sein.
