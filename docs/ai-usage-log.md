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
