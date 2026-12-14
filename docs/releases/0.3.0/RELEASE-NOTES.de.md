# SASD PIMS 0.3.0 – Versionshinweise

**Sprache:** [English](RELEASE-NOTES.md) | Deutsch

`0.3.0` ergänzt strukturierte Projektanforderungen und manuell gepflegte typisierte Referenzen.

- stabile projektlokale Anforderungsschlüssel;
- kontrollierte Muss-/Soll-/Kann-Priorität und unabhängiger Entscheidungsstatus;
- beibehaltene Entscheidungsbegründungen für zurückgestellte und abgelehnte Anforderungen;
- Quellenklassifikation und optionale Quellenreferenz;
- geordnete Abnahmekriterien mit optionalen Verifikationsreferenzen;
- Projekt- und Anforderungsreferenzen mit kontrollierten Typen;
- zentrale Validierung von HTTPS-, lokalen Pfad- und GitHub-URLs;
- Zurückweisung von Geheimnissen in Zielzeichenfolgen und Validierung vor dem Öffnen durch das Betriebssystem;
- lokale deutsche Oberfläche, Menüintegration, Barrierefreiheitsmetadaten und F1-Glossar;
- additive Migration von der veröffentlichten 0.2-Datenbank mit Sicherung vor der Migration.

PIMS ruft keine HTTPS-Ziele ab, kopiert keine Dokumente oder Chats, authentifiziert sich nicht bei Anbietern, verwaltet keine Aufgaben, prüft keine Links im Hintergrund und persistiert keinen Erreichbarkeitsstatus. Anforderungsbeziehungen, Suche und portabler Datenaustausch bleiben späteren Meilensteinen vorbehalten. Der JSON-Projektaustausch bleibt bei `1.1-internal`.
