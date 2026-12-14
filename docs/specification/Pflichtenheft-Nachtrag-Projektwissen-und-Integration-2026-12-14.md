# SASD PIMS — Technical specification amendment: Project knowledge, templates and tool links

**Language:** English | [Deutsch](Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md)

**Date:** 2026-12-14 · **Status:** Technical change proposal / not approved for implementation · **Change:** CR-2026-12-14 ([#5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5))

Basis: [functional requirements amendment](../requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md), [technical specification v0.1](pflichtenheft-v0.1/documents/SASD-PIMS-Pflichtenheft-v0.1.md), [architecture amendment](../architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.md). Existing Project/Requirement/ExternalReference use cases, security, migration and export contracts remain authoritative; the following entities are logical candidates, not an approved physical schema change.

## 1. Technical implementation

| Area | Proposed solution |
| --- | --- |
| Chat | Chat with stable ID, normalized ProjectChat association (many-to-many), optional ChatRelations, time/status fields and tags. SummaryRevision with Markdown, source revision, revision number, capture date, review flag; consolidated revision separate from latest revision. No mandatory full transcript. |
| PDF | ArchiveRoot (locally configurable), ArchiveReference with relative path, chat ID, version number, export date, optional SHA-256, size/verification status. No automatic copy or move. Indicate missing/inaccessible file; explicit verification, no unsolicited search. Continue to support old absolute local ExternalReferences. |
| Repositories | RepositoryResource and ProjectRepository many-to-many; optional provider/remote ID, URI validation; do not derive from project name. DocumentReference references resource and path plus ref type (branch, tag, commit), alternatively external URL. Commit reference immutable; branch/tag can change. |
| Sources | Extend existing ExternalReference/RequirementSource or reference shared resources; optionally link chat/summary revision, PDF page or document/commit reference. No parallel general link store. Do not abolish existing project-local reference ownership without migration. |
| Library | RequirementDefinition and immutable approved DefinitionRevision; ProjectRequirement remains existing project-local entity with stable identifier, references a specific library revision and holds its own refinement/deviation. Independent status dimensions. Test/acceptance criteria, verification and acceptance with date and evidence. |
| Templates | ProjectTemplate, TemplateRevision, TemplateRequirement (reference to DefinitionRevision), optional parent/profile references. Composition as an acyclic graph; versions and IDs explicit. New revision instead of overwriting published template. Preview computes union, detects conflicts and shows diff. Apply transactional and explicit, without silent updates. |
| Tasks | After scope ADR: LocalTask with project association, status, priority, optional responsibility, origin/result, date; ExternalTaskReference with authoritative system and external ID/URL, optional read-only status snapshot. Common domain association through TaskRequirement many-to-many; task without requirement allowed. No automated requirement acceptance. |
| Task templates | TaskTemplateRevision, association with template/requirement definition, preview and explicit adoption; traceable provenance; idempotent reapplication. |
| Tools | Initially use existing ExternalReference model for Project/Requirement links (add board, epic, story, issue etc. semantics if necessary). Later ExternalToolResource and ProjectTool many-to-many for shared instances; project-specific target URL, optional provider, category and activity state. A task/project may have different targets. No provider SDK for simple links. |

Project, Product, Requirement, Task, Milestone, Release, Decision, Risk remain distinct domain concepts. Project association is required for project-related instances; global definitions and resources may exist independently. Referential integrity, archiving, protection against deletion of historical versions and conflict checking must be handled centrally in Domain/Application. Cross-project links must not cause uncontrolled changes to other projects.

## 2. UI and workflows

- Project cockpit: status, as-of date/review, objectives, last consolidated chat summary, open questions/blockers, next steps, requirements with consolidation state and optional local/external tasks. Open links to repository, specifications, PDF archive, agile board, issues, CI, tests and releases in context.
- Chat intake: title/date/source, project(s), paste summary, select PDF file and optionally calculate hash; status and version visible. Summary template as editable Markdown text; do not automatically load or render external content. Full-text search across locally stored summaries; PDF content index optional later.
- Requirements triage: review extracted/manual candidates, mark duplicate/conflicting statements, retain source revision, link existing requirement or create new one. Consolidated means documented/reconciled, not implemented.
- Template wizard: select empty project or template/profile, display required and optional entries, resolve conflicts, justify deviations, confirm adoption. Selectively export existing project as a template, excluding project-specific/sensitive content by default.
- Tasks/tools: board link even without tasks; open links at project and Requirement level; show status source/date or unknown for external task. Internal/external/hybrid/disabled mode configurable without data loss when switching. No Kanban editor.
- Resumption: derive a dated view/Markdown overview from current domain data and summaries; clearly mark missing or stale information. No AI required.

## 3. Interfaces and data ownership

PIMS is authoritative for local registry data and approved local decisions/acceptance; GitHub is authoritative for versioned functional and technical specification, source code, issues and releases. Specification reference contains at least document ID/URI, version/commit and optional section/Requirement ID. Different revisions or deviations are shown as pending reconciliation. Export generates controlled Markdown change proposal with stable IDs and revisions; no automatic commit. CI/test system remains authoritative for technical evidence. External task remains authoritative in the external system; a local cache is only a read-only snapshot with time, source and freshness marker.

Integration stages:
1. Manual HTTPS links through existing Safe Open use case, without network probing.
2. Typed references and associations with requirements/tasks; tool instance only on demonstrated need.
3. Configurable URL templates with safe parameter encoding.
4. Separately approved read-only adapter, bounded responses, timeout/cancellation, explicit retrieval and offline fallback.
5. Controlled creation of external tasks with preview, confirmation and idempotency; synchronization only with separate conflict/authorization decision.

No parallel provider/task status, no jointly writable external database. Review Reqloom and SASD-TaskHost-Local for actually reusable domain logic/contracts before creating new code; no coupling to their UI or database.

## 4. Persistence, search and security/quality requirements

SQLite/EF Core, additive migration-safe extensions; retain existing IDs, history and references. Before migration, verified backup, atomic application, error message and recovery according to baseline. Extend export/import format only after schema/compatibility review: fully represent references, revision bindings, relationships and status sources; mark local paths as machine-local. Do not automatically embed external PDFs in JSON/database backup; document separate archive backup. Show unknown or unresolvable resources in import preview; do not overwrite data without review. Bound search, paginate, filter by project/type/status; FTS/semantic search only as needed. Cross-project matrix is a derived view, not duplicate data storage.

Validate HTTPS links using existing central policy; no embedded credentials, secret parameters, unsafe schemes or unchecked shell arguments; explicit opening only via OS browser, no background fetch. Validate local archive paths against valid configured roots/allowed targets, prevent traversal and unexpected path redirection. Treat Markdown as untrusted content, no scripts or automatic remote resources. No chat/PDF content, credentials or sensitive target URLs in logs; selective and data-minimizing audit. Adapter credentials later through approved OS secret storage, not in SQLite/export. All core functions remain usable without network and provider account. New UI respects keyboard, DPI, screen reader fundamentals and existing localization.

## 5. Traceability and acceptance plan

Test IDs are proposals; all the following tests are **open**, not to be interpreted as passed. They supplement existing AT-F-REQ/PRO/REF/SRH/EXP/SEC, not replace them. The respective acceptance criteria of the functional requirements amendment apply individually in addition.

| Test ID | Functional requirement ID | Test procedure / expected evidence |
| --- | --- | --- |
| AT-CR-KNW-01 | LF-KNW-001, 002, 005 | Real SQLite: associate chat with multiple projects, save second revision, link previous and subsequent chats, search, reload, retain consolidation state. |
| AT-CR-KNW-02 | LF-KNW-003 | Two PDF exports, root change, missing file, tampered checksum, negative traversal test; no unwanted copy. |
| AT-CR-KNW-03 | LF-KNW-004, 006, 007 | UI: summary standard, unsubstantiated status, resumption drilldown and candidate adoption only after confirmation. |
| AT-CR-REP-01 | LF-REP-001, 003 | Repository many-to-many, different name, project without repository, subproject, archive/rename without loss; reload/export. |
| AT-CR-REP-02 | LF-REP-002 | Open movable branch/tag reference and historical commit link separately; reject invalid ref/URI. |
| AT-CR-RLB-01 | LF-RLB-001, 002, 003 | Library/project requirement, pin version, refinement, old revision unchanged; Project A/B independent. |
| AT-CR-RLB-02 | LF-RLB-004, 005, 006 | Cross-project relation, exception, independent status dimensions, missing specification/evidence visible, matrix drilldown. |
| AT-CR-RLB-03 | LF-RLB-007 | Reproducible Markdown export with IDs/revisions/sources, no remote write operation. |
| AT-CR-TPL-01 | LF-TPL-001, 002 | Empty project and combined template, duplicate, conflicting version and cycle; preview/cancel/atomic apply. |
| AT-CR-TPL-02 | LF-TPL-003, 004 | Template diff, explicit upgrade, old project revision intact; selective extraction without sensitive data. |
| AT-CR-TPL-03 | LF-TPL-005 | Link to RDS/repository/CI template without built-in generator. |
| AT-CR-TSK-01 | LF-TSK-001, 002, 003 | Task without requirement and many-to-many; status, dependency/cycle, history, no automatic acceptance on task completion. |
| AT-CR-TSK-02 | LF-TSK-004, 005 | Controlled adoption of candidate/task template, reapplication without duplicates; external status change not locally editable, mode switch preserves data. |
| AT-CR-INT-01 | LF-INT-001, 002, 003, 004 | Board link and direct issue/story links of multiple providers, shared instance; project cockpit remains usable without link/offline; no API call. |
| AT-CR-INT-02 | LF-INT-005, 006 | Only if approved: fake adapter, timeout, invalid response, expired snapshot, write confirmation/idempotency/conflict. |
| AT-CR-SEC-01 | LF-INT-007 | Negative URI/credential/Markdown/path tests, logs/export without secrets, no unsolicited network transmission. |
| AT-CR-OPS-01 | LF-INT-008 | Real SQLite migration, export/import round trip as approved, backup/restore with relationships and revisions, separate archive responsibility, offline and UI smoke test. |

Additionally, architecture tests for dependency direction and Domain independence, performance baseline with realistic chat/requirement volumes before FTS decision and regression tests of existing version. No new test is considered implemented solely by this plan.

## 6. Implementation boundaries and open decisions

Review current code/test state (README and changelog differ) before implementation planning. Do not infer migration, API, new library or automatic synchronization from this document alone. Clarify before scope approval: local tasks versus TaskHost, Reqloom boundary, model/versioning of external references, retention/backup of PDF archive, domain status vocabularies, mapping expansion stages to existing release plan. Existing baseline and AGENTS milestone remain in force until explicit decision.
