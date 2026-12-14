# SASD PIMS — Entscheidungsnotiz 0.3.0: Anforderungen und typisierte Referenzen

**Sprache:** [English](DECISION-0.3.0-REQUIREMENTS-AND-REFERENCES.md) | Deutsch

**Status:** Zur Implementierung freigegeben  
**Meilenstein:** `0.3.0 — Requirements and typed references`  
**Datum:** 2026-08-20

## Zweck

Diese Entscheidung legt die für 0.3.0 erforderliche Semantik von Requirement und ExternalReference fest. PIMS erfasst knappen Projektkontext und Herkunft, während externe Systeme für Aufgaben, Dokumente, Repositorys und Gespräche führend bleiben.

## Anforderung

Eine Anforderung gehört zu genau einem Projekt und hat eine stabile GUID sowie einen unveränderlichen, automatisch vergebenen projektlokalen Schlüssel `REQ-001`, `REQ-002` usw. Die Eindeutigkeitsbedingung der Datenbank für `(ProjectId, Key)` ist maßgeblich. Vergebene Nummern werden nie wiederverwendet; es gibt keine globale Anforderungssequenz.

Kontrollierte Prioritäten sind `Must`, `Should` und `Could`. `NotPlanned` ist keine Priorität.

Kontrollierte Entscheidungszustände sind `Proposed`, `Approved`, `Deferred` und `Rejected`. Neue Anforderungen beginnen als `Proposed`. `Deferred` und `Rejected` erfordern eine nicht leere Entscheidungsbegründung. Priorität und Entscheidungszustand sind unabhängig. Anforderungen werden in 0.3.0 nicht endgültig gelöscht.

## Abnahmekriterien

Ein AcceptanceCriterion hat `Id`, `RequirementId`, persistente `Sequence`, `Text` und optionale `VerificationReferenceId`. Jede `Must`-Anforderung hat mindestens ein Kriterium. Kriterien besitzen keinen Abschluss- oder Ausführungszustand und sind weder Aufgaben noch Testfälle.

## Quelle

Jede Anforderung hat einen kontrollierten SourceType: `Internal`, `Stakeholder`, `Regulatory`, `Research`, `ExistingSystem`, `External` oder `Other`. `SourceDate`, `SourceSummary` und `SourceReferenceId` sind optional. Eine Quellenreferenz muss zum selben Projekt gehören; sie darf eine gemeinsame Projektreferenz sein oder zu einer beliebigen Anforderung dieses Projekts gehören.

## Externe Referenzen

Kontrollierte ReferenceTypes sind `WebUrl`, `LocalFile`, `LocalDirectory`, `Document`, `Repository`, `GitHubRepository`, `GitHubIssue`, `GitHubPullRequest`, `ChatConversation`, `ExternalTask` und `SasdApplication`.

Jede ExternalReference hat eine erforderliche ProjectId und eine optionale RequirementId. Ohne RequirementId ist sie eine Projektreferenz; andernfalls eine Anforderungsreferenz im selben Projekt. Polymorphe `OwnerType`/`OwnerId` werden nicht verwendet. Verifikationsreferenzen folgen derselben Regel der Zugehörigkeit zum selben Projekt.

## Zielvalidierung und Öffnen

Die Zielvalidierung ist zentralisiert und testbar. HTTPS wird für Web-, Chat- und externe Aufgabenziele akzeptiert. Datei- und Verzeichnistypen erfordern absolute lokale Pfade. Document, Repository und SasdApplication verwenden ausschließlich die ausdrücklich genehmigten HTTPS-/lokalen Varianten. GitHub-Typen erfordern die passende GitHub-HTTPS-URL-Struktur.

Zugangsdaten in URL-Userinfo, typische geheimnistragende Query-Parameter und zuverlässig erkennbare Zugangsdatenpräfixe werden ausschließlich anhand der gespeicherten Zielzeichenfolge abgelehnt. Lokale Dateien und externe Seiten werden niemals auf Geheimnisse untersucht.

Jede Öffnungsaktion validiert erneut und delegiert dann an den normalen Handler des Betriebssystems. HTTPS-Ziele werden von PIMS nicht abgerufen. Fehlende lokale Ziele führen zu einer kontrollierten Meldung und werden niemals automatisch gelöscht.

## Explizite Nichtziele

0.3.0 ergänzt keine Anforderungsbeziehungen, Anhänge, Dokumentenspeicherung, Aufgabenverwaltung, Workflow-Konfiguration, Anbieter-Authentifizierung, Anbieter-APIs, automatische Linkprüfung, Hintergrundprüfung oder persistierten Erreichbarkeits-/Zustandsstatus.
