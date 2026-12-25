# AuditLogService – GitHub Copilot Instructions

## Project Overview

This repository contains an individual AI-assisted engineering assessment to develop a secure, tamper-evident Audit Log Service.

## Technology Stack

- C#
- .NET 10
- ASP.NET Core Web API
- PostgreSQL
- Entity Framework Core 10
- Npgsql Entity Framework Core provider
- SHA-256
- xUnit

## Architecture

Use a layered architecture:

- AuditLog.Api
- AuditLog.Application
- AuditLog.Domain
- AuditLog.Infrastructure
- AuditLog.UnitTests
- AuditLog.IntegrationTests

## Engineering Guidelines

1. Follow SOLID principles where appropriate.
2. Maintain separation of concerns.
3. Use dependency injection.
4. Use asynchronous programming for I/O.
5. Validate external input.
6. Use structured logging.
7. Use PostgreSQL transactions where atomicity is required.
8. Ensure deterministic hash generation.
9. Consider concurrent audit writes.
10. Protect sensitive information.
11. Avoid unnecessary abstractions.
12. Write meaningful unit and integration tests.

## AI Collaboration Guidelines

1. Inspect existing files before modifying them.
2. Explain intended changes before major implementation.
3. Work on one bounded task at a time.
4. Do not invent missing business requirements.
5. Identify assumptions and trade-offs.
6. Generate tests for new functionality.
7. Never claim tests pass without executing them.
8. Highlight security-sensitive implementation decisions.
9. Do not modify unrelated files.
10. Ask for clarification when requirements are ambiguous.

## Assessment Scenarios

- Scenario A: Core append-only audit logging, querying and hash-chain verification.
- Scenario B: Retention, archival, structured redaction and bulk export.
- Scenario C: Compliance reporting based on clarified business requirements.

## Human Responsibility

The engineer is responsible for reviewing, validating, testing and approving all AI-generated changes.
