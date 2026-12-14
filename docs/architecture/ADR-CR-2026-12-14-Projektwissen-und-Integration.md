# Architecture amendment / ADR candidate CR-2026-12-14 — Project knowledge, templates and external tools

**Language:** English | [Deutsch](ADR-CR-2026-12-14-Projektwissen-und-Integration.de.md)

**Status:** Proposed (scope/architecture review required; no implementation approval)  
**Date:** 2026-12-14  
**References:** [Issue #5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5), [functional requirements amendment](../requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md), [technical specification amendment](../specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md), [SAD Baseline 1.0](baseline-v1.0/documents/SASD-PIMS-Software-Architecture-Document-v1.0.md).

## Context and decision drivers

Project information is scattered across long chats, manually archived PDFs, independently named Git repositories, requirements and agile tools. Resuming work after an extended pause must be possible without rereading every old chat. Project templates should reuse recurring, verifiable engineering requirements. At the same time, there are risks of duplicate requirements and task management, a DMS/Kanban monolith and uncontrolled copies of external systems.

Existing baseline: .NET 10, WinForms, Application/Domain/Infrastructure, SQLite/EF Core, local-first, typed references, no mandatory providers. The baseline distinguishes Requirement and Task and excludes general task management. This decision remains in force for Kanban, issue tracking, sprints, time tracking and operational planning. A bounded local Task entity is a **proposed explicit exception**, not an already accepted architecture decision.

## Proposed architecture decisions

| Candidate | Proposed decision | Affected baseline / consequence |
| --- | --- | --- |
| CR-ADR-A | Local project memory: summaries and domain relationships in SQLite, complete chat PDFs external, manual intake without mandatory APIs. | SAD §§4,7,8,13; AX-003 remains in force for DMS/full archiving. Separate archive backup. |
| CR-ADR-B | Resource identity independent of project name and owner; explicit many-to-many associations for repositories, chats and tool instances if needed. Historical ref/revision binding. | SAD §§7,8,13; extend existing ExternalReference ownership rules only through reviewed migration/adapters. |
| CR-ADR-C | Domain requirements library and templates in the PIMS module, no second independent requirements core. Versioned definitions, project-local instances, explicit preview and apply. | SAD §§6–8; refines LF-PRO-006; existing Requirement keys unchanged. Review Reqloom concepts; no automatic adoption or retirement. |
| CR-ADR-D | External tasks and optional HTTPS links first; minimal internal tasks as a bounded scope candidate. Requirement/Task many-to-many; exactly one authoritative system per task. | SAD §§4,7,13,17; use LF-REF-001. LA-003/AX-001 require clarification before implementing internal tasks. Review TaskHost. |
| CR-ADR-E | Active integrations only after a separate ADR/PoC. Passive links require no provider SDKs, network probing mechanism or synchronization service. | SAD §13; AX-005 remains unchanged. |
| CR-ADR-F | Separate consolidation, implementation, verification and acceptance states; derived cockpit/traceability views, no separate authoritative project status. | SAD §§7,12,18; do not derive requirement acceptance from task status. |

These candidates are deliberately not numbered ADR-0093 onwards yet. After review, actually accepted decisions must be entered in the existing ADR/traceability/quality-gate registers; the 92 existing ADRs and their status counts remain unchanged until then.

## System context and logical components

```mermaid
flowchart LR
    UI[WinForms project cockpit]
    APP[Application Use Cases]
    DOM[Domain: Project, Requirement, Sources, Templates]
    INF[Infrastructure: EF Core, Safe Open, optional adapters]
    DB[(SQLite)]
    PDF[External PDF archive]
    GIT[GitHub: specification, code, issues, CI, releases]
    AGILE[External agile tool / Kanban]
    UI --> APP
    APP --> DOM
    INF --> APP
    INF --> DOM
    INF --> DB
    INF -. explicitly opened file .-> PDF
    INF -. explicit browser link .-> GIT
    INF -. explicit browser link .-> AGILE
```

Domain modules within the existing modular monolith: project catalog, knowledge/chat indexing, resources/references, requirements and templates, optional local task references/registry, governance and derived views. These are areas of responsibility, **not** a call for new projects, services, an event bus, plugin framework or separate databases.

- Domain holds identity, applicability, revisions, status invariants and relations; no WinForms/EF/provider/filesystem types.
- Application orchestrates Save/Link/Preview/Apply/Search/Review/Export/Open, controls transactions, validation and conflicts.
- Infrastructure implements persistence, migration/recovery paths, safe local paths and browser opening. Introduce provider ports only when an active adapter is approved.
- UI shows provenance, revisions, missing/stale data and sources; no domain or persistence logic.

## Information model, lifecycle and data ownership

```mermaid
erDiagram
    PROJECT ||--o{ PROJECT_CHAT : links
    CHAT ||--o{ PROJECT_CHAT : links
    CHAT ||--o{ SUMMARY_REVISION : contains
    CHAT ||--o{ PDF_REFERENCE : archives
    PROJECT ||--o{ PROJECT_REPOSITORY : links
    REPOSITORY ||--o{ PROJECT_REPOSITORY : links
    REPOSITORY ||--o{ DOCUMENT_REFERENCE : provides
    PROJECT ||--o{ PROJECT_REQUIREMENT : owns
    REQUIREMENT_DEFINITION ||--o{ DEFINITION_REVISION : versions
    DEFINITION_REVISION o|--o{ PROJECT_REQUIREMENT : origin
    TEMPLATE ||--o{ TEMPLATE_REVISION : versions
    TEMPLATE_REVISION ||--o{ TEMPLATE_REQUIREMENT : includes
    DEFINITION_REVISION ||--o{ TEMPLATE_REQUIREMENT : pins
    PROJECT ||--o{ PROJECT_TOOL : links
    EXTERNAL_TOOL ||--o{ PROJECT_TOOL : links
    PROJECT ||--o{ TASK_OR_REFERENCE : owns
    TASK_OR_REFERENCE ||--o{ TASK_REQUIREMENT : links
    PROJECT_REQUIREMENT ||--o{ TASK_REQUIREMENT : links
```

Logical target model, not approval of physical tables. Optionality and project ownership must be clarified in the technical specification; existing requirements may exist without a library definition. Generalize tool instances only when passive links are insufficient.

**Data ownership:** PIMS owns chat metadata/summary, project association, library, candidates, registry state and acceptance decision. The PDF export is the complete historical conversation source. GitHub documents are the approved specification. PIMS references the exact revision and makes drift visible. External tasks remain in the external system; a snapshot contains source, retrieval time, freshness and unknown state. No independent local editing of external status values. A task may exist without a Requirement; project association remains mandatory. All tasks being completed is not proof that a requirement is fulfilled.

**Version binding:** Approved definitions/templates and historical summary states are immutable logical revisions; an edit creates a new revision. Project requirements remain bound to the revision they used. Template graph without cycles, deduplication only for identical definition/revision, conflicting versions visible. Atomic preview/apply with explicit approval. A project copy contains no source URLs, personal data, chats or historical tests by default. Revision and reference history is not removed on archiving.

## Alternatives and trade-offs

| Alternative | Assessment |
| --- | --- |
| Import all chats/files into SQLite | Full-text convenience, but backup bloat, privacy and duplicate DMS development; not selected. |
| Links only, without local summaries | Very lean but little resumption/search benefit; insufficient for chat knowledge. |
| Separate Reqloom with synchronized requirements | Standalone product possible, but duplicate data ownership and integration effort. No parallel development for now; evaluate common domain logic only when need is demonstrated. |
| Full Kanban in PIMS | Scope expansion, workflows/time tracking and competition with TaskHost/GitHub; rejected. |
| External task management only | Minimal overhead; initially remains the default. Local minimal tasks are a possible addition for small offline projects. |
| Manual typed links first | Few dependencies, simple and robust; no live status data. Preferred first stage. |
| Active provider synchronization from the start | Offline/security/conflict overhead without demonstrated benefit; deferred. |

## Quality, security, migration and governance

- Local data ownership, no background fetch on display/search; explicit browser/file opening with central target policy. External data is untrusted; Markdown without active content, no secrets/full chat text in logs, URL and path validation, controlled archive-root changes.
- Version SQLite migrations and exchange formats separately, real data round trips, backup/restore and regression tests. References to external data are not backups of external data; keep archive paths portable, do not embed external files without request.
- Demonstrate layer separation through existing architecture tests; add acceptance tests AT-CR-* from the technical specification. Measure performance with realistic summary/requirement volumes, decide on FTS only afterwards.
- Do not assume automatic complete ChatGPT capture. AI suggestions optional, with provenance, review, cost/privacy assessment and no automatic acceptance. External API access only after a dedicated PoC/ADR (authentication/secrets, timeouts, data minimization, offline fallback, idempotency/write ownership).
- Approval points: scope exception for internal tasks, Reqloom/TaskHost alignment, resource and revision model, ArchiveRoot/backup strategy, status semantics, exchange format and roadmap. Do not silently change the active milestone; no code or schema change through this amendment.

## Traceability

CR-ADR-A → LF-KNW-001–007; B → LF-REP-001–003, LF-INT-003; C → LF-RLB-001–007, LF-TPL-001–005; D → LF-TSK-001–005, LF-INT-001–004; E → LF-INT-005–008; F → LF-KNW-006/007, LF-RLB-005/006, LF-TSK-002. Complete test mapping table in the technical specification amendment. Implementation status of all new candidates: not demonstrated. Existing functionality must be identified by code/test review, not inferred from this document.
