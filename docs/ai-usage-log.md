# AI Usage Log – AuditLogService

## 1. Purpose

This document records actual AI-assisted engineering activities performed during the AuditLogService assessment.

The objective is to maintain transparency about how AI tools were used during requirements analysis, architecture design, implementation planning, coding, testing, and documentation.

All entries must reflect actual interactions, human decisions, file changes, and validation results. AI-generated suggestions must not be represented as automatically accepted or verified.

## 2. AI Tools

- GitHub Copilot Chat in Visual Studio Code.
- Chat mode used where applicable: Ask, Agent, or Edit.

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
**Mode:** Ask / Agent / Edit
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
**AI Tool:** GitHub Copilot Chat
**Interaction Mode:** Ask

### Objective

Generate the initial Software Requirements Specification (SRS) based on the AuditLogService assessment scenarios and project instructions.

### Prompt / Instruction

Used the SRS generation prompt provided during the project requirements phase. Asked Copilot to analyse the assessment scenarios and prepare a structured SRS, keeping unclear requirements and business decisions identifiable.

### AI Contribution

Generated the initial SRS covering the assessment scenarios, functional requirements, non-functional requirements, security considerations, acceptance criteria, and open questions.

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
**AI Tool:** GitHub Copilot Chat
**Interaction Mode:** Ask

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
**AI Tool:** GitHub Copilot Chat
**Mode:** Ask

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
- Retained unresolved decisions as open items instead of treating assumptions as confirmed requirements.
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
**AI Tool:** GitHub Copilot Chat
**Mode:** Ask

### Objective

Plan and review the .NET solution structure and project scaffolding for AuditLogService.

### Prompt Summary

Asked GitHub Copilot to review the repository instructions, requirements, architecture, architecture decisions, and README before proposing the .NET solution and project scaffolding commands.

Requested recommendations for project boundaries, project references, NuGet packages, target framework, nullable settings, and verification commands without generating or modifying application code.

### AI Contribution

- Proposed a six-project solution structure using .NET 10.
- Recommended project references based on the approved layered architecture.
- Identified required and deferred NuGet packages.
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
- Accepted the proposed project references and deferred feature-specific NuGet packages.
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
**AI Tool:** GitHub Copilot Chat
**Mode:** Ask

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
- Identified unresolved hash-chain and idempotency decisions.
- Produced a refined event contract proposal and stakeholder clarification questions.
- Rechecked requirement identifiers against the SRS.

### Files Created / Modified

- `docs/architecture-decisions.md`
- `docs/architecture.md`
- `docs/ai-usage-log.md`

### Human Review

Reviewed the initial and refined Copilot proposals.

Accepted the seven initial event-field assumptions for the assessment while preserving the distinction between project-level assumptions and original business requirements.

Confirmed the layered architecture boundaries and deferred unresolved hash-chain and idempotency decisions.

### Accepted / Modified / Rejected

- Accepted service-generated Guid event identity as the initial project assumption.
- Accepted non-empty EventType and ActorId as initial requirements of the project-level contract.
- Accepted optional ResourceType and ResourceId as a pair.
- Accepted optional structured JSON payload.
- Accepted service-generated UTC DateTimeOffset timestamp.
- Retained event immutability.
- Deferred value objects until additional validation rules justify them.
- Kept canonical hash serialization, chain scope, genesis behaviour, ordering, and concurrency unresolved.
- Kept idempotency as a separate open decision.
- No C# implementation or business functionality was generated in this phase.

### Validation Performed

- Reviewed the proposed field semantics and nullability.
- Checked requirement traceability against `docs/requirements.md`.
- Confirmed Application does not directly manage EF Core transactions.
- Confirmed Infrastructure owns database transaction and concurrency implementation.
- Preserved unresolved architecture decisions as open items.

### Test Results

Not applicable. This was a design and documentation phase. No application code or automated tests were added.

### Related Git Commit

`6c856f3` – `docs: record domain contract decisions and AI usage`

---

## AI-006: Initial AuditEvent Domain Entity Implementation and Unit Testing

**Date:** 26 December 2026

**Task:** Initial AuditEvent Domain Entity Implementation and Unit Testing

**AI Tool:** GitHub Copilot Chat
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
**AI Tool:** GitHub Copilot Chat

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
- `ActorId` remains a provisional command input pending the authentication and authorization design.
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
**AI Tool:** GitHub Copilot Chat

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

### Known Limitations

- Hash-chain generation and concurrency coordination are not implemented in this phase.
- API dependency injection and application startup migration are not implemented.
- Integration tests currently use a configured local PostgreSQL test database.

### Related Git Commit

- `88b64e1` – `feat: add PostgreSQL audit event persistence`
- `b142e38` – `docs: record PostgreSQL persistence AI activity`

---

## AI-009: Hash-chain architecture documentation and decision approval

**Date:** 27 December 2026
**Project:** AuditLogService
**Phase:** Hash-Chain Architecture Documentation — Scenario A
**AI Tool:** GitHub Copilot Chat — Agent mode

### Objective

Document the reviewed and human-approved hash-chain architecture decisions for AuditLogService.

### Prompt Summary

Copilot was instructed to update the architecture documentation to reflect the approved hash-chain design, verification workflow, persistence requirements, security limitations, migration prerequisites, implementation sequence, and related ADR decisions. The task was restricted to documentation. This is a prompt summary, not a verbatim prompt transcript.

### AI Contribution

- Updated the architecture and ADR documentation to capture the approved global SHA-256 hash chain, versioned JCS canonicalization approach, genesis hash, and chain positions.
- Documented PostgreSQL chain-head locking, atomic transaction boundaries, verification behavior, tampering detection, security limitations, and migration prerequisites.
- Recorded the approved `GET /audit/verify` route and the remaining implementation and migration gates.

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

### AI-010 — Finalize Versioned Hash Envelope Contract

- **Task:** Finalize the version-1 hash-envelope contract in ADR-18 before beginning hash-chain implementation.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat — Agent mode.
- **Prompt summary:** Update `docs/architecture-decisions.md` to document the human-approved version-1 hash envelope, including property names, JSON types, exact representations, JCS ordering, and implementation decisions that remain open.
- **AI contribution:** Updated ADR-18's summary and detailed decision record. Documented all nine envelope properties: `eventId`, `eventType`, `actorId`, `resourceType`, `resourceId`, `payload`, `timestamp`, `previousHash`, and `canonicalizationVersion`. Clarified exact string preservation, explicit JSON nulls, recursive payload canonicalization, timestamp formatting, previous-hash representation, UTF-8 encoding, and SHA-256 hashing. Kept JCS dependency selection and numeric compatibility/rejection behavior open for evaluation.
- **Files created/modified:** Modified `docs/architecture-decisions.md` only.
- **Human review:** Reviewed the actual Git diff and confirmed that the documented envelope matches the approved technical decisions. Confirmed that numeric compatibility, PostgreSQL `jsonb` round-trip behavior, and JCS implementation selection remain unresolved and must be settled before implementation.
- **Decision:** Accepted after human review.
- **Validation performed:** `git diff --check` completed successfully. Documentation-only change; no build or tests run.
- **Related Git commit:**

`2b3ae98` – `docs: finalize versioned hash envelope contract`

## AI-011 — Implement Infrastructure JCS Canonicalizer

- **Task:** Add the RFC 8785 canonicalization adapter for the approved AuditEvent hash envelope.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat — Agent mode.
- **Prompt summary:** Install the approved `Jcs.Net` 0.2.0 package in Infrastructure only; implement a small adapter and focused tests for canonical bytes and strict input handling; update ADR-18 and this log. Do not implement the hash chain or access PostgreSQL.
- **AI contribution:** Added an Infrastructure adapter using the package's `JsonCanonicalizer.CanonicalizeToUtf8(JsonElement)` API. Added recursive checks for negative zero, non-finite/out-of-range and underflowing numbers, U+0000, and the 64-level nesting limit. Duplicate property detection is performed by Jcs.Net on the original `JsonElement`. Added tests for RFC canonical bytes, UTF-16 ordering, escaping, nested data, duplicate keys, numeric cases, U+0000, and depth.
- **Files created/modified:**
  - `src/AuditLog.Infrastructure/AuditLog.Infrastructure.csproj` — added `Jcs.Net` 0.2.0.
  - `src/AuditLog.Infrastructure/Hashing/AuditEventCanonicalizer.cs`
  - `tests/AuditLog.UnitTests/AuditLog.UnitTests.csproj` — added Infrastructure project reference.
  - `tests/AuditLog.UnitTests/Infrastructure/Hashing/AuditEventCanonicalizerTests.cs`
  - `docs/architecture-decisions.md` — recorded the selected package, adapter constraints, PostgreSQL JSONB U+0000 restriction, and pending JSONB round-trip validation.
  - `docs/architecture.md` — updated directly related implementation status and sequence to reflect the selected package.
  - `docs/ai-usage-log.md`
- **Review performed:** The focused review confirmed the adapter uses the Jcs.Net 0.2.0 `JsonElement` API on the original input, leaving RFC 8785 property ordering and recursive duplicate-name detection to the library. It confirmed the negative-zero sign-bit check, finite binary64 range check, underflow detection, U+0000 validation, and 64-container-level limit. Review corrections clarified the U+0000 exception parameter name, added nested U+0000 cases, corrected stale JCS-selection status in the architecture documentation, and clarified that canonicalization is not yet wired into append persistence. Human approval remains pending.
- **Scope confirmation:** No Domain/API behavior, hash-chain persistence, migrations, or requirements were changed. No PostgreSQL database was connected to, modified, or tested.
- **Validation performed:**
  - `dotnet add .\src\AuditLog.Infrastructure\AuditLog.Infrastructure.csproj package Jcs.Net --version 0.2.0` — package installed and restore succeeded.
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj` — blocked by the repository's Source Link revision error.
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true` — final review run passed: 55 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — final review build succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
  - PostgreSQL integration tests were not run because database access was explicitly out of scope.
- **Related Git Commit:**

  `feat: implement infrastructure JCS canonicalizer`

## AI-012 — Normalize append timestamps to microsecond precision

- **Task:** Apply the approved ADR-17 timestamp precision rule to the Scenario A append use case.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat — Agent mode.
- **Prompt summary:** Normalize the service acceptance timestamp to UTC and truncate sub-microsecond precision before creating the Domain event; ensure the result uses the same timestamp; add focused unit tests; do not modify infrastructure or database behavior.
- **AI contribution:** Updated `AppendAuditEventUseCase` to convert the injected `TimeProvider` timestamp to UTC and truncate ticks below one microsecond before calling `AuditEvent.Create`. The same normalized timestamp is used in the append result. Added tests for truncation and preservation of an already microsecond-aligned timestamp.
- **Files modified:**
  - `src/AuditLog.Application/AuditEvents/Append/AppendAuditEventUseCase.cs`
  - `tests/AuditLog.UnitTests/Application/AuditEvents/Append/AppendAuditEventUseCaseTests.cs`
  - `docs/ai-usage-log.md`
- **Human review:** Pending.
- **Scope confirmation:** No Domain, Infrastructure, API, database schema, migration, or requirements files were modified. No PostgreSQL database was accessed. No retry, idempotency, or exactly-once behavior was introduced.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AppendAuditEventUseCaseTests"` — passed: 8 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
- **Proposed Git commit subject:** `fix: truncate audit event timestamps to microsecond precision`
- **Related Git Commit:**

  fix: truncate audit event timestamps to microsecond precision

## AI-013 — PostgreSQL integration-test safety gate

- **Task:** Prevent the integration-test fixture from targeting the protected `auditlog_test` database.
- **Date:** 27 December 2026
- **AI tool/mode:** GitHub Copilot Chat — Agent mode.
- **Prompt summary:** Reject the protected database before connection or migration, retain existing database-name and development-database safeguards, and test the safety gate without accessing PostgreSQL.
- **AI contribution:** Added an unconditional, case-insensitive `auditlog_test` rejection before context configuration and migration. Added an internal initialization seam to substitute the migration operation and inject an EF Core connection interceptor in focused tests. The tests cover the protected name with and without development configuration, a distinct test database, and the existing safety checks. The protected-name tests assert zero observed connection-open attempts and no migration callback; a positive-control test confirms the interceptor counts and stops an EF Core open attempt before any connection is opened.
- **Files modified:**
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixture.cs`
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixtureSafetyTests.cs` — created.
  - `docs/ai-usage-log.md`
- **Human review:** Pending.
- **Scope confirmation:** No application, schema, migration, or requirements files were modified. No PostgreSQL database was accessed and no migration was run. A separate disposable test database must still be provisioned and selected by the operator; the name checks alone cannot prove disposability.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.IntegrationTests\AuditLog.IntegrationTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~PostgreSqlTestDatabaseFixtureSafetyTests"` — final run passed: 7 passed, 0 failed, 0 skipped. The tests use substituted callbacks; the positive-control open attempt is stopped by an interceptor before connection to PostgreSQL.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
- **Proposed Git commit subject:** `test: protect auditlog_test from integration migrations`
- **Related Git Commit:**

test: protect auditlog_test from integration migrations

## AI-014 — Add PostgreSQL JSONB JCS round-trip coverage

- **Task:** Validate whether PostgreSQL `jsonb` storage and retrieval preserve the existing Infrastructure JCS canonical UTF-8 bytes.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot SDK in VS Code — coding assistant.
- **Prompt summary:** Add focused PostgreSQL JSONB round-trip integration tests using the existing canonicalizer; require the explicit `AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING` to target only `auditlog_integration_test`; preserve AI-013 safeguards; do not migrate or access application tables; document implementation, actual validation, and limitations.
- **AI contribution:** Added six representative JSON round-trip cases using the existing `AuditEventCanonicalizer`, a temporary JSONB table, one PostgreSQL connection/transaction, and exact UTF-8 byte comparison. Added a pre-connection database-name validator that retains the AI-013 protected-database, `_test` suffix, and configured-development-database checks. Updated ADR-18 and architecture documentation with the test scope and known JSONB/JCS profile limitations.
- **Files modified:**
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixture.cs`
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlTestDatabaseFixtureSafetyTests.cs`
  - `tests/AuditLog.IntegrationTests/Persistence/PostgreSqlJsonbCanonicalizationTests.cs` — created.
  - `docs/architecture-decisions.md`
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
- **Human review:** Pending.
- **Scope and limitations:** No application migrations or application-table access were added. PostgreSQL `jsonb` cannot represent U+0000 and collapses duplicate property names; the existing JCS adapter rejects those values. JSONB can represent some numbers outside the adapter's finite binary64 profile, which remain unsupported hash-profile inputs. The supplied successful integration-test run is recorded as targeting `auditlog_integration_test`, as the test's pre-connection gate rejects any other database name; the actual connection string is not recorded. The result covers only the six cases, not all JSONB values.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditEventCanonicalizerTests"` — passed: 21 passed, 0 failed, 0 skipped.
  - `dotnet test .\tests\AuditLog.IntegrationTests\AuditLog.IntegrationTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~PostgreSqlTestDatabaseFixtureSafetyTests"` — passed: 14 passed, 0 failed, 0 skipped. The new tests validate missing/different database names and preservation of the development-database guard without opening PostgreSQL connections.
  - Initial Copilot attempt to run the JSONB integration tests failed before database access because `AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING` was missing.
  - `dotnet test AuditLogService.sln --filter "FullyQualifiedName~PostgreSqlJsonbCanonicalizationTests" -p:SuppressImplicitGitSourceLink=true` — executed successfully: 6 passed, 0 failed, 0 skipped in `AuditLog.IntegrationTests`. `AuditLog.UnitTests` reported no matching tests for this filter; this is expected because the targeted tests belong to `AuditLog.IntegrationTests`. The build succeeded with one warning for that unmatched unit-test filter.
  - The full unit-test suite was not executed as part of this filtered run.
  - `git diff --check` — passed.
- **Proposed Git commit subject:** `test: add PostgreSQL JSONB JCS round-trip coverage`
- **Related Git Commit:** Not committed.

## AI-015 — Implement the approved hash envelope and SHA-256 digest

- **Task:** Construct the approved ADR-18 version-1 hash envelope and calculate its SHA-256 digest in Infrastructure.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot SDK in VS Code — coding assistant.
- **Prompt summary:** Implement ADR-18 exactly using the existing JCS adapter; add focused unit tests for envelope bytes, deterministic SHA-256, field sensitivity, validation, version, and digest representation. Do not integrate with persistence or sequencing.
- **AI contribution:** Added an Infrastructure hash calculator that writes all nine approved envelope properties, including explicit nulls, formats the event ID, timestamp, and previous hash per ADR-18, passes the JSON to the existing canonicalizer, and computes SHA-256 over the canonical UTF-8 output. It returns the raw 32-byte digest, rejects invalid previous-hash lengths and timestamps outside the approved UTC/microsecond profile, and does not alter append or persistence behavior. Added fixed canonical-byte and independently calculated digest-vector tests, deterministic and field-sensitivity tests, and invalid/unsupported-input coverage.
- **Files modified:**
  - `src/AuditLog.Infrastructure/Hashing/AuditEventHashCalculator.cs` — created.
  - `tests/AuditLog.UnitTests/Infrastructure/Hashing/AuditEventHashCalculatorTests.cs` — created.
  - `docs/architecture.md`
  - `docs/ai-usage-log.md`
- **Review status:** Awaiting human review.
- **Scope confirmation:** No changes to the ADR-18 contract, existing canonicalizer behavior, Domain or Application code, append persistence, chain sequencing, API, database schema, or migrations. No PostgreSQL access.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditEventCanonicalizerTests|FullyQualifiedName~AuditEventHashCalculatorTests"` — passed: 40 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
- **Proposed Git commit subject:** `feat: add audit event hash envelope calculation`
- **Related Git Commit:** Not committed.

## AI-016 — Chain Persistence Schema (EF Model Only; Migration Deferred)

- **Task:** Define and test the Infrastructure-owned EF Core model for the approved global audit hash chain, without generating or applying a migration.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot SDK in VS Code — coding assistant.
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
- **Review status:** Awaiting human review.
- **Migration status and safety:** Migration generation is deferred. The documented precondition under ADR-14 and Implementation Gate 2 requires inspection of the intended PostgreSQL database and explicit migration/reset approval before generating the chain migration. No database was accessed or inspected; no migration was generated or applied; no records were backfilled, reordered, rewritten, or deleted. The empty-`audit_events` requirement remains in force unless a separate backfill policy is approved.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditLogDbContextModelTests"` — passed: 3 passed, 0 failed, 0 skipped, including the genesis-hash constraint test. An earlier initial model-test attempt failed because EF Core 10 does not expose check-constraint metadata on the read-optimized model; the tests were updated to inspect the design-time model and passed on rerun.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors.
  - `git diff --check` — passed.
  - No PostgreSQL integration tests were run.
- **Proposed Git commit subject:** `feat: add audit hash chain persistence schema`
- **Related Git Commit:** Not committed.

## AI-017 — Atomic Audit Append and Concurrency Handling

- **Task:** Integrate the approved ADR-18 hash calculator into the Infrastructure append path and atomically persist each event with global chain-head advancement.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot SDK in VS Code — coding assistant.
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
- **Review status:** Awaiting human review.
- **Database and migration safety:** No database was accessed or changed, and no migration was generated or applied. AI-016 migration generation remains blocked on inspection of the intended database and explicit migration/reset approval; the empty-`audit_events` precondition remains. PostgreSQL integration tests were added but not executed because schema availability in the dedicated disposable database is unverified and the chain migration has not been generated. The existing migration-running fixture was not used for these tests.
- **Validation performed:**
  - `dotnet test .\tests\AuditLog.UnitTests\AuditLog.UnitTests.csproj -p:SuppressImplicitGitSourceLink=true --filter "FullyQualifiedName~AuditEventHashCalculatorTests|FullyQualifiedName~AppendAuditEventUseCaseTests|FullyQualifiedName~AuditChainHeadStateValidatorTests|FullyQualifiedName~AuditLogDbContextModelTests"` — passed: 37 passed, 0 failed, 0 skipped.
  - `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` — succeeded: 0 warnings, 0 errors. An earlier build attempt found a missing namespace import in the new integration tests; that was corrected before this successful build.
  - `git diff --check` — passed.
  - PostgreSQL integration tests were not run; schema deployment was not verified and no database was accessed.
- **Limitations:** PostgreSQL row-locking and transaction rollback behavior are covered by added integration tests but remain unverified until the chain schema is safely deployed to the dedicated disposable database. A commit outcome can remain uncertain as specified by ADR-07; no retry or idempotency guarantee is claimed.
- **Proposed Git commit subject:** `feat: implement atomic audit chain append`
- **Related Git Commit:** Not committed.

## AI-018 — Full-Chain Verification and API Endpoint

- **Task:** Implement synchronous full global-chain verification and `GET /audit/verify` according to FR-A04 and ADR-10, reusing the existing ADR-18 hash calculator.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot SDK in VS Code — coding assistant.
- **AI contribution:** Added Application-owned verification port, use case, result, inconsistency, and violation types; an Infrastructure verifier and independently testable evaluator; and an API controller/response with dependency-injection registration. Verification begins from position 1 and the 32-byte zero sentinel, checks contiguous positions, previous hashes, supported version-1 event hashes, and the final global head, and reports only the first inconsistency. Empty chains are valid only with the initialized position-0 zero-sentinel head. The event scan and head read are performed in one read-only PostgreSQL `Repeatable Read` transaction.
- **Contract and decision traceability:** Implements the technical design in ADR-05 (global chain/genesis), ADR-10 (full synchronous verification and route), and ADR-18 (existing version-1 envelope/calculator, unchanged); keeps ADR-19 idempotency deferred and adds no retries or exactly-once behavior. The `isValid`, `checkedEventCount`, `firstInconsistency`, and optional event ID response shape follows the architecture recommendation as an implementation choice, not a newly approved stakeholder contract. FR-A04 remains at its existing SRS status; this implementation does not rewrite requirements status.
- **API and access control:** Integrity failures are represented in the HTTP 200 verification result; database/operational errors are not converted into integrity failures and use the standard exception handling path. Runtime configuration assumes `ConnectionStrings:AuditLog` (or `ConnectionStrings__AuditLog`) and fails clearly if missing. Authorization remains unresolved under ADR-13; no custom policy was invented, and external exposure requires an approved access-control decision.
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
- **Migration and database safety:** No database was accessed or changed; no migration was generated or applied. The existing initial migration and model snapshot do not include the chain columns or `audit_chain_head`. Runtime PostgreSQL validation remains blocked until a safe schema deployment is approved under ADR-14, including inspection, explicit migration/reset approval, and the empty-`audit_events` precondition. No PostgreSQL integration tests were run.
- **Validation performed:** The first focused unit-test run exposed shared byte-array aliasing in synthetic records; the test data was corrected to mirror independently persisted hash columns. The focused verification unit-test rerun passed: 16 passed, 0 failed, 0 skipped. The isolated API controller mapping tests passed: 2 passed, 0 failed, 0 skipped; these tests call the controller directly and do not access PostgreSQL. `dotnet build .\AuditLogService.sln -p:SuppressImplicitGitSourceLink=true` succeeded with 0 warnings and 0 errors. `git diff --check` passed.
- **Limitations:** The specified transaction isolation/read-only behavior is established by source inspection only; runtime snapshot consistency, PostgreSQL locking/concurrency, chain tampering detection against PostgreSQL, and endpoint execution against a prepared schema remain unverified. Authorization and external-exposure decisions remain unresolved.
- **Review status:** Awaiting human review.
- **Proposed Git commit subject:** `feat: add full audit chain verification endpoint`
- **Related Git Commit:** Not committed.

## AI-019A — Scenario A Query, Pagination and API Contract Proposal

- **Task:** Prepare query, pagination, append, and query API contracts for human review without changing the SRS or treating proposals as approved requirements.
- **Date:** 28 December 2026
- **AI tool/mode:** GitHub Copilot SDK in VS Code — architecture and documentation assistant.
- **AI contribution:** Reviewed FR-A02, FR-A03, FR-A06, AC-A03/AC-A04, ADR-09, the existing event contract, append use case, and global chain-position model. Proposed exact metadata filters and half-open UTC timestamp bounds; deterministic ascending `chain_position` ordering; cursor pagination with a fixed first-page head-position upper bound; default page size 50 and maximum 200 as explicit implementation assumptions; validation and empty-result behavior; and `POST`/`GET /api/v1/audit-events` request and response contracts. The proposal excludes payload search, total counts, retries, and idempotency behavior.
- **Approval status:** All AI-019A contracts, routes, status codes, filter semantics, cursor behavior, and page-size values are proposals pending human approval. FR-A06 remains unresolved; the SRS is unchanged. `GET /audit/verify` is unchanged. No authorization policy or approval for external exposure is implied; ADR-13 remains unresolved.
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
- **AI tool/mode:** GitHub Copilot SDK in VS Code — coding assistant.
- **AI contribution:** Added an Application query port/use case/result contract and an EF Core `AsNoTracking` reader ordered by `chain_position`. Added only `GET /api/v1/audit-events`, query validation and response DTOs, API composition-root registrations, authenticated opaque continuation tokens using ASP.NET Core Data Protection, and example `.http` requests. Query implements the documented metadata filters, UTC half-open timestamp range, default page size 50 and maximum 200, and a chain-head upper bound with keyset continuation. A broader interim edit briefly included append-route files; those were removed when the task was narrowed. AI-019B itself did not implement the append endpoint or change existing append logic; the separate AI-020 entry records the subsequent HTTP route work.
- **Contract status and traceability:** These are implementation assumptions, not stakeholder-approved requirements or formal SRS acceptance. FR-A02/FR-A03 and AC-A03/AC-A04 retain their SRS status; FR-A06 remains unresolved beyond the existing ADR-17 initial event contract. ADR-18 is unchanged. No total count, retry, idempotency, update/delete endpoint, authorization policy, or Scenario B/C behavior was added.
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
  - Full integration suite — not fully validated. An earlier full-suite run had 9 failures caused by the missing PostgreSQL `audit_chain_head` schema and the intentionally enforced `AUDITLOG_TEST_CONNECTION_STRING` safety gate. These results are not passing PostgreSQL integration results and do not establish PostgreSQL append or verification runtime behavior.
- **Database and migration safety:** No migration was generated or applied. The existing migration/model snapshot still lacks the chain schema. PostgreSQL append/verification runtime behavior remains unverified until the documented ADR-14 schema and deployment preconditions are met.
- **Limitations:** The API tests call controllers directly and verify DI resolution; they do not exercise a live HTTP host or PostgreSQL. The in-memory EF query tests do not prove Npgsql translation, database collation behavior, or runtime pagination under concurrency. Data Protection keys must be persisted/shared where tokens must survive restarts or work across instances. Authorization and external exposure remain unresolved under ADR-13.
- **Review status:** Awaiting human review.
- **Proposed Git commit subject:** `feat: add audit event query API`
- **Related Git Commit:** Not committed.

## AI-020 — Scenario A Audit Event Append HTTP API

- **Task:** Add only the HTTP append capability to the existing Scenario A audit-event API.
- **Date:** 28 December 2026.
- **AI tool/mode:** GitHub Copilot SDK in VS Code — coding assistant.
- **AI contribution:** Added `POST /api/v1/audit-events` to the existing controller. The endpoint validates required event fields and object payloads, then reuses `AppendAuditEventUseCase`, its `TimeProvider`-based server-generated event ID/UTC timestamp, and the existing atomic Infrastructure appender. Success returns `201 Created` with event ID, timestamp, and chain position; `CreatedAtAction` targets the existing query resource filtered by event ID. Invalid input returns `400` Problem Details; operational appender failures remain operational errors. Only the missing append DI registrations were added; existing query registrations and behavior were preserved.
- **Contract status and scope:** The HTTP contract is an implementation assumption, not formal SRS acceptance. FR-A06 remains unresolved. The caller-supplied actor ID is not treated as authenticated identity; no authentication/authorization, retry/idempotency, Scenario B/C, migration, or database changes were introduced. The existing Application/Domain/Infrastructure append semantics and hash-chain implementation were not modified.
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
- **Limitations:** The success controller test verifies `CreatedAtActionResult`, action name, and `eventId` route value; the generated HTTP `Location` header has not been directly verified through an executing HTTP host. The controller uses the standard `CreatedAtAction` mechanism targeting the query action. PostgreSQL append runtime behavior remains subject to the existing chain-schema and integration-test safety prerequisites. External authorization remains unresolved under ADR-13.
- **Proposed Git commit subject:** `feat: add audit event append API`
- **Related Git Commit:** Not committed.

# 6. Future AI-Assisted Activities

Add a new entry whenever a significant AI-assisted activity is performed.

Examples include:

- Domain entity implementation.
- Domain unit test generation and review.
- Application use-case implementation.
- Repository and persistence implementation.
- PostgreSQL and EF Core integration.
- API controller implementation.
- Hash-chain generation and verification.
- Integration testing.
- Security review.
- Scenario B implementation.
- Scenario C clarification and design.
- Build, debugging, and performance improvements.

For every entry, record the actual AI interaction, the files affected, the human review performed, and the real validation results.

Do not claim that a test passed unless it was actually executed and its result was observed.

Do not claim that AI-generated code was accepted without reviewing the resulting changes.

Do not use a planned Git commit as evidence of a completed commit. Update commit references only after the commit has actually been created.

---

# 7. Assessment Integrity Statement

This log is intended to provide a transparent record of AI assistance throughout the AuditLogService assessment.

AI tools are used as engineering assistants. Requirements interpretation, design decisions, code review, validation, and final acceptance remain subject to human judgement.

The final deliverable must reflect the actual work performed, including AI contributions, human modifications, rejected suggestions, and validation evidence.
