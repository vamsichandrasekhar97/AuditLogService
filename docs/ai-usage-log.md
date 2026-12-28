# AI Usage Log – AuditLogService

## 1. Purpose

This document records actual AI-assisted engineering activities performed during the AuditLogService assessment.

The objective is to maintain transparency about how AI tools were used during requirements analysis, architecture design, implementation planning, coding, testing, and documentation.

All entries must reflect actual interactions, human decisions, file changes, and validation results. AI-generated suggestions must not be represented as automatically accepted or verified.

## 2. AI Tools

- GitHub Copilot Chat in VS Code — Agent mode.

## 3. AI Usage and Human Accountability

AI assistance is used to support engineering activities, including requirements analysis, architecture design, implementation planning, code generation, test generation, debugging, and documentation.

The project owner remains responsible for:

- Reviewing AI-generated recommendations and code.
- Checking alignment with requirements and architecture.
- Identifying incorrect, incomplete, insecure, or unnecessary suggestions.
- Accepting, modifying, or rejecting AI-generated changes.
- Running appropriate builds, tests, and other validation.
- Maintaining accurate records of AI contributions and engineering decisions.
- Ensuring that the final implementation is understandable and maintainable.

AI-generated output is treated as a proposal until it has been reviewed and validated.

**Prompt evidence:** The prompt descriptions in this document are summaries of the interactions, not guaranteed verbatim transcripts. Original Copilot conversations should be retained separately when exact prompt evidence is required for assessment.

## 4. Development Entry Template

Use the following structure for each significant AI-assisted engineering activity.

**Entry ID:**
**Date:**
**Task / Feature:**
**AI Tool:**
**Mode:** Agent
**Actual Prompt or Prompt Summary:**
**AI Contribution:**
**Files Created or Modified:**
**Human Review:**
**Changes Accepted:**
**Changes Modified or Rejected:**
**Validation Performed:**
**Actual Test Results:**
**Related Git Commit:**

---

# 5. Development Log

## AI-001: Initial SRS Generation

**Date:** 25 December 2026
**Project:** AuditLogService
**Phase:** Requirements Analysis
**AI Tool:** GitHub Copilot Chat in VS Code
**Interaction Mode:** Agent

### Objective

Generate the initial Software Requirements Specification (SRS) based on the AuditLogService assessment scenarios and project instructions.

### Prompt / Instruction

Used the SRS generation prompt provided during the project requirements phase. Asked Copilot to analyse the assessment scenarios and prepare a structured SRS, keeping unclear requirements and business decisions identifiable.

### AI Contribution

Generated the initial SRS covering the assessment scenarios, functional requirements, non-functional requirements, security considerations, acceptance criteria, and questions requiring clarification.

### Files Created / Modified

- `docs/requirements.md`

### Human Review

Reviewed the generated SRS before proceeding with refinement.

### Accepted / Modified / Rejected

Used the generated SRS as the baseline for further refinement.

### Validation Performed

Manually reviewed the generated requirements document.

### Test Results

Not applicable – documentation-only activity.

### Related Git Commit

`d0f96df` – `docs: refine audit service requirements and log AI usage`

---

## AI-002: SRS Refinement and Formatting

**Date:** 25 December 2026
**Project:** AuditLogService
**Phase:** Requirements Analysis
**AI Tool:** GitHub Copilot Chat in VS Code
**Interaction Mode:** Agent

### Objective

Refine the initial SRS and improve its completeness, clarity, and traceability.

### Prompt / Instruction

Asked Copilot to review the existing SRS critically, addressing:

- Requirement traceability.
- Candidate audit event schema.
- SHA-256 hash-chain threat model.
- Operational readiness.
- Acceptance criteria.
- Document quality.

Explicitly instructed Copilot not to invent business requirements, remove Scenario C ambiguity, modify files, or generate implementation code.

### AI Contribution

Produced a revised SRS distinguishing confirmed requirements, engineering constraints, assumptions, recommendations, and unresolved decisions.

### Files Created / Modified

- `docs/requirements.md`

### Human Review

Reviewed the revised SRS. Requested a tabular presentation while preserving the existing content and without introducing additional information.

### Accepted / Modified / Rejected

Accepted the revised SRS after review and used the tabular version for the saved requirements document.

### Validation Performed

Manually reviewed the saved Markdown document against the revised SRS for content preservation and presentation.

### Test Results

Not applicable – documentation-only activity.

### Related Git Commit

`d0f96df` – `docs: refine audit service requirements and log AI usage`

---

## AI-003: Architecture Design and Review

**Date:** 26 December 2026
**Project:** AuditLogService
**Phase:** Architecture Design
**AI Tool:** GitHub Copilot Chat in VS Code
**Mode:** Agent

### Objective

Design and review the proposed architecture for AuditLogService based on the requirements and repository instructions.

### Prompt Summary

Asked GitHub Copilot to analyse the existing repository instructions and requirements document and prepare a proposed architecture for AuditLogService.

The analysis covered layered architecture, project responsibilities, dependency boundaries, API design, audit event data model, SHA-256 hash-chain integrity, PostgreSQL and Entity Framework Core integration, security, testing, and implementation planning.

It also considered Scenario B requirements and identified Scenario C as requiring further business clarification.

### AI Contribution

- Proposed a layered architecture with separate API, Application, Domain, and Infrastructure projects.
- Defined project responsibilities and dependency boundaries.
- Proposed Scenario A API endpoints and audit event structure.
- Analysed hash-chain integrity, canonical serialization, concurrency, and transaction handling.
- Identified architectural considerations for retention, archival, redaction, and export.
- Prepared an Architecture Decision Register (ADR-01 to ADR-16).
- Identified implementation gates and recommended development sequence.

### Files Created / Modified

- `docs/architecture.md`
- `docs/architecture-decisions.md`

### Human Review

Reviewed the generated architecture against `docs/requirements.md` and `.github/copilot-instructions.md`.

Checked requirement ID consistency, dependency boundaries, hash-chain considerations, and unresolved business requirements.

### Accepted / Modified / Rejected

- Accepted the proposed layered architecture and project responsibilities as the architecture baseline.
- Reviewed and formatted the architecture documentation into structured sections and tables.
- Recorded unresolved decisions as unapproved boundaries instead of treating assumptions as confirmed requirements.
- No AI-generated design decision was accepted without human review.

### Validation Performed

- Verified requirement IDs against the requirements document.
- Reviewed project dependency boundaries.
- Reviewed append-only behaviour and hash-chain integrity considerations.
- Checked that Scenario B and Scenario C unresolved requirements were documented.
- Confirmed that no implementation or automated testing was claimed during this documentation phase.

### Test Results

Not applicable. This was an architecture documentation phase; no application code or automated tests were executed.

### Related Git Commit

`d2d90cd` – `docs: add reviewed audit service architecture`

---

## AI-004: .NET Solution and Project Scaffolding

**Date:** 26 December 2026
**Project:** AuditLogService
**Phase:** Solution and Project Scaffolding
**AI Tool:** GitHub Copilot Chat in VS Code
**Mode:** Agent

### Objective

Plan and review the .NET solution structure and project scaffolding for AuditLogService.

### Prompt Summary

Asked GitHub Copilot to review the repository instructions, requirements, architecture, architecture decisions, and README before proposing the .NET solution and project scaffolding commands.

Requested recommendations for project boundaries, project references, NuGet packages, target framework, nullable settings, and verification commands without generating or modifying application code.

### AI Contribution

- Proposed a six-project solution structure using .NET 10.
- Recommended project references based on the approved layered architecture.
- Identified packages needed for the initial scaffold and kept feature-specific dependencies out until their use was required; EF Core Design was later added for the EF CLI startup project under AI-025.
- Provided PowerShell commands for creating the solution and projects.
- Recommended verification steps for project references, framework settings, build, and tests.

### Files Created / Modified

- `global.json`
- `AuditLogService.sln`
- `src/AuditLog.Api/`
- `src/AuditLog.Application/`
- `src/AuditLog.Domain/`
- `src/AuditLog.Infrastructure/`
- `tests/AuditLog.UnitTests/`
- `tests/AuditLog.IntegrationTests/`

### Human Review

Reviewed Copilot's scaffolding plan and approved Controllers instead of Minimal APIs for the ASP.NET Core Web API.

Verified the project dependency boundaries against `docs/architecture.md`.

Executed the scaffolding commands manually and reviewed the generated project structure.

### Accepted / Modified / Rejected

- Accepted the six-project solution structure.
- Approved Controllers for the API project instead of Copilot's initial Minimal API suggestion.
- Accepted the proposed project references and kept nonessential feature-specific packages out of the initial scaffold; the later EF CLI requirement is recorded under AI-025.
- Pinned the repository to .NET SDK 10.0.405 using `global.json`.
- No audit business functionality was implemented during this phase.

### Validation Performed

- Verified all six projects were added to `AuditLogService.sln`.
- Verified project references against the approved architecture.
- Confirmed all six projects target `net10.0`.
- Confirmed nullable reference types are enabled in all six projects.
- Restored NuGet packages successfully.
- Encountered a Source Link revision validation error because the Git repository uses the SHA-256 object format.
- Used `SuppressImplicitGitSourceLink=true` as a temporary build-only workaround. No permanent Source Link configuration or Git object-format change was made.
- Successfully built the complete solution using the workaround.

### Test Results

- Build: Successful; all six projects compiled.
- Unit Tests: 1 passed.
- Integration Tests: 1 passed.
- Total: 2 passed, 0 failed, 0 skipped.

These were template-generated xUnit tests only. No AuditLogService business functionality was tested.

### Related Git Commit

`3de82fb` – `chore: scaffold audit log service solution`

---

## AI-005: Scenario A Domain Design and Audit Event Contract Refinement

**Date:** 26 December 2026
**Project:** AuditLogService
**Phase:** Core Domain Design — Scenario A
**AI Tool:** GitHub Copilot Chat in VS Code
**Mode:** Agent

### Objective

Analyse and refine the Scenario A domain model and establish an initial AuditEvent contract.

### Prompt Summary

Asked Copilot to review repository instructions, requirements, architecture, and architecture decisions before proposing the core Domain model for Scenario A.

Requested analysis of the AuditEvent entity, candidate fields, domain invariants, value objects, hash-chain responsibilities, project structure, unit-testing strategy, and requirement traceability.

A follow-up prompt requested a refined contract distinguishing technically necessary characteristics, implementation recommendations, unresolved business decisions, nullable field semantics, and Domain/Application/Infrastructure responsibilities.

A further prompt requested a stakeholder decision document covering all seven candidate fields, actor and resource semantics, payload, timestamp authority, event identity, duplicate submissions, and hash-input considerations.

### AI Contribution

- Proposed an immutable AuditEvent entity.
- Identified seven candidate event fields.
- Recommended a minimal primitive-based initial Domain model.
- Distinguished Domain invariants from persistence and transaction responsibilities.
- Identified hash-chain and idempotency decisions not selected at this milestone.
- Produced a refined event contract proposal and stakeholder clarification questions.
- Rechecked requirement identifiers against the SRS.

### Files Created / Modified

- `docs/architecture-decisions.md`
- `docs/architecture.md`
- `docs/ai-usage-log.md`

### Human Review

Reviewed the initial and refined Copilot proposals.

Accepted the seven initial event-field assumptions for the assessment while preserving the distinction between project-level assumptions and original business requirements.

Confirmed the layered architecture boundaries. Hash-chain approval had not been recorded at the AI-005 milestone; AI-009/AI-010 later documented approval, and AI-015–AI-018 record implementation. ADR-19 excludes idempotency behavior.

### Accepted / Modified / Rejected

- Accepted service-generated Guid event identity as the initial project assumption.
- Accepted non-empty EventType and ActorId as initial requirements of the project-level contract.
- Accepted optional ResourceType and ResourceId as a pair.
- Accepted optional structured JSON payload.
- Accepted service-generated UTC DateTimeOffset timestamp.
- Retained event immutability.
- Used primitive fields in the initial model; no value-object types were selected.
- At this milestone, left canonical hash serialization, chain scope, genesis behaviour, ordering, and concurrency undecided; AI-009/AI-010 later approved the hash-chain design and AI-015–AI-018 implemented it.
- Excluded idempotency behavior under ADR-19; no idempotency-key contract was selected.
- No C# implementation or business functionality was generated in this phase.

These statements describe the design milestone. Subsequent entries document approval of the hash-chain design (AI-009/AI-010), implementation (AI-015–AI-018), and PostgreSQL migration/runtime validation (AI-024, AI-026, AI-027). ADR-19 excludes idempotency; business-contract and authorization assumptions are documented as unapproved scope boundaries in the SRS and later entries.

### Validation Performed

- Reviewed the proposed field semantics and nullability.
- Checked requirement traceability against `docs/requirements.md`.
- Confirmed Application does not directly manage EF Core transactions.
- Confirmed Infrastructure owns database transaction and concurrency implementation.
- Recorded unapproved architecture and business decisions as explicit scope boundaries.

### Test Results

Not applicable. This was a design and documentation phase. No application code or automated tests were added.

### Related Git Commit

`6c856f3` – `docs: record domain contract decisions and AI usage`

---

## AI-006: Initial AuditEvent Domain Entity Implementation and Unit Testing

**Date:** 26 December 2026

**Task:** Initial AuditEvent Domain Entity Implementation and Unit Testing

**AI Tool:** GitHub Copilot Chat in VS Code — Agent mode
**Design:** Reviewed and approved before implementation.

### AI Contribution

Implemented the immutable `AuditEvent` entity with a private constructor and public static `Create` factory. The factory validates the event fields, requires resource type and ID to be provided together, validates and defensively clones JSON object payloads, and validates the UTC timestamp offset.

### Files Created

- `src/AuditLog.Domain/AuditEvents/AuditEvent.cs`
- `tests/AuditLog.UnitTests/Domain/AuditEvents/AuditEventTests.cs`

### Files Deleted

- `src/AuditLog.Domain/Class1.cs`
- `tests/AuditLog.UnitTests/UnitTest1.cs`

### Human Review

Source code reviewed against the approved design.

### Validation Performed

- Build: `dotnet build AuditLogService.sln --no-restore -p:SuppressImplicitGitSourceLink=true` — successful, 0 warnings, 0 errors.
- Tests: `dotnet test AuditLogService.sln --no-build -p:SuppressImplicitGitSourceLink=true` — 29 passed (28 unit tests and 1 integration test), 0 failed.

### Related Git Commit

`712c45e` – `feat: implement immutable audit event domain entity`

---

## AI-007: Application Layer Append Audit Event Use Case

**Date:** 26 December 2026
**Project:** AuditLogService
**Phase:** Application Layer Implementation — Scenario A
**AI Tool:** GitHub Copilot Chat in VS Code — Agent mode

### Objective

Design and implement the Application-layer append audit event use case.

### Prompt Summary

The interaction requested a design proposal for the append use case, followed by implementation after the design was approved. This is a summary of the instructions, not a verbatim prompt transcript.

### AI Contribution

- Implemented `AppendAuditEventCommand`, `AppendAuditEventResult`, `IAuditEventAppender`, and `AppendAuditEventUseCase`.
- Application generates the event ID with `Guid.NewGuid()` and obtains the UTC acceptance timestamp through the injected `TimeProvider.GetUtcNow()`.
- The use case creates the Domain entity through `AuditEvent.Create(...)`, leaving Domain validation authoritative.
- Persistence is delegated through the Application-owned, write-only `IAuditEventAppender`.
- Cancellation and persistence exceptions propagate; no retries or idempotency behavior were added.
- `ActorId` is a caller-provided command value; this use case does not authenticate it. Authentication and authorization were not included in this implementation.
- No Infrastructure, database, API, hashing, or DI registration was implemented.

### Files Created

- `src/AuditLog.Application/AuditEvents/Append/AppendAuditEventCommand.cs`
- `src/AuditLog.Application/AuditEvents/Append/AppendAuditEventResult.cs`
- `src/AuditLog.Application/AuditEvents/Append/IAuditEventAppender.cs`
- `src/AuditLog.Application/AuditEvents/Append/AppendAuditEventUseCase.cs`
- `tests/AuditLog.UnitTests/Application/AuditEvents/Append/AppendAuditEventUseCaseTests.cs`

### Human Review

The implementation was reviewed and approved after inspection of the source code and tests.

### Validation Performed

- Build: `dotnet build AuditLogService.sln --no-restore -p:SuppressImplicitGitSourceLink=true` — succeeded, 0 warnings, 0 errors.
- Tests: `dotnet test AuditLogService.sln --no-build -p:SuppressImplicitGitSourceLink=true` — 35 passed (34 unit tests and 1 integration test), 0 failed.

### Related Git Commit

`62a6da7` – `feat: implement audit event append use case`

---

## AI-008: PostgreSQL Persistence and Integration Testing

**Date:** 26 December 2026
**Project:** AuditLogService
**Phase:** Infrastructure Layer Implementation — Scenario A
**AI Tool:** GitHub Copilot Chat in VS Code — Agent mode

### Objective

Implement PostgreSQL persistence for audit events using EF Core and Npgsql, including database configuration, an initial migration, and PostgreSQL integration tests.

### Prompt Summary

Copilot was first asked to propose an Infrastructure persistence design. After reviewing and approving the design, bounded Agent-mode implementation was requested for the persistence entity, EF Core configuration, DbContext, appender, design-time factory, migration, and integration tests. This is a summary, not a verbatim prompt transcript.

### AI Contribution

- Implemented `AuditEventRecord` and its EF Core configuration.
- Implemented `AuditLogDbContext` and `AuditEventAppender`.
- Added a design-time DbContext factory.
- Added the `InitialAuditEvents` migration and model snapshot.
- Added a PostgreSQL integration-test fixture and appender tests.
- Configured the `audit_events` table with a UUID primary key, required event fields, optional JSONB payload, UTC timestamp storage, and database check constraints.
- Kept API dependency injection, startup migration, hash-chain implementation, and query functionality outside this implementation scope.

### Files Created

- `src/AuditLog.Infrastructure/Persistence/AuditEventAppender.cs`
- `src/AuditLog.Infrastructure/Persistence/AuditLogDbContext.cs`
- `src/AuditLog.Infrastructure/Persistence/AuditLogDbContextFactory.cs`
- `src/AuditLog.Infrastructure/Persistence/Configurations/AuditEventRecordConfiguration.cs`
- `src/AuditLog.Infrastructure/Persistence/Entities/AuditEventRecord.cs`
- `src/AuditLog.Infrastructure/Persistence/Migrations/20261226153846_InitialAuditEvents.cs`
- `src/AuditLog.Infrastructure/Persistence/Migrations/20261226153846_InitialAuditEvents.Designer.cs`
- `src/AuditLog.Infrastructure/Persistence/Migrations/AuditLogDbContextModelSnapshot.cs`
- `tests/AuditLog.IntegrationTests/Persistence/AuditEventAppenderTests.cs`
- `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixture.cs`

### Files Modified

- `src/AuditLog.Infrastructure/AuditLog.Infrastructure.csproj`

### Human Review and Correction

The generated implementation and migration were reviewed against the approved design.

The first full integration-test run had one failure in the database-unavailable test. Investigation showed that EF Core wrapped the underlying `NpgsqlException` in an `InvalidOperationException`. Copilot proposed updating the test assertion to traverse the inner-exception chain and verify that an `NpgsqlException` was present. The test-only correction was reviewed and accepted. No production-code workaround was introduced.

### Validation Performed

- Solution build: succeeded with 0 warnings and 0 errors.
- Unit tests: 34 passed.
- PostgreSQL integration tests: 7 passed.
- Full solution test run: **41 passed, 0 failed, 0 skipped**.
- Integration tests used the dedicated PostgreSQL database `auditlog_test`.
- The integration-test fixture applied the EF Core migration to the test database.

### Scope at This Milestone

- Hash-chain generation and concurrency coordination are not implemented in this phase.
- API dependency injection and application startup migration are not implemented.
- Integration tests currently use a configured local PostgreSQL test database.

Later work implemented the hash chain and verification (AI-015–AI-018), added the guarded chain migration (AI-024), and reported PostgreSQL validation on the separate `auditlog_integration_test` database (AI-026/AI-027). The earlier use of `auditlog_test` is historical validation evidence for AI-008 and is not the database used by those later tests.

### Related Git Commit

- `88b64e1` – `feat: add PostgreSQL audit event persistence`
- `b142e38` – `docs: record PostgreSQL persistence AI activity`

---

## AI-009: Hash-chain architecture documentation and decision approval

**Date:** 27 December 2026
**Project:** AuditLogService
**Phase:** Hash-Chain Architecture Documentation — Scenario A
**AI Tool:** GitHub Copilot Chat in VS Code — Agent mode

### Objective

Document the reviewed and human-approved hash-chain architecture decisions for AuditLogService.

### Prompt Summary

Copilot was instructed to update the architecture documentation to reflect the approved hash-chain design, verification workflow, persistence requirements, security limitations, migration prerequisites, implementation sequence, and related ADR decisions. The task was restricted to documentation. This is a prompt summary, not a verbatim prompt transcript.

### AI Contribution

- Updated the architecture and ADR documentation to capture the approved global SHA-256 hash chain, versioned JCS canonicalization approach, genesis hash, and chain positions.
- Documented PostgreSQL chain-head locking, atomic transaction boundaries, verification behavior, tampering detection, security limitations, and migration prerequisites.
- Recorded the approved `GET /audit/verify` route and the implementation and migration gates that existed at this documentation milestone. Later implementation and database evidence is recorded in AI-015–AI-018 and AI-024–AI-027.

### Files Modified

- `docs/architecture.md`
- `docs/architecture-decisions.md`

### Human Review

The human reviewed the proposed changes, identified documentation issues, and corrected the missing timestamp invariant, malformed implementation-sequence numbering, and ADR status wording. The human approved the final documentation.

### Scope Confirmation

No source code, tests, project files, database migrations, or requirements files were modified as part of this documentation task.

### Validation Performed

- `git diff --check` completed successfully.
- No application tests were run because this was a documentation-only change.

### Related Git Commit

`c359e10` – `docs: approve hash-chain architecture decisions`

---

## AI-010 — Finalize Versioned Hash Envelope Contract

- **Task:** Finalize the version-1 hash-envelope contract in ADR-18 before beginning hash-chain implementation.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Update `docs/architecture-decisions.md` to document the human-approved version-1 hash envelope, including property names, JSON types, exact representations, JCS ordering, and decisions not selected at that point.
- **AI contribution:** Updated ADR-18's summary and detailed decision record. Documented all nine envelope properties: `eventId`, `eventType`, `actorId`, `resourceType`, `resourceId`, `payload`, `timestamp`, `previousHash`, and `canonicalizationVersion`. Clarified exact string preservation, explicit JSON nulls, recursive payload canonicalization, timestamp formatting, previous-hash representation, UTF-8 encoding, and SHA-256 hashing. At this milestone JCS dependency selection and numeric compatibility/rejection behavior had not been selected; AI-011 selected Jcs.Net and AI-014 later tested representative PostgreSQL JSONB round trips.
- **Files created/modified:** Modified `docs/architecture-decisions.md` only.
- **Human review:** Reviewed the actual Git diff and confirmed that the documented envelope matches the approved technical decisions. Numeric compatibility, PostgreSQL `jsonb` round-trip behavior, and JCS implementation selection were unresolved at this milestone; AI-011 and AI-014 record the subsequent selection and representative validation.
- **Decision:** Accepted after human review.
- **Validation performed:** `git diff --check` completed successfully. Documentation-only change; no build or tests run.
- **Related Git commit:**

`2b3ae98` – `docs: finalize versioned hash envelope contract`

## AI-011 — Implement Infrastructure JCS Canonicalizer

- **Task:** Add the RFC 8785 canonicalization adapter for the approved AuditEvent hash envelope.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Install the approved `Jcs.Net` 0.2.0 package in Infrastructure only; implement a small adapter and focused tests for canonical bytes and strict input handling; update ADR-18 and this log. Do not implement the hash chain or access PostgreSQL.
- **AI contribution:** Added an Infrastructure adapter using the package's `JsonCanonicalizer.CanonicalizeToUtf8(JsonElement)` API. Added recursive checks for negative zero, non-finite/out-of-range and underflowing numbers, U+0000, and the 64-level nesting limit. Duplicate property detection is performed by Jcs.Net on the original `JsonElement`. Added tests for RFC canonical bytes, UTF-16 ordering, escaping, nested data, duplicate keys, numeric cases, U+0000, and depth.
- **Files created/modified:**
  - `src/AuditLog.Infrastructure/AuditLog.Infrastructure.csproj` — added `Jcs.Net` 0.2.0.
  - `src/AuditLog.Infrastructure/Hashing/AuditEventCanonicalizer.cs`
  - `tests/AuditLog.UnitTests/AuditLog.UnitTests.csproj` — added Infrastructure project reference.
  - `tests/AuditLog.UnitTests/Infrastructure/Hashing/AuditEventCanonicalizerTests.cs`
  - `docs/architecture-decisions.md` — recorded the selected package, adapter constraints, PostgreSQL JSONB U+0000 restriction, and the six representative JSONB round-trip tests later passed under AI-014.
  - `docs/architecture.md` — updated directly related implementation status and sequence to reflect the selected package.
  - `docs/ai-usage-log.md`
- **Review performed:** The focused review confirmed the adapter uses the Jcs.Net 0.2.0 `JsonElement` API on the original input, leaving RFC 8785 property ordering and recursive duplicate-name detection to the library. It confirmed the negative-zero sign-bit check, finite binary64 range check, underflow detection, U+0000 validation, and 64-container-level limit. Review corrections clarified the U+0000 exception parameter name, added nested U+0000 cases, corrected stale JCS-selection status in the architecture documentation, and noted that canonicalization was not wired into append persistence in this milestone. AI-015 added the approved hash calculator, AI-017 integrated it into atomic append, and AI-014 recorded representative JSONB round-trip results.
- **Scope confirmation:** No Domain/API behavior, hash-chain persistence, migrations, or requirements were changed. No PostgreSQL database was connected to, modified, or tested.
- **Validation performed:**
  - `dotnet add .\src\AuditLog.Infrastructure\AuditLog.Infrastructure.csproj package Jcs.Net --version 0.2.0` — package installed and restore succeeded.
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj` — did not execute tests because the build stopped with the repository's Source Link revision error; the workaround run below passed.
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true` — final review run passed: 55 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — final review build succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
  - PostgreSQL integration tests were not run because database access was explicitly out of scope.
- **Related Git Commit:** `feat: implement infrastructure JCS canonicalizer` (`f9110542681076c8337789248b2a6125bff0f4da45f9d08df0d0f274eb22fccf`)

## AI-012 — Normalize append timestamps to microsecond precision

- **Task:** Apply the approved ADR-17 timestamp precision rule to the Scenario A append use case.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Normalize the service acceptance timestamp to UTC and truncate sub-microsecond precision before creating the Domain event; ensure the result uses the same timestamp; add focused unit tests; do not modify infrastructure or database behavior.
- **AI contribution:** Updated `AppendAuditEventUseCase` to convert the injected `TimeProvider` timestamp to UTC and truncate ticks below one microsecond before calling `AuditEvent.Create`. The same normalized timestamp is used in the append result. Added tests for truncation and preservation of an already microsecond-aligned timestamp.
- **Files modified:**
  - `src/AuditLog.Application/AuditEvents/Append/AppendAuditEventUseCase.cs`
  - `tests/AuditLog.UnitTests/Application/AuditEvents/Append/AppendAuditEventUseCaseTests.cs`
  - `docs/ai-usage-log.md`
- **Follow-up:** The timestamp normalization is used by subsequent chain append work (AI-017); the commit and focused validation below record the completed change.
- **Scope confirmation:** No Domain, Infrastructure, API, database schema, migration, or requirements files were modified. No PostgreSQL database was accessed. No retry, idempotency, or exactly-once behavior was introduced.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AppendAuditEventUseCaseTests"` — passed: 8 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
- **Related Git Commit:** `fix: truncate audit event timestamps to microsecond precision` (`fd3cbb0f415ad36671c6cf1d05a587384537e9af59b805fee3d97e66ec139590`)

## AI-013 — PostgreSQL integration-test safety gate

- **Task:** Prevent the integration-test fixture from targeting the protected `auditlog_test` database.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Reject the protected database before connection or migration, retain existing database-name and development-database safeguards, and test the safety gate without accessing PostgreSQL.
- **AI contribution:** Added an unconditional, case-insensitive `auditlog_test` rejection before context configuration and migration. Added an internal initialization seam to substitute the migration operation and inject an EF Core connection interceptor in focused tests. The tests cover the protected name with and without development configuration, a distinct test database, and the existing safety checks. The protected-name tests assert zero observed connection-open attempts and no migration callback; a positive-control test confirms the interceptor counts and stops an EF Core open attempt before any connection is opened.
- **Files modified:**
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixture.cs`
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixtureSafetyTests.cs` — created.
  - `docs/ai-usage-log.md`
- **Follow-up:** AI-014 retained and extended the pre-connection database safety checks for JSONB round trips. AI-023 later added a separate design-time migration target gate; neither change weakened this fixture's safeguards.
- **Scope confirmation:** No application, schema, migration, or requirements files were modified. No PostgreSQL database was accessed and no migration was run. A separate disposable test database must still be provisioned and selected by the operator; the name checks alone cannot prove disposability.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.IntegrationTests\AuditLog.IntegrationTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~PostgreSqlTestDatabaseFixtureSafetyTests"` — final run passed: 7 passed, 0 failed, 0 skipped. The tests use substituted callbacks; the positive-control open attempt is stopped by an interceptor before connection to PostgreSQL.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
- **Related Git Commit:** `test: protect auditlog_test from integration migrations` (`caba0a812b17447dde2cd62fb09c2b1dab9b3310ad213357e5db4317b6520f1f`)

## AI-014 — Add PostgreSQL JSONB JCS round-trip coverage

- **Task:** Validate whether PostgreSQL `jsonb` storage and retrieval preserve the existing Infrastructure JCS canonical UTF-8 bytes.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Add focused PostgreSQL JSONB round-trip integration tests using the existing canonicalizer; require the explicit `AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING` to target only `auditlog_integration_test`; preserve AI-013 safeguards; do not migrate or access application tables; document implementation, actual validation, and limitations.
- **AI contribution:** Added six representative JSON round-trip cases using the existing `AuditEventCanonicalizer`, a temporary JSONB table, one PostgreSQL connection/transaction, and exact UTF-8 byte comparison. Added a pre-connection database-name validator that retains the AI-013 protected-database, `_test` suffix, and configured-development-database checks. Updated ADR-18 and architecture documentation with the test scope and known JSONB/JCS profile limitations.
- **Files modified:**
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixture.cs`
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixtureSafetyTests.cs`
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlJsonbCanonicalizationTests.cs` — created.
  - `docs/architecture-decisions.md`
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
- **Follow-up:** The six JSONB cases were subsequently executed successfully against the dedicated database as recorded below; the commit reference records the completed test change.
- **Scope and limitations:** No application migrations or application-table access were added. PostgreSQL `jsonb` cannot represent U+0000 and collapses duplicate property names; the existing JCS adapter rejects those values. JSONB can represent some numbers outside the adapter's finite binary64 profile, which are unsupported hash-profile inputs. The supplied successful integration-test run is recorded as targeting `auditlog_integration_test`, as the test's pre-connection gate rejects any other database name; the actual connection string is not recorded. The result covers only the six cases, not all JSONB values.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditEventCanonicalizerTests"` — passed: 21 passed, 0 failed, 0 skipped.
  - `dotnet test .\tests\AuditLog.IntegrationTests\AuditLog.IntegrationTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~PostgreSqlTestDatabaseFixtureSafetyTests"` — passed: 14 passed, 0 failed, 0 skipped. The new tests validate missing/different database names and preservation of the development-database guard without opening PostgreSQL connections.
  - Initial Copilot attempt to run the JSONB integration tests failed before database access because `AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING` was missing.
  - `dotnet test AuditLogService.sln --filter "FullyQualifiedName~PostgreSqlJsonbCanonicalizationTests" -p:SuppressImplicitGitSourceLink=true` — executed successfully: 6 passed, 0 failed, 0 skipped in `AuditLog.IntegrationTests`. `AuditLog.UnitTests` reported no matching tests for this filter; this is expected because the targeted tests belong to `AuditLog.IntegrationTests`. The build succeeded with one warning for that unmatched unit-test filter.
  - The full unit-test suite was not executed as part of this filtered run.
  - `git diff --check` — passed.
- **Related Git Commit:** `test: add PostgreSQL JSONB JCS round-trip coverage` (`4f1c5c205b5c368f31924a9047a4019a7d49a0a319331c7ad651616c0e20e575`)

## AI-015 — Implement the approved hash envelope and SHA-256 digest

- **Task:** Construct the approved ADR-18 version-1 hash envelope and calculate its SHA-256 digest in Infrastructure.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Implement ADR-18 exactly using the existing JCS adapter; add focused unit tests for envelope bytes, deterministic SHA-256, field sensitivity, validation, version, and digest representation. Do not integrate with persistence or sequencing.
- **AI contribution:** Added an Infrastructure hash calculator that writes all nine approved envelope properties, including explicit nulls, formats the event ID, timestamp, and previous hash per ADR-18, passes the JSON to the existing canonicalizer, and computes SHA-256 over the canonical UTF-8 output. It returns the raw 32-byte digest, rejects invalid previous-hash lengths and timestamps outside the approved UTC/microsecond profile, and does not alter append or persistence behavior. Added fixed canonical-byte and independently calculated digest-vector tests, deterministic and field-sensitivity tests, and invalid/unsupported-input coverage.
- **Files modified:**
  - `src/AuditLog.Infrastructure/Hashing/AuditEventHashCalculator.cs` — created.
  - `tests/AuditLog.UnitTests/Infrastructure/Hashing/AuditEventHashCalculatorTests.cs` — created.
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
- **Follow-up:** The approved envelope calculator was subsequently integrated into atomic append under AI-017; focused tests and the commit are recorded below.
- **Scope confirmation:** No changes to the ADR-18 contract, existing canonicalizer behavior, Domain or Application code, append persistence, chain sequencing, API, database schema, or migrations. No PostgreSQL access.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditEventCanonicalizerTests|FullyQualifiedName~AuditEventHashCalculatorTests"` — passed: 40 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
- **Related Git Commit:** `feat: add audit event hash envelope calculation` (`9f268a24b59231dcf5e645d53fedda2e3406846e75965b8784902a87e21111da`)

## AI-016 — Chain Persistence Schema (EF Model; migration followed under AI-024)

- **Task at this milestone:** Define and test the Infrastructure-owned EF Core model for the approved global audit hash chain without generating or applying a migration. AI-024 later generated the additive migration; AI-027 records its application to the dedicated disposable database.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Implement the chain metadata entity/configuration and singleton chain-head model where consistent with approved ADRs; add focused EF model tests; update architecture traceability and this log. Do not access PostgreSQL or generate/apply migrations.
- **AI contribution:** Added required chain position, previous hash, event hash, and canonicalization version fields to the Infrastructure persistence record; configured PostgreSQL types, a unique chain-position index, and checks for positive position/version and 32-byte hashes. Added a singleton chain-head entity using fixed text key `global` as a storage-level convention, with a nonnegative position, 32-byte hash, and a model seed at position 0 with the all-zero genesis sentinel. Added a check requiring that position 0 use exactly the zero sentinel while leaving positive-position hashes unrestricted apart from their required length. Added tests that inspect EF Core design-time model metadata and exercise the genesis invariant without opening a database connection.
- **AI-016 review findings and resolutions:** The review noted that ADR-05 approves the singleton global head but does not prescribe the literal key; the architecture now identifies `global` explicitly as an Infrastructure storage convention, not an ADR requirement or new chain identity. The review also found that the model did not prevent position 0 with a different 32-byte hash; the new check constraint enforces the approved genesis invariant, and the negative model-level test covers a nonzero 32-byte hash at position 0 while confirming positive-position hashes remain unrestricted.
- **Files modified or added:**
  - `src/AuditLog.Infrastructure/Persistence/Entities/AuditEventRecord.cs`
  - `src/AuditLog.Infrastructure/Persistence/Entities/AuditChainHeadRecord.cs` — created.
  - `src/AuditLog.Infrastructure/Persistence/Configurations/AuditEventRecordConfiguration.cs`
  - `src/AuditLog.Infrastructure/Persistence/Configurations/AuditChainHeadRecordConfiguration.cs` — created.
  - `src/AuditLog.Infrastructure/Persistence/AuditLogDbContext.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/AuditLogDbContextModelTests.cs` — created.
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
- **Migration status and safety at this milestone:** AI-016 defined an empty-table precondition and did not generate or apply a migration or access a database. AI-024 later generated the additive migration with the empty-table guard; AI-027 records that it was applied only to `auditlog_integration_test`, which was verified empty beforehand. No historical records were backfilled, reordered, rewritten, or deleted.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditLogDbContextModelTests"` — passed: 3 passed, 0 failed, 0 skipped, including the genesis-hash constraint test. An earlier initial model-test attempt failed because EF Core 10 does not expose check-constraint metadata on the read-optimized model; the tests were updated to inspect the design-time model and passed on rerun.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
  - No PostgreSQL integration tests were run.
- **Related Git Commit:** `feat: add audit hash chain persistence schema` (`912e6642146a2d184d339ae963c18b874d6ce56b9a17c105b3f10c9decf60ce5`)

## AI-017 — Atomic Audit Append and Concurrency Handling

- **Task:** Integrate the approved ADR-18 hash calculator into the Infrastructure append path and atomically persist each event with global chain-head advancement.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Prompt summary:** Implement append transaction and PostgreSQL head locking per ADR-07; return normalized event time and committed chain metadata; test sequential, concurrent, rollback, and invalid-head behavior without changing Domain/Infrastructure boundaries, ADR-18, or ADR-19.
- **AI contribution:** Updated the Infrastructure appender to begin a transaction, lock and validate the singleton global head using `SELECT FOR UPDATE`, calculate the checked next position, read the previous hash, compute the digest through the existing ADR-18 calculator, insert the event, update the head, and commit. The event insert and head update share the same transaction. The appender surfaces missing/invalid head state, and transaction disposal rolls back known failures before commit. No automatic retries or exactly-once behavior were added. Application-owned append metadata and result types carry the normalized Domain timestamp and committed position, hashes, and canonicalization version.
- **Review corrections:** Final review found stale ADR-18 wording that described the adapter as unwired, an unqualified architecture statement about rollback, and a stale AI-015 status sentence. The ADR status now reflects AI-017 wiring without claiming PostgreSQL runtime validation; the architecture text qualifies the historical AI-015 status, records the subsequent AI-017 integration without claiming PostgreSQL runtime verification, and limits guaranteed rollback to failures before commit while preserving ADR-07's uncertain-commit qualification. No source code, tests, database, or migrations were changed in this documentation follow-up.
- **Files modified or added:**
  - `docs/architecture-decisions.md`
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
  - `src/AuditLog.Application/AuditEvents/Append/AppendAuditEventResult.cs`
  - `src/AuditLog.Application/AuditEvents/Append/AppendAuditEventUseCase.cs`
  - `src/AuditLog.Application/AuditEvents/Append/AuditEventAppendMetadata.cs` — created.
  - `src/AuditLog.Application/AuditEvents/Append/IAuditEventAppender.cs`
  - `src/AuditLog.Infrastructure/Hashing/AuditEventHashCalculator.cs`
  - `src/AuditLog.Infrastructure/Persistence/AuditEventAppender.cs`
  - `src/AuditLog.Infrastructure/Persistence/AuditChainHeadStateValidator.cs` — created.
  - `src/AuditLog.Infrastructure/Persistence/Configurations/AuditChainHeadRecordConfiguration.cs`
  - `src/AuditLog.Infrastructure/Properties/AssemblyInfo.cs` — created.
  - `tests/AuditLog.UnitTests/Application/AuditEvents/Append/AppendAuditEventUseCaseTests.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/AuditLogDbContextModelTests.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/AuditChainHeadStateValidatorTests.cs` — created.
  - `tests/AuditLog.IntegrationTests/Persistence/AuditEventAppenderTests.cs`
  - `tests/AuditLog.IntegrationTests/Persistence/AtomicAuditEventAppenderTests.cs` — created.
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlAppendTestDatabaseFixture.cs` — created; reuses the exact `auditlog_integration_test` safety gate and does not migrate.
- **Database and migration safety at this milestone:** No database was accessed or changed, and no migration was generated or applied. The AI-016 migration precondition and empty-`audit_events` requirement still applied at this point; AI-024 and AI-027 later record safe generation and application to the dedicated database. PostgreSQL integration tests were added but not executed in this milestone. The existing migration-running fixture was not used for these tests.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditEventHashCalculatorTests|FullyQualifiedName~AppendAuditEventUseCaseTests|FullyQualifiedName~AuditChainHeadStateValidatorTests|FullyQualifiedName~AuditLogDbContextModelTests"` — passed: 37 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors. An earlier build attempt found a missing namespace import in the new integration tests; that was corrected before this successful build.
  - `git diff --check` — passed.
  - PostgreSQL integration tests were not run; schema deployment was not verified and no database was accessed.
- **Limitations at this milestone:** PostgreSQL row-locking and transaction rollback were covered by added integration tests but had not received runtime validation at this point. AI-026/AI-027 later report the PostgreSQL integration run, including append/concurrency coverage, against the dedicated database. Commit outcomes can still be uncertain as specified by ADR-07; no retry or idempotency guarantee is claimed.
- **Related Git Commit:** `feat: implement atomic audit chain append` (`0d8336739e7cf11fb6a46cb4edff045fd1a23cf1571db33d08f325997283366a`)

## AI-018 — Full-Chain Verification and API Endpoint

- **Task:** Implement synchronous full global-chain verification and `GET /audit/verify` according to FR-A04 and ADR-10, reusing the existing ADR-18 hash calculator.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Added Application-owned verification port, use case, result, inconsistency, and violation types; an Infrastructure verifier and independently testable evaluator; and an API controller/response with dependency-injection registration. Verification begins from position 1 and the 32-byte zero sentinel, checks contiguous positions, previous hashes, supported version-1 event hashes, and the final global head, and reports only the first inconsistency. Empty chains are valid only with the initialized position-0 zero-sentinel head. The event scan and head read are performed in one read-only PostgreSQL `Repeatable Read` transaction.
- **Contract and decision traceability:** Implements the technical design in ADR-05 (global chain/genesis), ADR-10 (full synchronous verification and route), and ADR-18 (existing version-1 envelope/calculator, unchanged); excludes retries and exactly-once behavior and adds no idempotency contract under ADR-19. The `isValid`, `checkedEventCount`, `firstInconsistency`, and optional event ID response shape follows the architecture recommendation as an implementation choice, not a newly approved stakeholder contract. FR-A04 retains its SRS status; this implementation does not rewrite requirements status.
- **API and access control:** Integrity failures are represented in the HTTP 200 verification result; database/operational errors are not converted into integrity failures and use the standard exception handling path. Runtime configuration assumes `ConnectionStrings:AuditLog` (or `ConnectionStrings__AuditLog`) and fails clearly if missing. ADR-13 records no selected authorization model; this implementation adds no custom policy and does not claim externally authorized access.
- **Files created or modified:**
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
  - `src/AuditLog.Api/AuditLog.Api.csproj`
  - `src/AuditLog.Api/AuditLog.Api.http`
  - `src/AuditLog.Api/Program.cs`
  - `src/AuditLog.Api/Controllers/AuditChainVerificationResponse.cs`
  - `src/AuditLog.Api/Controllers/AuditVerificationController.cs`
  - `src/AuditLog.Application/AuditEvents/Verification/AuditChainInconsistency.cs`
  - `src/AuditLog.Application/AuditEvents/Verification/AuditChainVerificationResult.cs`
  - `src/AuditLog.Application/AuditEvents/Verification/AuditChainVerificationViolation.cs`
  - `src/AuditLog.Application/AuditEvents/Verification/IAuditChainVerifier.cs`
  - `src/AuditLog.Application/AuditEvents/Verification/VerifyAuditChainUseCase.cs`
  - `src/AuditLog.Infrastructure/Persistence/Verification/AuditChainVerificationEvaluator.cs`
  - `src/AuditLog.Infrastructure/Persistence/Verification/AuditChainVerifier.cs`
  - `tests/AuditLog.UnitTests/Application/AuditEvents/Verification/VerifyAuditChainUseCaseTests.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/Verification/AuditChainVerificationEvaluatorTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditVerificationControllerTests.cs` — isolated controller mapping test; does not access PostgreSQL.
- **Migration and database safety at this milestone:** No database was accessed or changed; no migration was generated or applied. At that point, the existing initial migration and model snapshot did not include the chain columns or `audit_chain_head`. AI-024 later generated the guarded additive migration and AI-027 records its application to the dedicated database. No PostgreSQL integration tests were run as part of AI-018 itself.
- **Validation performed:** The first focused unit-test run exposed shared byte-array aliasing in synthetic records; the test data was corrected to mirror independently persisted hash columns. The focused verification unit-test rerun passed: 16 passed, 0 failed, 0 skipped. The isolated API controller mapping tests passed: 2 passed, 0 failed, 0 skipped; these tests call the controller directly and do not access PostgreSQL. `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` succeeded with 0 warnings and 0 errors. `git diff --check` passed.
- **Limitations at this milestone:** The specified transaction isolation/read-only behavior was established by source inspection only. AI-026/AI-027 later report valid-chain, tamper, restoration, and PostgreSQL integration results against the dedicated database; those results do not cover every corruption, environment, or operational condition. No stakeholder-approved authorization or external-exposure contract is recorded.
- **Related Git Commit:** `feat: add full audit chain verification endpoint` (`3ff680e175be3e7003860653c656f085c3c50116ff078f5a5c7a3038e7c17a6d`)

## AI-019A — Scenario A Query, Pagination and API Contract Proposal

- **Task:** Prepare query, pagination, append, and query API contracts for human review without changing the SRS or treating proposals as approved requirements.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Reviewed FR-A02, FR-A03, FR-A06, AC-A03/AC-A04, ADR-09, the existing event contract, append use case, and global chain-position model. Proposed exact metadata filters and half-open UTC timestamp bounds; deterministic ascending `chain_position` ordering; cursor pagination with a fixed first-page head-position upper bound; default page size 50 and maximum 200 as explicit implementation assumptions; validation and empty-result behavior; and `POST`/`GET /api/v1/audit-events` request and response contracts. The proposal excludes payload search, total counts, retries, and idempotency behavior.
- **Proposal status and scope:** AI-019A is an unapproved proposal; AI-019B implemented selected query assumptions without converting them into stakeholder-approved requirements. The SRS retains clarification needs for FR-A06, and no external authorization contract was selected; the SRS and `GET /audit/verify` contract were unchanged.
- **Files modified:**
  - `docs/architecture.md`
  - `docs/architecture-decisions.md`
  - `docs/ai-usage-log.md`
- **Review and limitations:** Cross-checked the proposed fields against the existing Domain event and append use case, and cursor ordering against the persisted unique chain position. The upper-bound cursor is not a database snapshot across HTTP requests and assumes service append-only behavior for already committed positions. PostgreSQL was not accessed; no database tests, other tests, builds, or migrations were run.
- **Validation performed:** `git diff --check` — passed.
- **Proposed Git commit subject:** `docs: propose Scenario A query and API contracts`
- **Related Git Commit:** Not committed.

## AI-019B — Audit Event Query API

- **Task:** Implement only the Scenario A query capability based on AI-019A assumptions; do not implement or modify append behavior.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Added an Application query port/use case/result contract and an EF Core `AsNoTracking` reader ordered by `chain_position`. Added only `GET /api/v1/audit-events`, query validation and response DTOs, API composition-root registrations, authenticated opaque continuation tokens using ASP.NET Core Data Protection, and example `.http` requests. Query implements the documented metadata filters, UTC half-open timestamp range, default page size 50 and maximum 200, and a chain-head upper bound with keyset continuation. A broader interim edit briefly included append-route files; those were removed when the task was narrowed. AI-019B itself did not implement the append endpoint or change existing append logic; the separate AI-020 entry records the subsequent HTTP route work.
- **Contract status and traceability:** These are implementation assumptions, not stakeholder-approved requirements or formal SRS acceptance. FR-A02/FR-A03 and AC-A03/AC-A04 retain their SRS status; FR-A06 retains its SRS clarification status beyond the initial ADR-17 event contract. ADR-18 is unchanged. No total count, retry, idempotency, update/delete endpoint, authorization policy, or Scenario B/C behavior was added.
- **Files modified or added (26):**
  - `docs/architecture.md`
  - `docs/architecture-decisions.md`
  - `docs/ai-usage-log.md`
  - `src/AuditLog.Api/AuditLog.Api.http`
  - `src/AuditLog.Api/Program.cs`
  - `src/AuditLog.Api/Controllers/AuditEventQueryItemResponse.cs`
  - `src/AuditLog.Api/Controllers/AuditEventQueryRequest.cs`
  - `src/AuditLog.Api/Controllers/AuditEventQueryResponse.cs`
  - `src/AuditLog.Api/Controllers/AuditEventsController.cs`
  - `src/AuditLog.Api/DependencyInjection/AuditLogApiServiceCollectionExtensions.cs`
  - `src/AuditLog.Api/Services/IAuditEventContinuationTokenProtector.cs`
  - `src/AuditLog.Api/Services/AuditEventContinuationTokenProtector.cs`
  - `src/AuditLog.Api/Validation/AuditEventQueryRequestValidator.cs`
  - `src/AuditLog.Application/AuditEvents/Query/AuditEventQueryFilters.cs`
  - `src/AuditLog.Application/AuditEvents/Query/AuditEventQuery.cs`
  - `src/AuditLog.Application/AuditEvents/Query/AuditEventQueryItem.cs`
  - `src/AuditLog.Application/AuditEvents/Query/AuditEventQueryResult.cs`
  - `src/AuditLog.Application/AuditEvents/Query/IAuditEventQueryReader.cs`
  - `src/AuditLog.Application/AuditEvents/Query/QueryAuditEventsUseCase.cs`
  - `src/AuditLog.Infrastructure/Persistence/AuditEventQueryReader.cs`
  - `tests/AuditLog.UnitTests/AuditLog.UnitTests.csproj`
  - `tests/AuditLog.UnitTests/Application/AuditEvents/Query/QueryAuditEventsUseCaseTests.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/AuditEventQueryReaderTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditEventsControllerTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditEventQueryRequestValidatorTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditEventContinuationTokenProtectorTests.cs`
- **Prior interim validation (not validation of the final query-only diff):**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true` — passed: 108 passed, 0 failed, 0 skipped.
  - The filtered API/controller/validation/token command was observed passing 17 tests before the final query-only cleanup and the added empty-ID validation case. A later rerun was interrupted and did not produce a result.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors. Earlier compile attempts found a nullable conditional-expression issue and a test string-concatenation issue; both were corrected before this successful build.
- **Test-only follow-up:** Added an independent query-reader test with records immediately before, exactly at, and immediately after `timestampTo`, without an `eventId` filter. It asserts only the record before the exclusive boundary is returned.
- **Final validation evidence:**
  - Full solution build — succeeded; all 6 projects.
  - Focused query unit tests — 7 passed, 0 failed, 0 skipped.
  - API-focused integration tests — 16 passed, 0 failed, 0 skipped.
  - `git diff --check` — previously completed without errors.
- **Integration validation at this milestone:** An earlier full-suite run had 9 failures while the PostgreSQL `audit_chain_head` schema was absent and the `AUDITLOG_TEST_CONNECTION_STRING` safety gate was enforced. This was an unsuccessful historical run, not passing PostgreSQL evidence. AI-024 later generated the guarded additive migration, and AI-026/AI-027 report a subsequent 60/60 PostgreSQL integration-project run and 3/3 focused verifier tests against `auditlog_integration_test`.
- **Database and migration safety at this milestone:** No migration had yet been generated or applied, and the then-current model snapshot lacked the chain schema. AI-024 and AI-027 record the subsequent additive migration and its application only to the dedicated disposable database. Later PostgreSQL results cover the reported test cases and do not establish every acceptance criterion or environment.
- **Limitations:** The API tests call controllers directly and verify DI resolution; they do not exercise a live HTTP host or PostgreSQL. The in-memory EF query tests do not prove Npgsql translation, database collation behavior, or runtime pagination under concurrency. Data Protection keys must be persisted/shared where tokens must survive restarts or work across instances. ADR-13 records no approved authorization model for external exposure; this endpoint adds none.
- **Review status:** Included in the consolidated final review below; overall result PASS, with no Critical or Major findings.
- **Related Git Commit:** `feat: add audit event query and keyset pagination` (`2fd6a5c479519d91e818b4104bbbd2ac94fc9594051a3151a605a2b0b6776137`)

## AI-020 — Scenario A Audit Event Append HTTP API

- **Task:** Add only the HTTP append capability to the existing Scenario A audit-event API.
- **Date:** 28 December 2026.
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Added `POST /api/v1/audit-events` to the existing controller. The endpoint validates required event fields and object payloads, then reuses `AppendAuditEventUseCase`, its `TimeProvider`-based server-generated event ID/UTC timestamp, and the existing atomic Infrastructure appender. Success returns `201 Created` with event ID, timestamp, and chain position; `CreatedAtAction` targets the existing query resource filtered by event ID. Invalid input returns `400` Problem Details; operational appender failures remain operational errors. Only the missing append DI registrations were added; existing query registrations and behavior were preserved.
- **Contract status and scope:** The HTTP contract is an implementation assumption, not formal SRS acceptance. FR-A06 retains its SRS clarification status. The caller-supplied actor ID is not treated as authenticated identity; no authentication/authorization, retry/idempotency, Scenario B/C, migration, or database changes were introduced. The existing Application/Domain/Infrastructure append semantics and hash-chain implementation were not modified.
- **Files modified or added (10):**
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
  - `src/AuditLog.Api/AuditLog.Api.http`
  - `src/AuditLog.Api/Controllers/AppendAuditEventRequest.cs`
  - `src/AuditLog.Api/Controllers/AppendAuditEventResponse.cs`
  - `src/AuditLog.Api/Controllers/AuditEventsController.cs`
  - `src/AuditLog.Api/DependencyInjection/AuditLogApiServiceCollectionExtensions.cs`
  - `src/AuditLog.Api/Validation/AppendAuditEventRequestValidator.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditEventAppendControllerTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditEventsControllerTests.cs`
- **Validation:** Full solution build — succeeded. Append/query API tests — 10 passed, 0 failed, 0 skipped. Existing append unit tests — 27 passed, 0 failed, 0 skipped. `git diff --check` — previously completed without errors.
- **Limitations:** The success controller test verifies `CreatedAtActionResult`, action name, and `eventId` route value; the generated HTTP `Location` header has not been directly verified through an executing HTTP host. The controller uses the standard `CreatedAtAction` mechanism targeting the query action. PostgreSQL append runtime behavior was later exercised in the AI-026/AI-027 integration runs against the dedicated database, but those cases do not establish all environments or operational guarantees. ADR-13 records no approved external authorization contract.
- **Review status:** Included in the consolidated final review below; overall result PASS, with no Critical or Major findings.
- **Related Git Commit:** `feat: add audit event append API` (`d2c16ca9e38bf085da483cacebbdc4174b684e0cecadcb71f6d0fa560e2b9376`)

## AI-021 — Scenario B: Retention, Redaction and Export Scaffolding

- **Task:** Implement the smallest provisional Scenario B capabilities supported by requirements, without treating unapproved assumptions as decisions.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution at this phase:** Added an optional retention-duration representation only; it had no default, configuration binding, eligibility evaluation, or execution at this milestone. Added a separate recursive payload redaction projection; stored events and original hashes remain unchanged. Added an asynchronous streaming export use case over existing query pages, including event and chain evidence. AI-028 later added a pure elapsed-window evaluator without choosing an expiry outcome.
- **Implementation status and limitations:** These provisional capabilities do not satisfy all Scenario B acceptance criteria. No durable archival workflow, retention execution or deletion, export HTTP endpoint or delivery, or authorization policy was implemented. No stakeholder-approved retention duration/time basis, eligibility scope or exceptions/legal holds, archival destination/retrieval, or export format/delivery/authorization contract is recorded; these capabilities are excluded from the implemented scope.
- **Files modified or added:**
  - `docs/architecture.md`
  - `docs/stakeholder-clarifications.md`
  - `src/AuditLog.Application/AuditEvents/Retention/AuditRetentionPolicy.cs`
  - `src/AuditLog.Application/AuditEvents/Export/AuditEventExportItem.cs`
  - `src/AuditLog.Application/AuditEvents/Export/AuditEventRedactionProjection.cs`
  - `src/AuditLog.Application/AuditEvents/Export/ExportAuditEventsUseCase.cs`
  - `src/AuditLog.Application/AuditEvents/Query/AuditEventQueryItem.cs`
  - `src/AuditLog.Infrastructure/Persistence/AuditEventQueryReader.cs`
  - `src/AuditLog.Api/DependencyInjection/AuditLogApiServiceCollectionExtensions.cs`
  - `tests/AuditLog.UnitTests/Application/AuditEvents/Export/ExportAuditEventsUseCaseTests.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/AuditEventQueryReaderTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditEventsControllerTests.cs`
- **Validation:** Full solution build succeeded. Focused validation: 6 unit tests passed and 4 API tests passed. These focused results are not full-suite validation.
- **Commit status:** Implemented and validated; not committed. The Scenario B/C work has no confirmed commit hash.

## AI-022 — Scenario C: Client Account Access Audit Recording

- **Task:** Add a minimal structured client-account access audit recording capability using the existing append infrastructure.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Added `POST /api/v1/client-account-access-audits`, reusing the existing append use case and atomic appender. It records activity category, client/account identifiers, outcome, and optional correlation ID. The existing append use case supplies event ID and UTC timestamp.
- **Identity, query and completeness limitations:** Actor ID, activity category, and outcome are caller-supplied; actor ID is not authenticated identity, and no approved activity-category/outcome catalog or allow-list exists. AI-028 subsequently renamed the API request field to `assertedActorId` and records `actorIdentitySource: caller-supplied`; this clarifies provenance but does not authenticate the actor. Client ID and activity category are payload fields, not independently filterable by the current query API. The service does not instrument real-world access points or guarantee complete event capture. Regulator-specific authorization, portal, and reporting capabilities are not implemented. These are scope and acceptance boundaries; not all Scenario C acceptance criteria are satisfied.
- **Files modified or added:**
  - `src/AuditLog.Application/AuditEvents/ClientAccountAccess/RecordClientAccountAccessCommand.cs`
  - `src/AuditLog.Application/AuditEvents/ClientAccountAccess/RecordClientAccountAccessUseCase.cs`
  - `src/AuditLog.Api/Controllers/ClientAccountAccessAuditsController.cs`
  - `src/AuditLog.Api/Controllers/RecordClientAccountAccessRequest.cs`
  - `src/AuditLog.Api/Controllers/RecordClientAccountAccessResponse.cs`
  - `src/AuditLog.Api/Validation/RecordClientAccountAccessRequestValidator.cs`
  - `src/AuditLog.Api/DependencyInjection/AuditLogApiServiceCollectionExtensions.cs`
  - `src/AuditLog.Api/AuditLog.Api.http`
  - `tests/AuditLog.UnitTests/Application/AuditEvents/ClientAccountAccess/RecordClientAccountAccessUseCaseTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/ClientAccountAccessAuditsControllerTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/AuditEventsControllerTests.cs`
  - `docs/architecture.md`
  - `docs/stakeholder-clarifications.md`
- **Validation:** Full solution build succeeded. Focused validation: 2 unit tests passed and 7 API/controller tests passed. These focused results are not full-suite validation.
- **Commit status:** Implemented and validated; not committed. The Scenario B/C work has no confirmed commit hash.

## AI-023 — Design-Time Migration Connection Safety Gate

- **Task:** Restrict EF Core design-time migration contexts to the dedicated disposable PostgreSQL database and prevent targeting the configured application database.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Updated `AuditLogDbContextFactory` to require and parse both `AUDITLOG_MIGRATION_CONNECTION_STRING` and `ConnectionStrings__AuditLog` with `NpgsqlConnectionStringBuilder`. Validation requires the migration database to be `auditlog_integration_test` (case-insensitive), explicitly rejects `auditlogdb` and `auditlog_test`, and rejects matching host/port/database targets. Parse and validation errors are actionable and do not include connection-string contents or credentials. Application runtime configuration and integration-test gates were not changed.
- **Files modified or added:**
  - `src/AuditLog.Infrastructure/Persistence/AuditLogDbContextFactory.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/AuditLogDbContextFactorySafetyTests.cs`
  - `docs/ai-usage-log.md`
- **Validation:** Focused factory safety tests — 16 passed, 0 failed, 0 skipped using `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditLogDbContextFactorySafetyTests"`. Full solution build — succeeded for all 6 projects with 0 warnings and 0 errors using `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true`.
- **Database and migration safety at AI-023:** Tests validate connection-string parsing only; they do not open a connection. No database was accessed and no migration was generated or applied in this entry. AI-024 later generated the guarded migration, and AI-027 records its application only to `auditlog_integration_test`.
- **Safety boundary:** The same-target check compares parsed host, port, and database values; it cannot detect different host aliases or proxies that resolve to the same underlying database. The configured application connection must accurately identify the protected runtime target.
- **Related Git Commit:** Not committed.

## AI-024 — Additive Audit Chain Persistence Migration

- **Task:** Add the current audit-chain persistence model as a new additive EF Core migration without changing the historical initial migration.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Generated `20261228145232_AddAuditChainPersistence`, adding the four required chain columns, unique chain-position index, `audit_chain_head` table and primary key, configured check constraints, and the global position-0 zero-hash seed. Added a transactional `ACCESS EXCLUSIVE` table lock and explicit empty-`audit_events` precondition before adding required chain columns; existing events cause an actionable exception rather than fabricated chain values. The down migration also refuses to discard chain metadata while audit events exist. Updated the EF model snapshot.
- **Files modified or added:**
  - `src/AuditLog.Infrastructure/Persistence/Migrations/20261228145232_AddAuditChainPersistence.cs`
  - `src/AuditLog.Infrastructure/Persistence/Migrations/20261228145232_AddAuditChainPersistence.Designer.cs`
  - `src/AuditLog.Infrastructure/Persistence/Migrations/AuditLogDbContextModelSnapshot.cs`
  - `tests/AuditLog.UnitTests/Infrastructure/Persistence/AuditChainMigrationTests.cs`
  - `docs/ai-usage-log.md`
- **Validation:** Focused migration, model, and design-time safety tests — 21 passed, 0 failed, 0 skipped. Full solution build — succeeded for all 6 projects, 0 warnings and 0 errors. `dotnet ef migrations has-pending-model-changes` reported no model changes. `git diff --check` completed without errors. An initial SQL-script assertion was too specific about the provider’s rendered `DROP TABLE` text; it was corrected and the focused tests passed on rerun.
- **Scaffolding note:** The first `dotnet ef migrations add` attempt hit a SourceLink `RevisionId` build error. After an Infrastructure build with `SuppressImplicitGitSourceLink=true`, scaffolding succeeded with `--no-build`; no database connection was attempted.
- **Database and migration safety at generation time:** Migration scaffolding used syntactically valid placeholder targets and did not connect to PostgreSQL. No migration was applied, and no database was created, reset, or modified in AI-024. The historical initial migration was not changed.
- **Migration validation and scope:** The empty-table guard and generated DDL were validated through SQL generation and tests in this entry; AI-027 later records application and schema verification on `auditlog_integration_test` only. No other database was migrated, and this result does not establish rollout or recovery procedures for other environments.
- **Related Git Commit:** Not committed.

## AI-025 — Add EF Design Dependency to API Startup Project

- **Task:** Resolve the EF Core CLI error requiring the startup project to reference `Microsoft.EntityFrameworkCore.Design`.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **Finding and change:** `AuditLog.Api.csproj` was the EF CLI startup project and did not directly reference `Microsoft.EntityFrameworkCore.Design`; Infrastructure already used version `10.0.15` with `PrivateAssets=all` and the standard design-time `IncludeAssets`. No `Directory.Packages.props` was present. Added the same package version and metadata to the API startup project only.
- **Files modified or added:**
  - `src/AuditLog.Api/AuditLog.Api.csproj`
  - `docs/ai-usage-log.md`
- **Validation:** `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded for all 6 projects with 0 warnings and 0 errors. No tests were run for this package-reference-only change.
- **Database and migration safety:** No migration was generated or applied, and PostgreSQL was not accessed.
- **Related Git Commit:** Not committed.

## AI-026 — PostgreSQL Audit Chain Verifier Integration Tests

- **Task:** Exercise the real `AuditChainVerifier` against the dedicated PostgreSQL integration-test fixture, including safe tamper detection and restoration.
- **AI contribution:** Added valid-chain/genesis-sentinel, persisted-event tampering, and chain-head hash mismatch tests. Tests append their own events through the existing atomic appender, run in the non-parallel PostgreSQL append-test collection, snapshot original values, and restore and assert those values in `finally`. No production verifier logic or migration was changed.
- **Files modified or added:**
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlAuditChainVerifierTests.cs`
  - `docs/ai-usage-log.md`
- **Validation:** The user reports these completed PowerShell results: focused PostgreSQL verifier tests — 3 passed, 0 failed, 0 skipped, 19.1 seconds; complete integration-test project — 60 passed, 0 failed, 0 skipped, 29.4 seconds; full solution build — all 6 projects succeeded, 0 warnings, 0 errors; `git diff --check` passed. The focused tests reported were `VerifyAsync_WithPersistedChain_IsValidAndUsesGenesisSentinel`, `VerifyAsync_WithTamperedHeadHash_RestoresOriginalHeadAndReportsHeadMismatch`, and `VerifyAsync_WithTamperedPersistedEvent_RestoresOriginalEventAndReportsFirstMismatch`.
- **Database and restoration evidence:** The user confirms both PowerShell test variables target only `auditlog_integration_test`, and both tamper tests passed their original event/head restoration assertions. Fixture safety checks remained enabled. No migration, reset, truncate, drop, or table recreation was performed.
- **Agent-runner note:** An earlier agent-run focused attempt lacked `AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING` and failed all 3 tests during fixture initialization, before a connection or test body. The successful user-reported PowerShell runs above supersede that environment-only attempt.
- **Scope limitation:** These tests validate verifier and restoration behavior against the configured disposable database, not all PostgreSQL inputs, deployments, or operational conditions. Scenario B/C capabilities not selected for implementation and stakeholder approval boundaries are documented in the requirements and clarification records.
- **Related Git Commit:** Not committed.

## AI-027 — Reconcile PostgreSQL Chain Migration and Runtime Status

- **Task:** Update architecture status using the completed disposable-database migration and PostgreSQL integration evidence, without changing production code or tests.
- **AI contribution:** Clarified that AI-016's model-only state was superseded by AI-024's additive migration, and that the migration was subsequently applied to `auditlog_integration_test`. Preserved the historical milestone records and distinguished tested disposable-database behavior from deployment approval and stakeholder acceptance.
- **Database evidence:** The user reports that migration `20261228145232_AddAuditChainPersistence` applied successfully to `auditlog_integration_test`; `audit_events` was empty beforehand; migration history and resulting schema were verified in pgAdmin; and the global genesis head was initialized at position 0 with the 32-byte zero hash. The migration was not applied to any other database as part of this work.
- **Validation evidence:** As recorded in AI-026, the user reports the full PostgreSQL integration suite passed 60/60 and focused verifier tests passed 3/3, including exact restoration assertions for event and head tampering. The reported full solution build succeeded across 6 projects with 0 warnings and 0 errors; `git diff --check` passed. Tests and builds were not rerun for this documentation correction.
- **Files modified:**
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
- **Scope limitations:** Migration verification is limited to the dedicated disposable database. This assessment does not establish an operational rollout or recovery procedure for other environments. Scenario B policy/execution and Scenario C business/access-control choices have no recorded stakeholder approval and are documented scope boundaries.
- **Related Git Commit:** Not committed.

## AI-028 — Non-Destructive Retention Evaluation and Explicit Actor Provenance

- **Task:** Add bounded, non-destructive Scenario B retention-window evaluation and clarify the Scenario C actor-identity source.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot Chat in VS Code — Agent mode.
- **AI contribution:** Added `AuditRetentionWindowEvaluator`, which checks whether an explicitly configured duration has elapsed between an event timestamp and a supplied evaluation instant. It has no default, configuration binding, eligibility scope, schedule, expiry action, archive, deletion, or mutation; negative durations fail explicitly. Renamed the Scenario C request field to `assertedActorId`, mapped it to the existing event `ActorId`, and added the payload marker `actorIdentitySource: caller-supplied`. The ADR-18 hash envelope and database schema were unchanged.
- **Files modified or added:**
  - `docs/requirements.md`
  - `docs/architecture.md`
  - `docs/stakeholder-clarifications.md`
  - `docs/ai-usage-log.md`
  - `src/AuditLog.Application/AuditEvents/Retention/AuditRetentionWindowEvaluator.cs`
  - `src/AuditLog.Application/AuditEvents/ClientAccountAccess/RecordClientAccountAccessCommand.cs`
  - `src/AuditLog.Application/AuditEvents/ClientAccountAccess/RecordClientAccountAccessUseCase.cs`
  - `src/AuditLog.Api/Controllers/RecordClientAccountAccessRequest.cs`
  - `src/AuditLog.Api/Controllers/ClientAccountAccessAuditsController.cs`
  - `src/AuditLog.Api/Validation/RecordClientAccountAccessRequestValidator.cs`
  - `src/AuditLog.Api/AuditLog.Api.http`
  - `tests/AuditLog.UnitTests/Application/AuditEvents/Retention/AuditRetentionWindowEvaluatorTests.cs`
  - `tests/AuditLog.IntegrationTests/Api/ClientAccountAccessAuditsControllerTests.cs`
- **Validation:** Retention evaluator unit tests — 7 passed, 0 failed, 0 skipped. Client-account recording use-case tests — 2 passed, 0 failed, 0 skipped. Focused client-account access controller/API tests — 5 passed, 0 failed, 0 skipped. Full solution build using `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — all 6 projects succeeded, 0 warnings, 0 errors. `git diff --check` passed.
- **Database and migration safety:** No database was accessed, no migration was generated or applied, and no integration-test or migration safety gate was changed.
- **Documented scope boundaries:** No stakeholder approval is recorded for the retention time basis or policy outcomes. No retention execution, durable archival/retrieval, authorized HTTP export/delivery, or approved redaction policy was added. Scenario C has no authenticated actor capture, access-point instrumentation/completeness guarantee, approved filters/reporting, or regulator authorization. `assertedActorId` clarifies caller provenance but does not authenticate the actor.
- **Commit status:** Implemented and validated to the scoped extent above; not staged or committed.

### Consolidated validation, review and commit record

- **PostgreSQL integration evidence:** The user-reported PostgreSQL integration project run passed 60 tests, and focused verifier tests passed 3 tests, against `auditlog_integration_test` only (AI-026/AI-027). Both tamper tests restored the original persisted event/head values. This superseded the earlier 9-failure run, which occurred before the chain schema was available and while the `AUDITLOG_TEST_CONNECTION_STRING` safety gate was enforced. The six AI-014 JSONB cases also passed against the dedicated database for representative inputs. These results do not validate every acceptance criterion, deployment environment, or operational condition; the entire solution test suite is not claimed to have passed.
- **Final Copilot review:** PASS, with no Critical or Major findings. One Minor finding was recorded: the generated HTTP `Location` header was not directly verified through a hosted HTTP pipeline; the controller test verifies `CreatedAtAction` metadata. The reviewer initially described the latest validation as unverified because it was prohibited from running commands. Subsequent build and focused-test outputs were supplied and succeeded.
- **Commit status and proposed subject:** AI-011 through AI-018, AI-019B, and AI-020 are committed; their verified subjects and hashes are listed in their entries. AI-019A is an uncommitted proposal. AI-021 through AI-028 are implemented/documented and validated to the scoped extent stated in their entries, and are not committed. The proposed subject for the consolidated Scenario B/C work is `feat: add scenario B and C audit capabilities`; it is a proposal, not an existing commit.

---

# 6. Assessment Integrity Statement

This log is intended to provide a transparent record of AI assistance throughout the AuditLogService assessment.

AI tools are used as engineering assistants. Requirements interpretation, design decisions, code review, validation, and final acceptance remain subject to human judgement.

The final deliverable must reflect the actual work performed, including AI contributions, human modifications, rejected suggestions, and validation evidence.
