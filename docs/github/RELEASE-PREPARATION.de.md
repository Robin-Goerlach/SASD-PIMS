# Release-Vorbereitung

**Sprache:** [English](RELEASE-PREPARATION.md) | Deutsch

## Versionierung

Semantic Versioning als öffentliches Versionsvokabular verwenden.

Vor 1.0:

- `0.0.1-internal` – Architekturnachweis, kein unterstütztes Produkt;
- `0.1.0` ... `0.7.0` – inkrementelle Funktionalität vor 1.0;
- `0.8.0` – Beta / Ziel der funktionalen Vollständigkeit;
- `0.9.0` – Release Candidate;
- `1.0.0` – stabile Baseline.

Kein separates Marketing-Versionierungsschema einführen.

## Empfehlung zur initialen Paketierung

Für die ersten internen und 0.x-Releases das einfachste reproduzierbare Windows-Artefakt bevorzugen:

- eigenständiger `win-x64`-Publish;
- zunächst ZIP-Paket;
- SHA-256-Prüfsumme;
- Versionshinweise;
- Drittanbieterlizenzinventar;
- SBOM, sobald Abhängigkeiten/Build-Werkzeuge dies praktikabel machen.

Einen Installer erst hinzufügen, nachdem sein Installations-/Update-/Rollback-Verhalten als notwendig erwiesen und getestet wurde. Den ersten vertikalen Schnitt nicht von der Wahl eines Installer-Frameworks abhängig machen.

## Release-Inhalte

Erwartete Release-Struktur:

```text
SASD-PIMS-v0.1.0-win-x64.zip
SASD-PIMS-v0.1.0-SHA256SUMS.txt
SASD-PIMS-v0.1.0-SBOM.spdx.json        # when enabled
RELEASE-NOTES-v0.1.0.md
THIRD-PARTY-NOTICES.txt
```

Niemals paketieren:

- entwicklerlokale Datenbanken;
- Protokolle;
- Diagnosepakete;
- Sicherungsdateien;
- `.env`-Dateien;
- Tokens;
- benutzerspezifische Konfiguration.

## Release-Gate

Ein Release Candidate muss die zutreffende Definition of Done des Meilensteins sowie Folgendes erfüllen:

- sauberer Build vom Release-Commit;
- automatisierte Tests bestanden;
- Datenbankmigrationstests bestanden, falls Schemaänderungen vorliegen;
- Backup-/Wiederherstellungstests bestanden;
- Import-/Export-Kompatibilitätstests bestanden, falls Formate geändert wurden;
- Sicherheits-/Abhängigkeitsprüfung durchgeführt;
- Version und Änderungsprotokoll aktualisiert;
- README behauptet keine nicht implementierten Funktionen;
- Benutzer-/Wiederherstellungsdokumentation entspricht tatsächlichem Verhalten;
- Screenshots verwenden synthetische Daten;
- Release-Artefakt per Smoke-Test in sauberer Windows-Umgebung geprüft;
- Artefaktprüfsummen erzeugt und verifiziert.

## GitHub-Release-Ablauf

1. Meilenstein abschließen;
2. Umfang einfrieren;
3. [`CHANGELOG.md`](../../CHANGELOG.de.md) aktualisieren;
4. Version aktualisieren;
5. Qualitäts-/Wiederherstellungs-/Migrationstests ausführen;
6. Release-Artefakte bauen;
7. Prüfsummen und SBOM/Drittanbieterhinweise erzeugen;
8. Artefakte per Smoke-Test prüfen;
9. signierten Tag erstellen, wenn Signierung verfügbar ist und betrieblich gepflegt wird;
10. GitHub Release aus dem Tag erstellen;
11. interne/Alpha-/Beta-/RC-Builds vor 1.0 entsprechend kennzeichnen;
12. Artefakte und Versionshinweise anhängen;
13. Download-/Installations-/Ausführungspfad verifizieren.

## Codesignierung

Windows-Codesignierung ist für breite externe Verteilung wünschenswert, da unsignierte ausführbare Dateien Vertrauens-/SmartScreen-Hürden verursachen können.

Codesignaturzertifikate können jedoch Kosten und betriebliche Schlüsselverwaltungsanforderungen verursachen. Bei der derzeitigen Nullbudgetvorgabe Codesignierung nicht zum Blocker für interne PoC-Builds machen. Vor öffentlicher 1.0-Verteilung neu bewerten.

## Updatemechanismus

Im vertikalen Schnitt keine automatischen Updates einführen.

Ein späterer Updatemechanismus muss nachweisen:

- Verifikation authentischer Artefakte;
- Kompatibilität der Anwendungs-/Datenversion;
- Sicherung vor Migration;
- Rollback-Verhalten;
- Wiederherstellung bei Fehlern;
- keine stillschweigende Herabstufung von Daten.

Bis dahin ist die explizite manuelle Release-Installation sicherer.
