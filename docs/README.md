# SASD PIMS Documentation

**Language:** English | [Deutsch](README.de.md)

## Pending change requests

- CR-2026-12-14 / [#5](https://github.com/Robin-Goerlach/SASD-PIMS/issues/5): [Lastenheft amendment](requirements/Lastenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md), [Pflichtenheft amendment and acceptance mapping](specification/Pflichtenheft-Nachtrag-Projektwissen-und-Integration-2026-12-14.md), [architecture amendment / ADR candidates](architecture/ADR-CR-2026-12-14-Projektwissen-und-Integration.md). Proposed scope, not an accepted implementation baseline. Existing document versions remain intact.

This directory contains the version-controlled sources that govern implementation.

## Source hierarchy

1. `requirements/` — functional requirements / Lastenheft.
2. `specification/` — technical specification / Pflichtenheft.
3. `architecture/` — approved software architecture and ADR-related registers.
4. `baseline/BASELINE.md` — implementation approval record and conflict-resolution rules.
5. `database/`, `ui/`, `testing/` — implementation-near specifications.
6. `implementation/` — vertical-slice scope, Ready-to-Code state and initial execution plan.
7. `planning/roadmap-v0.1/` and `ROADMAP.md` — staged delivery planning.

If documents disagree:

- the Lastenheft remains authoritative for functional intent and priority;
- the Pflichtenheft defines the implementation interpretation unless it contradicts the Lastenheft;
- the architecture baseline defines system boundaries and dependency/quality rules;
- `baseline/BASELINE.md` records explicit reconciliations and implementation approvals;
- code does not silently override a governing document: a contradiction is a defect or requires an explicit change/ADR.

## Editing rules

- Keep editable Markdown and diagram sources in Git.
- Do not commit generated PDF/DOCX copies merely because they exist.
- Do not rewrite approved source documents silently. Record amendments, errata or superseding versions.
- Architecture acceptance and implementation evidence are separate states.
- Update traceability when a requirement, schema, format or architecture decision changes.

## Language and translation policy

- English is the default documentation language: `NAME.md`. The German edition is kept beside it as `NAME.de.md`, with the same base name and directory.
- Both editions must link to each other immediately below the title; links to other documents should prefer the corresponding language where available.
- Keep both editions synchronized in the same change. A translation is not a new requirement, architecture decision, acceptance or release approval.
- Preserve requirement and ADR identifiers, versions, commands, code, paths, data formats, and actual UI labels. Translate explanatory prose and diagram labels where appropriate without changing technical meaning.
- Preserve historical records and existing file paths. Where an approved original is translated, its approval and provenance remain unchanged; discrepancies require explicit review against that original.
- Before merging a documentation change, check both editions for completeness, consistent terminology, valid relative links and heading anchors. Do not silently substitute a summary for a full translation.

The language migration is incomplete until all original Markdown documents have reviewed English and German editions. See [draft PR #7](https://github.com/Robin-Goerlach/SASD-PIMS/pull/7) for outstanding work.
