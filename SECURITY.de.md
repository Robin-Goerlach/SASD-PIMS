# Sicherheitsrichtlinie

**Sprache:** [English](SECURITY.md) | Deutsch

## Aktueller Unterstützungsstatus

SASD PIMS befindet sich derzeit in der Entwicklung vor der Implementierung bzw. Veröffentlichung.

Eine stabile Produktionsversion wird noch nicht unterstützt. In der Architektur beschriebene Sicherheitseigenschaften sind Entwurfsziele, bis sie implementiert und verifiziert wurden.

## Melden einer Schwachstelle

Für eine Schwachstelle, die Benutzer, Daten oder die Release-Infrastruktur gefährden könnte, **keinen** öffentlichen GitHub-Issue eröffnen.

Bevorzugtes Verfahren, sobald das Repository öffentlich ist:

1. GitHub Private Vulnerability Reporting aktivieren;
2. die Repository-Funktion **Security → Report a vulnerability** verwenden;
3. betroffene Version bzw. Commit, Schritte zur Reproduktion, Auswirkungen und gegebenenfalls vorgeschlagene Gegenmaßnahmen angeben.

Bis die private Schwachstellenmeldung aktiviert wurde, den Repository-Maintainer privat über dessen veröffentlichten GitHub-Kontaktweg kontaktieren. Vor dem ersten öffentlichen Release kann ein eigener Sicherheitskontakt ergänzt werden.

Keine echten PIMS-Datenbanken, Backups, Diagnosepakete oder persönlichen Dokumente anhängen, außer wenn dies ausdrücklich über einen privaten Kanal angefordert wurde und die Daten zuvor bereinigt wurden.

## Sicherheitsrelevante Bereiche

Besondere Sorgfalt ist erforderlich bei:

- Migration und Integrität von SQLite-Datenbanken;
- Backup und Wiederherstellung;
- Verarbeitung von Import-/Exportdaten;
- Dateisystempfaden;
- Öffnen externer URLs;
- optionalen Anbieteradaptern;
- Zugangsdaten und Tokens;
- Protokollierung und Diagnosepaketen;
- Update- und Release-Artefakten;
- Drittanbieterabhängigkeiten.

## Offenlegung

Das Projekt bestätigt berechtigte Meldungen, soweit angemessen, und veröffentlicht einen Sicherheitshinweis, wenn eine veröffentlichte Version betroffen ist.

Da das Produkt noch kein stabiles Release hat, werden derzeit keine Reaktionszeiten garantiert. Vor Version 1.0 sollten eine formale Tabelle unterstützter Versionen und ein Ziel für die Reaktionszeit auf Sicherheitsmeldungen ergänzt werden.
