# Drittanbieterhinweise – 0.0.1-internal

**Sprache:** [English](THIRD-PARTY-NOTICES.md) | Deutsch

Dieses Inventar erfasst direkte Laufzeit- und Testabhängigkeiten. Transitive Pakete stammen aus diesen Abhängigkeitsfamilien und sind im NuGet-Restore-Graph verfügbar, der mit `dotnet package list --project Sasd.Pims.slnx --include-transitive` erzeugt wird.

| Paket / Werkzeug | Version | Verwendung | Lizenz | Quelle / Austauschpfad |
| --- | --- | --- | --- | --- |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.10 | SQLite-ORM/-Provider | MIT | Microsoft/NuGet; Austausch nur durch freigegebene Persistenzentscheidung |
| Microsoft.Extensions.Logging | 10.0.10 | Logging-Abstraktionen für UI-Komposition | MIT | Microsoft/NuGet; .NET-Logging-Abstraktion |
| Microsoft.Extensions.Logging.Abstractions | 10.0.10 | Logging-Vertrag der Anwendungsschicht | MIT | Microsoft/NuGet; .NET-Logging-Abstraktion |
| SQLitePCLRaw.lib.e_sqlite3 | 2.1.12 | Gepatchte native SQLite-Binärdatei | Apache-2.0 | SQLitePCLRaw/NuGet; anstelle der verwundbaren transitiven nativen Binärversion 2.1.11 festgelegt |
| xunit.v3 | 3.2.2 | Nur automatisierte Tests | Apache-2.0 | xUnit/NuGet; reine Testabhängigkeit |
| actions/checkout | v7 | Nur CI-Quellcode-Checkout | MIT | GitHub Actions; nur Build |
| actions/setup-dotnet | v6 | Nur CI-SDK-Einrichtung | MIT | GitHub Actions; nur Build |

Die Anwendung selbst steht unter Apache License 2.0; siehe `LICENSE`.
