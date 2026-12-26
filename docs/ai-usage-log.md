# AI Usage Log – AuditLogService

## Purpose

This document records actual AI-assisted engineering activities performed during the assessment. Entries must reflect real interactions and validations.

## AI Tools

- GitHub Copilot Chat in Visual Studio Code

## Development Entries

### Entry Template

**Entry ID:**  
**Date:**  
**Task / Feature:**  
**AI Tool:** GitHub Copilot  
**Mode:** Ask / Agent / Edit  
**Actual Prompt:**  
**AI Contribution:**  
**Files Created or Modified:**  
**Human Review:**  
**Changes Accepted:**  
**Changes Modified or Rejected:**  
**Validation Performed:**  
**Actual Test Results:**  
**Related Git Commit:**

---

## Development Log

Add one entry for each significant engineering activity.

Do not fabricate prompts, AI contributions, file changes, test results or commit identifiers.

## AI-001: Initial SRS Generation

**Date:** 25 December 2026  
**Project:** AuditLogService  
**Phase:** Requirements Analysis  
**AI Tool:** GitHub Copilot Chat  
**Interaction Mode:** Ask

### Objective

Generate the initial Software Requirements Specification (SRS) based on the AuditLogService assessment scenarios and project instructions.

### Prompt / Instruction

Used the SRS generation prompt provided during the project requirements phase. Asked Copilot to analyze the assessment scenarios and prepare a structured SRS, keeping unclear requirements and business decisions identifiable.

### AI Contribution

Generated the initial SRS covering the assessment scenarios, functional requirements, non-functional requirements, security considerations, acceptance criteria and open questions.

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

Pending.

---

## AI-002: SRS Refinement and Formatting

**Date:** 25 December 2026  
**Project:** AuditLogService  
**Phase:** Requirements Analysis  
**AI Tool:** GitHub Copilot Chat  
**Interaction Mode:** Ask

### Objective

Refine the initial SRS and improve its completeness, clarity and traceability.

### Prompt / Instruction

Asked Copilot to review the existing SRS critically, addressing:

- Requirement traceability.
- Candidate audit event schema.
- SHA-256 hash-chain threat model.
- Operational readiness.
- Acceptance criteria.
- Document quality.

Explicitly instructed Copilot not to invent business requirements, remove Scenario C ambiguity, modify files or generate implementation code.

### AI Contribution

Produced a revised SRS distinguishing confirmed requirements, engineering constraints, assumptions, recommendations and unresolved decisions.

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

Pending.

---

### AI-003: Architecture Design and Review

**Date:** 26 December 2026

**AI Tool:** GitHub Copilot Chat

**Mode:** Ask

**Task:** Architecture design and consistency review for AuditLogService.

**Prompt Summary:**
Asked GitHub Copilot to analyse the existing repository instructions and requirements document and prepare a proposed architecture for the AuditLogService. The analysis covered layered architecture, project responsibilities, dependency boundaries, API design, audit event data model, SHA-256 hash-chain integrity, PostgreSQL and Entity Framework Core integration, security, testing, and implementation planning. It also considered Scenario B requirements and identified Scenario C as requiring further business clarification.

**AI Contribution:**

- Proposed a layered architecture with separate API, Application, Domain, and Infrastructure projects.
- Defined project responsibilities and dependency boundaries.
- Proposed Scenario A API endpoints and audit event structure.
- Analysed hash-chain integrity, canonical serialization, concurrency, and transaction handling.
- Identified architectural considerations for retention, archival, redaction, and export.
- Prepared an Architecture Decision Register (ADR-01 to ADR-16).
- Identified implementation gates and recommended development sequence.

**Files Created/Updated:**

- `docs/architecture.md`
- `docs/architecture-decisions.md`

**Human Review:**
Reviewed the generated architecture against `docs/requirements.md` and `.github/copilot-instructions.md`. Checked requirement ID consistency, dependency boundaries, hash-chain considerations, and unresolved business requirements.

**Accepted / Modified / Rejected:**

- Accepted the proposed layered architecture and project responsibilities as the architecture baseline.
- Reviewed and formatted the architecture documentation into structured sections and tables.
- Retained unresolved decisions as open items instead of treating assumptions as confirmed requirements.
- No AI-generated design decision was accepted without human review.

**Validation:**

- Verified requirement IDs against the requirements document.
- Reviewed project dependency boundaries.
- Reviewed append-only behaviour and hash-chain integrity considerations.
- Checked that Scenario B and Scenario C unresolved requirements were documented.
- Confirmed that no implementation or automated testing was claimed during this documentation phase.

**Test Results:** Not applicable. This was an architecture documentation phase; no application code or automated tests were executed.

**Git Commit:** To be updated after committing and pushing the architecture documentation.

---

### AI-004: .NET Solution and Project Scaffolding

**Date:** 26 December 2026

**AI Tool:** GitHub Copilot Chat

**Mode:** Ask

**Task:** Plan and review the .NET solution structure and project scaffolding for AuditLogService.

**Prompt Summary:**
Asked GitHub Copilot to review the repository instructions, requirements, architecture, architecture decisions, and README before proposing the .NET solution and project scaffolding commands. Requested recommendations for project boundaries, project references, NuGet packages, target framework, nullable settings, and verification commands without generating or modifying application code.

**AI Contribution:**

- Proposed a six-project solution structure using .NET 10.
- Recommended project references based on the approved layered architecture.
- Identified required and deferred NuGet packages.
- Provided PowerShell commands for creating the solution and projects.
- Recommended verification steps for project references, framework settings, build, and tests.

**Files Created/Updated:**

- `global.json`
- `AuditLogService.sln`
- `src/AuditLog.Api/`
- `src/AuditLog.Application/`
- `src/AuditLog.Domain/`
- `src/AuditLog.Infrastructure/`
- `tests/AuditLog.UnitTests/`
- `tests/AuditLog.IntegrationTests/`

**Human Review:**
Reviewed Copilot's scaffolding plan and approved Controllers instead of Minimal APIs for the ASP.NET Core Web API. Verified the project dependency boundaries against `docs/architecture.md`. Executed the scaffolding commands manually and reviewed the generated project structure.

**Accepted / Modified / Rejected:**

- Accepted the six-project solution structure.
- Approved Controllers for the API project instead of Copilot's initial Minimal API suggestion.
- Accepted the proposed project references and deferred feature-specific NuGet packages.
- Pinned the repository to .NET SDK 10.0.405 using `global.json`.
- No audit business functionality was implemented during this phase.

**Validation:**

- Verified all six projects were added to `AuditLogService.sln`.
- Verified project references against the approved architecture.
- Confirmed all six projects target `net10.0`.
- Confirmed nullable reference types are enabled in all six projects.
- Restored NuGet packages successfully.
- Encountered a Source Link revision validation error because the Git repository uses SHA-256 object format.
- Used `SuppressImplicitGitSourceLink=true` as a temporary build-only workaround without modifying project files or Git configuration.
- Successfully built the complete solution.

**Test Results:**

- Build: Successful; all six projects compiled.
- Unit Tests: 1 passed.
- Integration Tests: 1 passed.
- Total: 2 passed, 0 failed, 0 skipped.

These were template-generated xUnit tests only. No AuditLogService business functionality was tested.

**Git Commit:** To be updated after committing and pushing the scaffolding milestone.
