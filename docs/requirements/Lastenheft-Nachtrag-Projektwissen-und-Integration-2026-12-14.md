# SASD PIMS — Functional requirements amendment: Project knowledge, templates and tool links

**Language:** English | [Deutsch](Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.de.md)

| Attribute | Value |
| --- | --- |
| Change request | CR-2026-12-14 / [Issue #5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5) |
| Date | 2026-12-14 |
| Status | Functional change proposal for scope approval; not implementation evidence |
| Basis | [Functional requirements v0.1 (Lastenheft)](lastenheft-v0.1/documents/SASD-PIMS-Lastenheft-v0.1.md) |
| Origin | PIMS project discussion about long chats, PDF archive, repository associations, requirements, project templates, tasks and agile tools |
| Technical derivation | [Technical specification amendment](../specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md) |
| Architecture | [Architecture amendment](../architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.md) |

## 1. Objective and boundaries

PIMS should be the central, locally usable entry point to SASD projects. After an extended project pause, the user should find the last substantiated status, decisions, open questions, requirements and next steps within a few minutes without having to reread all chats. Information is indexed and linked, not indiscriminately replicated. GitHub remains authoritative for source code, approved functional requirements and technical specifications, technical documentation, issues and releases; the external PDF archive remains the source of the complete conversation version. PIMS maintains local summaries, requirement candidates, tracking and project information. ChatGPT access is not a condition of operation.

Explicit user request: centrally index manually created PDF exports and chat summaries, associate repositories independently of the project name, reuse recurring baseline requirements in templates and allow at least optional HTTPS links to agile tools. The following detailed functions, priorities and expansion stages are proposals for review. Must/Should/Could apply to the respective *approved* expansion, not retroactively to the current MVP.

## 2. Functional requirements and functional acceptance

| ID | Priority | Requirement | Testable acceptance criterion |
| --- | --- | --- | --- |
| LF-KNW-001 | Must | Record chats in project context with stable ID, title, time information, category/tags, status and optional original URL; associate with multiple projects. | One chat is associated with two projects without copying and remains findable after renaming. |
| LF-KNW-002 | Must | Manually capture and update searchable, locally stored Markdown summaries; maintain source revision, creation date and editing state separately. | A search term from a summary finds the chat; earlier version and source remain identifiable. |
| LF-KNW-003 | Must | Link chat PDFs externally; document multiple versions with archive date, optional checksum and configurable archive location. | Two exports of the same chat remain separately identifiable; moving the archive does not change domain identity; missing file is indicated. |
| LF-KNW-004 | Should | Support standardized summary structure: synopsis, objective, topics, insights, decisions, requirements, architecture, ideas, rejected approaches and reasons, open questions, tasks, development state, next steps, sources and project associations. | A summary marks unknown or unsupported information rather than inventing it. |
| LF-KNW-005 | Should | Link related, preceding and subsequent chats and consolidation state; capture a new summary/PDF revision when continued. | A resumed chat can again be marked for consolidation; old sources remain accessible. |
| LF-KNW-006 | Should | Provide a resumption overview of objectives, current substantiated status, decisions, open questions, blockers, unfinished tasks, unconsolidated requirements and next steps. | Overview shows information freshness, missing sources and unknowns; detailed navigation is possible. |
| LF-KNW-007 | Should | Capture, review and adopt proposals for insights, requirements, decisions, risks, open questions and tasks from summaries manually or later with AI assistance. | A proposal becomes the respective domain object only after confirmation; rejection remains traceable. |
| LF-REP-001 | Must | Maintain Repository as an independent resource with stable ID, name, provider, URL, status and optional provider ID; associate projects and repositories many-to-many. | Project without a repository, project with two repositories and shared repository are possible; SASD Research Notebook can reference a differently named repository (e.g. SASD Workbench). |
| LF-REP-002 | Should | Type important repository documents and store both movable and version-bound references (branch/tag or commit); support multiple repositories, third-party and archived repositories. | A technical specification link to the current branch and a historical commit link can be opened separately. |
| LF-REP-003 | Should | Support repository renaming/archiving, subprojects and project relationships without losing domain associations. | Updating the repository name causes neither project copying nor link deletion. |
| LF-RLB-001 | Must | Provide a central library of reusable requirements with stable ID, title, description, rationale, category, applicability, priority, acceptance criteria and verification method. | The same architecture rule is maintained once and used in two templates. |
| LF-RLB-002 | Must | Adopt project requirements from library revisions with provenance and project-specific refinement; distinguish functional, non-functional, technical, security, privacy, operational, quality, economic, organizational, research and project requirements. | Project-local key remains stable; deviation from a library rule is justified, not propagated to other projects. |
| LF-RLB-003 | Must | Version library revisions and templates; existing project requirements must not silently change when the library changes. | After v2 approval, Project A retains v1; comparison and explicit migration are possible. |
| LF-RLB-004 | Should | Reference requirements across projects and document relationships (requires, replaces, contradicts, refines, duplicates); justify non-applicability and exceptions. | Deviation remains auditable; references are preserved when a project is archived. |
| LF-RLB-005 | Should | Track decision, documentation, implementation, verification and acceptance states separately; link specification section/version, issue, test evidence, acceptance and release. | An implemented requirement without verification is not shown as accepted; a missing functional-requirements reference is visible. |
| LF-RLB-006 | Should | Provide cross-project requirements matrix and change comparison with traceable sources. | Navigate from the matrix to project requirement, exception, evidence and version; unknown does not mean fulfilled. |
| LF-RLB-007 | Should | Export approved requirement revisions as Markdown or a controlled change proposal for functional requirements and technical specifications. | Export contains stable IDs, revisions and sources; GitHub is not modified without request. |
| LF-TPL-001 | Must | Initialize new or existing projects from selectable versioned project templates and combinable requirement profiles; an empty project remains possible. | A desktop project receives only confirmed requirements after preview. |
| LF-TPL-002 | Should | Support template hierarchy (base, software, desktop, technology) and combinable profiles (e.g. offline, SQLite, multilingualism, security, backup) with duplicate and conflict detection. | Identical library revisions referenced multiple times are adopted once; version/content conflicts require explicit resolution. |
| LF-TPL-003 | Should | Compare versioned template changes and update existing projects in a controlled manner. | Preview shows additions, changes, withdrawals and conflicts; no silent change. |
| LF-TPL-004 | Should | Selectively save existing project as a template; adopt general requirements, architecture/quality/documentation rules and acceptance criteria; exclude project-specific data by default. | Export contains no chats, repository links, historical evidence, personal data or open tasks without explicit selection and review. |
| LF-TPL-005 | Could | Reference repository, architecture, documentation, test, CI/CD and release templates or RDS. | Template links to specialized generators; PIMS does not need to implement a source code generator. |
| LF-TSK-001 | Should | Bounded local task registry as a scope expansion: stable ID, title, description, project, origin, priority, simple status, optional responsible person, time information and result reference. | Small local research projects remain usable without an external tool. |
| LF-TSK-002 | Must | Maintain tasks and requirements separately; tasks may be associated with zero, one or several requirements; a requirement may have multiple tasks. | Completion of all tasks does not automatically change verification/acceptance of a requirement. |
| LF-TSK-003 | Should | Represent task dependencies and project overview including open/blocked tasks, missing associations and next steps. | Circular dependency is detected; overview distinguishes unknown external status from local status. |
| LF-TSK-004 | Should | Support reusable task templates for requirements/project templates and task candidates derived from chats. | Proposals are activated only after review; repeated adoption does not create duplicates without request. |
| LF-TSK-005 | Should | Allow internal, external, hybrid or disabled task management per project; exactly one authoritative system per task. | Externally managed status cannot be edited independently locally; provenance and freshness are visible. |
| LF-INT-001 | Must | Store external agile tools at least as optional, freely configurable HTTPS links at project level and open them from PIMS; no API required. | A Kanban board is reachable in two clicks from the project; without link or Internet, local functions remain usable. |
| LF-INT-002 | Must | Store provider-independent links to boards, epics, user stories, cards, issues and, as needed, milestones, releases, defects and tests. | Project and requirement may reference different targets; GitHub Projects, Jira or self-hosted HTTPS tools need no provider integration. |
| LF-INT-003 | Should | Support multiple typed tools per project and sharing one tool across multiple projects; capture tool type, provider (optional), title, base URL, description, activity and hosting. | Two projects use one tool but have different board links; disabling it does not delete history. |
| LF-INT-004 | Should | Project cockpit provides contextual links to repository, functional requirements/technical specification, chats/PDF, tasks, agile board, issue tracker, tests, releases, CI/CD and other typed tools. | Only existing links are offered; missing links do not block operation. |
| LF-INT-005 | Could | After separate approval, enable URL templates, read-only API adapters and controlled status snapshots. | Adapter is optional; time, source and stale/missing status are visible; failure does not block local work. |
| LF-INT-006 | Could | Later create external tasks on explicit user action or synchronize them in a controlled manner; bidirectional synchronization only after a separate scope/ADR decision. | Preview, confirmation, idempotency, conflict handling and unambiguous write ownership are demonstrated. |
| LF-INT-007 | Must | Validate targets, open only safe allowed link types, store no secrets in URLs/logs/exports and do not transmit project data without request. | Invalid/dangerous URIs and embedded credentials are rejected; no automatic network request when saving or displaying. |
| LF-INT-008 | Must | Preserve local data ownership, offline operation, backup/restore, search and portable references with new domain objects as well. | Round-trip and recovery test preserve summaries, versions and associations; external archive and external system remain identifiable as separate backup responsibilities. |

## 3. Reusable content and examples

Initial template candidates: SASD base project, software, desktop (WinForms/WPF/Qt/JavaFX), CLI, mobile, web, API, service, library, database, embedded, infrastructure, research, historical reproduction, security, Research Notebook and Rapid Development. Profiles: Offline First, SQLite/MariaDB, synchronization, multilingualism, cross platform, accessibility, multi-user, API, plugin, backup, shared hosting, minimal dependencies. Not all need to be delivered initially.

Example library entry (not an already binding SASD standard): **SASD-ARCH-001 — Separation of UI and processing layer**, Must candidate, applicable to desktop/web/mobile/CLI. Domain logic is callable and testable without GUI; Domain references no GUI/DB frameworks; UI does not access persistence directly by bypassing the Application layer. Evidence through architecture test and review. Additional candidates: defined dependency direction, no cycles, non-blocking long UI operations, cancellation where appropriate, understandable errors, separate settings, keyboard/DPI, UI replaceability, multilingualism, SOLID as appropriate, documented interfaces, minimal dependencies, no embedded secrets, input validation, tests, backup/recovery and reproducible builds.

Associated task templates may suggest architecture design, layer structure, interfaces, architecture tests and documentation; do not create them without review. Requirements and their long-term validity remain independent of short-lived tasks.

## 4. Authoritative systems and non-goals

| Information | Authoritative source |
| --- | --- |
| Full chat text/PDF | Original chat or archived PDF revision |
| Chat summary, project association, candidates, registry, acceptance decision | PIMS |
| Approved functional/technical specification | Versioned GitHub documents |
| Simple local task (only after scope approval) | PIMS |
| External task/board/workflow | External agile system (e.g. GitHub Issues/Projects, TaskHost, Kanban) |
| Implementation, CI evidence, release artifact | Repository, CI, release system |

No parallel editable source of truth. If the registry and approved document diverge, the consolidation conflict is visible; PIMS does not write back without request. No full Kanban/sprint/time-tracking/daily planning, issue tracker, DMS, automatic full archiving or mandatory cloud operation. No assumption of automatic full access to ChatGPT projects. No second independent requirements implementation alongside Reqloom: adoption/reuse or suspension only after comparison and decision; review TaskHost before expanding internal tasks as well. Existing reference functionality (LF-REF-001/002) is to be used and extended first, not reimplemented in parallel.

## 5. Expansion sequence and scope clarification

1. Review existing Requirements/ExternalReferences and export capability; use minimal board HTTPS link and repository/chat links where already supported.
2. Chat summary, PDF references, repository association, search/resumption as first independently useful slice.
3. Library and simple templates with version binding; then composition, comparison and tracking.
4. External task references first; local minimal tasks and task templates only after approval of deviation from the existing task-system boundary.
5. API, status synchronization, full-text PDF, semantic search/AI only on demonstrated need and separate security/architecture review.

This amendment refines LF-PRO-006, LF-REQ-001–006, LF-REF-001/002, LF-SRH-001/002 and LF-EXP-001/002. For LF-KNW and LF-TSK it proposes extending system boundaries, LA-003/AX-001 and existing task ownership, without overriding them before approval. AX-002–009 remain in force unless expressly changed later. Stages and numbers of the original roadmap are not automatically changed.
