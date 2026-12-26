# AuditLogService — Reviewed Architecture Design

| Document detail          | Description                                                                      |
| ------------------------ | -------------------------------------------------------------------------------- |
| Status                   | Proposed architecture baseline for review                                        |
| Basis                    | Current Software Requirements Specification (SRS) and repository instructions    |
| Implementation status    | Solution scaffolding completed; application functionality is not yet implemented |
| Parent decision document | `docs/architecture-decisions.md`                                                 |

## Design labels

- **Confirmed:** Stated in the SRS or repository instructions.
- **Accepted project-level assumption:** An initial technical or domain decision accepted for this assessment, but not necessarily a stakeholder-confirmed business requirement.
- **Recommendation:** A proposed technical direction, not an approved business requirement.
- **Open decision:** Requires clarification or approval before the affected contract or behavior is finalized.

## Review findings and corrections

- The SRS identifiers referenced in this design are based on the requirements document.
- The dependency diagram and project descriptions are consistent. `AuditLog.Api` may reference Infrastructure to compose dependency injection at startup, but controllers and Application use cases must not depend on Infrastructure types.
- Application-level append-only behavior is distinguished from database-level protection. The former constrains supported service operations; it does not prevent sufficiently privileged database users from modifying records.
- The chain proposal explicitly treats serialization, ordering, concurrency, transaction boundaries, retries, and idempotency as interdependent decisions rather than settled behavior.
- Scenario B policies remain unresolved. Scenario C remains a business-clarification task, not a feature design.
- The initial Scenario A event-field assumptions are recorded in ADR-17. Hash canonicalization and idempotency remain unresolved under ADR-18 and ADR-19.

## SRS identifier inventory checked

The SRS defines these identifiers:

- `SCP-01–SCP-06`
- `FR-A01–FR-A06`
- `NFR-A01–NFR-A03`
- `SEC-A01–SEC-A05`
- `EDGE-A01–EDGE-A05`
- `AC-A01–AC-A06`
- `FR-B01–FR-B05`
- `NFR-B01–NFR-B03`
- `SEC-B01–SEC-B04`
- `EDGE-B01–EDGE-B06`
- `AC-B01–AC-B05`
- `BR-C01–BR-C02`
- `Q-C01–Q-C10`
- `ALT-C01–ALT-C04`
- `AC-C01–AC-C03`
- `NFR-X01–NFR-X04`
- `SEC-X01`
- `INT-X01`
- `OPS-R01–OPS-R07`
- `AC-X01–AC-X02`
- `REC-01–REC-08`

---

## 1. Goals and confirmed constraints

The design supports these confirmed assessment capabilities:

- **Scenario A:** Append-only audit logging, querying, pagination, and SHA-256 hash-chain verification (`SCP-01`, `FR-A01–FR-A05`).
- **Scenario B:** Configurable retention, archival, structured redaction, and bulk export while preserving audit integrity (`SCP-02`, `FR-B01–FR-B05`).
- **Scenario C:** Clarify the regulatory requirement about auditing access to client account data before proposing implementation (`SCP-03`, `BR-C01–BR-C02`).

The repository also specifies .NET 10, ASP.NET Core, PostgreSQL, EF Core, SHA-256, xUnit, layered architecture, dependency injection, asynchronous I/O, input validation, structured logging, transactions where atomicity is required, deterministic hashing, attention to concurrent writes, protection of sensitive information, and meaningful tests.

The SRS leaves event details, chain scope, API contracts, operational targets, Scenario B policies, and Scenario C requirements unresolved. This design distinguishes accepted initial project-level assumptions from those unresolved business and technical decisions.

## 2. Proposed architecture

```mermaid
flowchart TB
    Client[API consumers]
    Api[AuditLog.Api<br/>Controllers, validation, serialization]
    App[AuditLog.Application<br/>Use cases, ports, orchestration]
    Domain[AuditLog.Domain<br/>Audit event and chain rules]
    Infra[AuditLog.Infrastructure<br/>EF Core, PostgreSQL, hashing adapters]
    DB[(PostgreSQL)]
    Unit[AuditLog.UnitTests]
    Integration[AuditLog.IntegrationTests]

    Client --> Api
    Api --> App
    Api -. composition root .-> Infra
    App --> Domain
    Infra --> App
    Infra --> Domain
    Infra --> DB
    Unit --> App
    Unit --> Domain
    Integration --> Api
    Integration --> Infra
    Integration --> DB
```

### Project responsibilities and allowed dependencies

| Project                     | Responsibility                                                                                                                     | Allowed dependencies                                                                                 |
| --------------------------- | ---------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------- |
| `AuditLog.Domain`           | Audit-event and chain concepts, domain invariants, and hash-input rules once approved.                                             | .NET base libraries. No project-layer dependencies.                                                  |
| `AuditLog.Application`      | Use cases for append, query, pagination, and verification; orchestration; request/result models; interfaces required by use cases. | `AuditLog.Domain`.                                                                                   |
| `AuditLog.Infrastructure`   | PostgreSQL persistence, EF Core mappings and migrations, transaction mechanics, and implementations of Application interfaces.     | `AuditLog.Application`, `AuditLog.Domain`, EF Core/Npgsql.                                           |
| `AuditLog.Api`              | HTTP controllers, transport validation, serialization, error mapping, and application composition.                                 | `AuditLog.Application`; `AuditLog.Infrastructure` only to register adapters in the composition root. |
| `AuditLog.UnitTests`        | Unit tests for Domain and Application.                                                                                             | `AuditLog.Domain`, `AuditLog.Application`.                                                           |
| `AuditLog.IntegrationTests` | API and persistence integration tests, including PostgreSQL behavior.                                                              | API, Infrastructure, and test dependencies.                                                          |

Controllers and Application use cases must not depend on Infrastructure or EF Core. The API project's Infrastructure reference is an assembly-level dependency for startup composition only; it is not permission for controller actions or Application handlers to use repositories, DbContext, or Infrastructure entities directly.

Infrastructure implements Application-defined ports, preserving inward dependency direction.

### Proposed solution folder structure

The following is the proposed organizational structure. The solution projects have been scaffolded; these internal folders are organizational suggestions, not additional requirements.

```text
AuditLogService.sln
src/
  AuditLog.Api/
    Controllers/
    Contracts/
    Middleware/
    DependencyInjection/
  AuditLog.Application/
    Abstractions/
    AuditEvents/
      Append/
      Query/
      Verify/
    DependencyInjection/
  AuditLog.Domain/
    AuditEvents/
    HashChains/
    ValueObjects/
  AuditLog.Infrastructure/
    Persistence/
      Configurations/
      Migrations/
      Repositories/
    Hashing/
    DependencyInjection/
tests/
  AuditLog.UnitTests/
    Domain/
    Application/
  AuditLog.IntegrationTests/
    Api/
    Persistence/
    HashChain/
```

These folders are organizational suggestions, not additional requirements.

## 3. Scenario A API proposal

The SRS confirms capabilities, not HTTP routes or wire contracts. The routes below are proposals; their contracts require approval under `FR-A01–FR-A06`.

| Capability     | Proposed route                           | Contract decisions still open                                                                                                |
| -------------- | ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------- |
| Append         | `POST /api/v1/audit-events`              | Event fields; client- versus service-generated ID; timestamp authority; duplicate/retry semantics; response status and body. |
| Query/paginate | `GET /api/v1/audit-events`               | Filters; ordering; offset versus cursor; page-size bounds; consistency during concurrent writes; response shape.             |
| Verify chain   | `POST /api/v1/audit-events/verification` | Verification scope; chain selector; partial-range behavior; failure details; synchronous versus long-running operation.      |

The API should not expose update or delete operations for audit records. Error response formats and exact client-visible failure semantics also require approval. A consistent problem-details format is a recommendation, not an SRS requirement.

**Pagination recommendation:** Use a deterministic ordering with a unique tie-breaker. Cursor pagination may be more stable for append-heavy data, but has token and contract complexity; the SRS does not select it.

**Verification mode:** A synchronous response is simpler. If approved log sizes or response-time requirements make this unsuitable, an asynchronous operation resource could be evaluated. The SRS does not require background verification or an operation-status endpoint.

The proposed verification route uses POST because verification may eventually require a structured request body. This is a proposed API design, not an approved requirement.

## 4. Audit Event Model — Initial Scenario A Contract

**Status:** Initial project-level assumptions accepted; subject to future stakeholder clarification.

The initial Scenario A domain model uses an immutable `AuditEvent` entity. The following contract provides a working baseline for implementation without claiming that all field semantics were explicitly specified in the original SRS.

### Initial event fields

| Field          | Required | Initial representation | Description                                 |
| -------------- | -------- | ---------------------- | ------------------------------------------- |
| `EventId`      | Yes      | `Guid`                 | Service-generated event identifier.         |
| `EventType`    | Yes      | `string`               | Non-empty event type.                       |
| `ActorId`      | Yes      | `string`               | Opaque identifier of the responsible actor. |
| `ResourceType` | No       | `string?`              | Type of the affected resource.              |
| `ResourceId`   | No       | `string?`              | Identifier of the affected resource.        |
| `Payload`      | No       | Structured JSON object | Event-specific information.                 |
| `Timestamp`    | Yes      | `DateTimeOffset`       | Service-generated UTC acceptance timestamp. |

### Domain invariants

1. An accepted event must have an `EventId`.
2. `EventType` must contain a non-whitespace value.
3. `ActorId` must contain a non-whitespace value.
4. System-originated events must identify an explicit system principal.
5. `ResourceType` and `ResourceId` must either both be present or both be absent.
6. `Payload` is optional and, when supplied, must represent a JSON object.
7. `Timestamp` must represent a UTC service acceptance time.
8. An accepted event is immutable and must not expose ordinary modification or deletion operations.

### Timestamp semantics

The initial timestamp records when the audit service accepts the event. It does not necessarily represent the time when the underlying business action occurred.

### Payload and sensitive data

Payload is optional. Its concrete representation must preserve structured JSON semantics and avoid unintended mutation after event creation.

Sensitive-data restrictions and permitted payload contents must follow `SEC-A03`. The initial implementation must not assume that arbitrary client-provided data is safe to persist.

The in-memory representation and ownership strategy must be reviewed during implementation. For example, a JSON representation must not allow callers to mutate an already accepted event through a shared mutable object.

### Hash-chain boundary

The event contract provides the immutable data that may be used for hash generation.

The exact canonical hash input is not finalized. Before persistent hash generation is implemented, the project must approve canonical serialization, null handling, timestamp precision, encoding, payload normalization, and hash versioning.

The following decisions also remain open:

- Chain scope.
- Genesis hash.
- Event ordering.
- Concurrent append strategy.
- Verification scope.

### Layer responsibilities

| Layer          | Responsibility                                                                                    |
| -------------- | ------------------------------------------------------------------------------------------------- |
| Domain         | `AuditEvent` representation and approved event invariants.                                        |
| Application    | Append and verification use-case orchestration through interfaces.                                |
| Infrastructure | Persistence, PostgreSQL transactions, concurrency controls, and technical hashing implementation. |

Application must not depend on EF Core or manage EF Core transactions directly. Once the chain design is approved, event insertion and chain-head advancement must be atomic at the Infrastructure persistence boundary.

### Deferred decisions

Idempotency, system principal naming, detailed payload restrictions, canonical hash serialization, and hash-chain persistence design remain separate decisions.

**Related decisions:** ADR-17, ADR-18, ADR-19.

**Related requirements:** `FR-A01`, `FR-A04`, `FR-A05`, `FR-A06`, `SEC-A01`, `SEC-A02`, `SEC-A03`, `SEC-A04`, `SEC-A05`, `EDGE-A02`, `NFR-A01`, `NFR-A02`, and `INT-X01`.

## 5. SHA-256 chain, consistency, and threat model

This is a proposed design for `FR-A04`, `FR-A05`, `NFR-A01`, and `SEC-A04`; it does not settle the open decisions in `SEC-A05`, `REC-01–REC-04`.

### Deterministic serialization

A hash must use a stable, versioned representation. Define, before persisted data depends on it:

- Character encoding and field ordering.
- Null, missing, and default-value treatment.
- Number formatting and precision.
- String escaping and Unicode normalization.
- Timestamp representation and precision.
- Payload canonicalization and schema-version treatment.
- Representation of the previous hash and any chain metadata.

**Recommendation:** Use a versioned canonical envelope and encode components unambiguously, such as with explicit length boundaries. Avoid ambiguous string concatenation. Changing the canonicalization later must not silently change how existing records verify.

### Chain initialization and ordering

Every chain needs a defined initial state and stable order. A fixed genesis value and an explicit initial record are alternatives; neither is selected by the SRS.

Chain scope is unresolved:

- **One global chain:** Provides a single order but makes all writes contend on one chain head.
- **Partitioned chains:** Can reduce contention and isolate partitions, but require decisions about partition identity and independent verification. A tenant boundary is not confirmed.

Position, chain identity, and genesis behavior must be approved before they become persisted invariants.

### Concurrent writes and transaction boundary

Two concurrent writers must not both commit as successors of the same chain state.

**Recommendation:** Within one PostgreSQL transaction:

1. Coordinate access to the relevant chain head.
2. Read its current position and hash.
3. Compute the next hash.
4. Insert the immutable event and chain metadata.
5. Advance the head.
6. Commit the operation atomically.

A unique constraint over the approved chain-position key can provide a second integrity check. Locking the head row is one option; optimistic concurrency or stronger transaction isolation are alternatives with different retry and contention behavior. Select only after chain scope and workload expectations are understood.

The event insert and chain-head advancement must not be independently committed. Otherwise the event and chain state can diverge (`INT-X01`).

### Retry and idempotency

A timeout can leave the caller uncertain whether a write committed. Retrying blindly can duplicate an event if the first transaction succeeded.

**Blocking decision:** Define duplicate-submission and idempotency behavior before finalizing append semantics. Retry known transient database failures only under the approved semantics, and do not return success after a failed or uncertain commit.

See ADR-19.

### Verification

A verifier should read the approved chain scope in deterministic order, recompute each digest from its canonical input and prior hash, and report mismatches. Missing positions, broken links, malformed records, and partial-range verification need explicitly approved result semantics.

Verification is read-only. For partial-range verification, the verifier needs an approved trusted starting point; without one, it can establish only internal consistency from the chosen start, not completeness relative to an external source.

A consistent database snapshot is a recommendation if verification must describe one point in time. The SRS does not specify snapshot or duration guarantees.

### Application-level append-only versus database-level protection

Application-level append-only behavior means supported service operations append records and do not offer ordinary edits or deletes (`SEC-A01`). It does not make database rows immutable against a sufficiently privileged operator.

Database permissions, constraints, and triggers can reduce accidental or application-level modification. For example, a runtime database role could be restricted from updating/deleting event rows while a separate chain-head record is updated through narrowly scoped permissions. However, a database owner or superuser may bypass such controls or rewrite records and hashes. These measures are defense-in-depth, not proof against privileged database modification.

A SHA-256 chain detects changes relative to a trusted prior hash. On its own it does not prove event origin, completeness, confidentiality, trusted time, or non-repudiation. An actor capable of rewriting all relevant rows and hashes may create a new internally consistent chain.

**Recommendation, not a requirement:** If the approved threat model includes privileged database rewriting, evaluate separately controlled checkpoints or external anchoring (`REC-04`). This introduces external trust and operational complexity and is not assumed by the SRS.

## 6. PostgreSQL and EF Core

- Keep EF Core entities and DbContext inside Infrastructure.
- Use EF Core for mappings, ordinary query execution, and migrations.
- Use PostgreSQL constraints for approved uniqueness and chain-position invariants.
- Use bounded result retrieval and parameterized queries.
- Add indexes only after the actual query contract is approved.
- Keep event-row behavior append-only through the application; separate any mutable chain-head bookkeeping.
- Use asynchronous database I/O and propagate cancellation, consistent with `NFR-X02`.

EF Core migrations are the proposed schema-evolution mechanism. Migration ownership, deployment timing, environment process, and recovery need operational decisions (`OPS-R04`). Running schema-changing migrations implicitly at application startup is not assumed.

## 7. Scenario B accommodation

Scenario B capabilities are confirmed, but policies and behavior remain open (`FR-B01–FR-B05`, `SEC-B01–SEC-B04`). Design seams may be reserved without implementing a policy.

| Capability  | Architectural accommodation                                                                          | Unresolved decisions                                                        |
| ----------- | ---------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------- |
| Retention   | A future Application use case can apply an approved policy through Infrastructure.                   | Duration, scope, outcome, holds, precedence, schedule, authorization.       |
| Archival    | A storage boundary can be introduced when destination and retrieval needs are known.                 | Archive meaning, destination, queryability, verification, failure recovery. |
| Redaction   | Keep policy and field selection separate from persistence. Do not silently mutate immutable records. | Eligible fields, authority, reversibility, and integrity semantics.         |
| Bulk export | A future use case can produce bounded or streamed output if approved.                                | Scope, format, access, size, delivery, consistency, resumability.           |

Redaction could use an append-only redaction record or a separate redacted view; destructive mutation and cryptographic erasure have different integrity and recovery implications. These are alternatives, not selected behavior. Retention deletion may also affect chain continuity; the approved policy must define retained evidence and verification boundaries.

No Scenario B endpoint, job scheduler, archival provider, or policy engine is specified.

## 8. Scenario C — Unresolved

The confirmed scope is only that the assessment concerns regulators auditing access to client account data (`BR-C01`). The SRS requires business clarification before implementation (`BR-C02`, `Q-C01–Q-C10`).

This design does not define regulator roles, permissions, endpoints, reports, retention, or compliance obligations. Possible interpretations in the SRS (`ALT-C01–ALT-C04`) remain alternatives, not requirements. Scenario C design is blocked pending stakeholder clarification.

## 9. Cross-cutting implementation guidance

### Security and validation

- Authentication and authorization policies are not specified; do not invent roles or select a regulator access model (`SCP-04`, `SCP-05`, `SEC-X01`).
- Validate external input against the approved event/query contract.
- Protect sensitive data and avoid logging payloads by default (`SEC-A03`, `SEC-X01`, `NFR-X03`).
- Use least-privilege database identities where feasible. Runtime and migration privileges should be considered separately.
- Protect secrets through deployment configuration, not source-controlled defaults.
- Avoid exposing database internals, connection details, stack traces, or sensitive payload data in API errors.

### Error handling and dependency injection

- Keep controller actions thin and delegate to Application use cases.
- Register Infrastructure implementations at the API composition root.
- Distinguish invalid requests, conflicts, verification failures, and unexpected infrastructure failures once the API contract is approved.
- Propagate cancellation and I/O asynchronously.
- Do not silently ignore malformed input, hide failures, or report success for incomplete writes.

A consistent problem-details response format is a recommendation; exact error codes and retryable-failure semantics remain open.

### Operational readiness

These are considerations from the SRS, not additional confirmed feature requirements:

| Requirement         | Operational consideration                                                             |
| ------------------- | ------------------------------------------------------------------------------------- |
| `OPS-R01`           | Define health-check behavior, including what dependency readiness means.              |
| `OPS-R02`           | Define structured log fields and redaction, correlation, retention, and access rules. |
| `OPS-R03`           | Decide whether to expose operational metrics and what they measure.                   |
| `OPS-R04`           | Define migration ownership, application, and recovery processes.                      |
| `OPS-R05`, `REC-08` | Define backup, restore, recovery objectives, and post-restore integrity verification. |
| `OPS-R06`           | Define failure recovery for database outages and interrupted operations.              |
| `OPS-R07`           | Define monitoring ownership, alerting, and escalation.                                |

No numeric performance, availability, or recovery targets are introduced (`NFR-A03`, `NFR-B01`).

## 10. Testing strategy

- **AuditLog.UnitTests:** Test Domain invariants, canonicalization, hash determinism, chain-link validation, and Application orchestration.
- **AuditLog.IntegrationTests:** Test PostgreSQL mappings, transactions, migrations, approved query behavior, append/verification, and concurrency.
- **API integration tests:** Test approved routes, input validation, serialization, error mapping, and pagination.
- **Operational tests:** Test migrations, restore, health checks, and monitoring only when their required behavior and ownership are defined.

PostgreSQL-specific locking and isolation behavior should be tested against PostgreSQL, not only an in-memory substitute. Do not test an unapproved event contract, pagination model, retention rule, or Scenario C behavior. Map each approved SRS requirement to implementation tasks, acceptance criteria, and test cases as described in the SRS traceability approach (`NFR-X04`, `AC-X01`).

## 11. Architecture decision register

| ID     | Decision                          | Alternatives and trade-offs                                                                                                                     | Status                                                                                                                           |
| ------ | --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| ADR-01 | Layering and dependency direction | Direct cross-project dependencies are simpler initially but increase coupling; inward dependencies preserve isolation and testability.          | Recommendation: Use the dependency rules in Section 2.                                                                           |
| ADR-02 | Event contract                    | Approve the candidate fields, revise them, or define another schema. Additional fields increase context but also privacy and validation burden. | Initial project-level assumptions recorded in ADR-17; stakeholder confirmation remains open (`FR-A06`).                          |
| ADR-03 | Payload representation            | `jsonb` is flexible and queryable; rigid fields are more constrained; arbitrary payloads complicate validation and canonicalization.            | Open: Approve payload structure, versioning, and query needs.                                                                    |
| ADR-04 | Timestamp authority               | Caller time may reflect source occurrence but may be inaccurate; service time is controlled but may not represent source time.                  | Initial project-level assumption recorded in ADR-17; stakeholder confirmation remains open.                                      |
| ADR-05 | Chain scope                       | Global chain is simpler to order but contended; partitioned chains reduce contention but require partition and verification rules.              | Stakeholder approval required (`SEC-A05`, `REC-02`).                                                                             |
| ADR-06 | Canonical hash format             | Ad hoc serialization is fragile; a versioned canonical envelope is stable but must be specified and tested.                                     | Proposed direction; exact format remains open under ADR-18 (`SEC-A04`, `REC-01`).                                                |
| ADR-07 | Chain coordination                | Locking serializes writes; optimistic concurrency may require retries; stronger isolation has different contention costs.                       | Recommendation: Evaluate chain-head locking in one transaction; decide after scope/workload clarification (`NFR-A02`, `REC-03`). |
| ADR-08 | Retry and idempotency             | Blind retries risk duplicates; idempotency changes the request contract; surfacing uncertain outcomes requires caller reconciliation.           | Open decision under ADR-19; append contract is not finalized.                                                                    |
| ADR-09 | Pagination                        | Offset pagination is familiar but may shift during appends; cursor pagination can be stable but adds token and ordering complexity.             | Open: Approve pagination contract (`FR-A03`).                                                                                    |
| ADR-10 | Verification mode                 | Synchronous verification is simpler; long-running verification needs operation lifecycle and state.                                             | Open: Decide scope and response-time expectations.                                                                               |
| ADR-11 | Trusted checkpoints               | Internal chain is simpler but weaker against full database rewrite; external checkpoints add trust and operational dependencies.                | Recommendation: Evaluate only if the threat model requires it (`REC-04`).                                                        |
| ADR-12 | Scenario B policies               | Retention, archive, redaction, and export choices affect integrity, privacy, and recovery.                                                      | Stakeholder approval required before feature behavior is fixed (`FR-B01–FR-B05`).                                                |
| ADR-13 | Identity and authorization        | Identity provider and permissions vary; selecting roles without requirements invents policy.                                                    | Stakeholder approval required (`SCP-05`, `SEC-X01`).                                                                             |
| ADR-14 | Migration operations              | Startup migrations are convenient but blur deployment privilege and failure behavior; controlled deployment migrations add operational steps.   | Recommendation: Use an explicit reviewed process; operations ownership remains open (`OPS-R04`).                                 |
| ADR-15 | Operational objectives            | No workload, availability, latency, backup, or recovery targets are specified.                                                                  | Stakeholder/operations decision required (`NFR-A03`, `NFR-B01`, `OPS-R05`).                                                      |
| ADR-16 | Scenario C                        | Access recording, reporting, scoped regulator queries, or a combination are possible interpretations.                                           | Business clarification required (`BR-C02`, `ALT-C01–ALT-C04`).                                                                   |
| ADR-17 | Initial Audit Event Contract      | Required fields and service-generated values provide a consistent baseline; final business confirmation may require revisions.                  | Accepted — Initial project-level assumptions; stakeholder confirmation remains open.                                             |
| ADR-18 | Hash input and canonicalization   | Different serialization approaches affect deterministic verification and future compatibility.                                                  | Proposed — Not approved for implementation.                                                                                      |
| ADR-19 | Event idempotency                 | Idempotency keys can prevent duplicate effects but introduce request-contract and retention considerations.                                     | Proposed — Open decision.                                                                                                        |

For the detailed rationale, alternatives, and decision history, refer to `docs/architecture-decisions.md`.

## 12. Implementation gates and remaining open decisions

| Gate                             | Decision required before proceeding                                                                                                                                                                     |
| -------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1. Append/persistence contracts  | Use the initial ADR-17 assumptions as the implementation baseline; resolve remaining stakeholder questions, payload constraints, and duplicate/retry semantics before finalizing the external contract. |
| 2. Chain persistence             | Approve chain scope, canonical hash envelope, initialization, ordering, and verification semantics.                                                                                                     |
| 3. Query endpoints               | Approve filters, ordering, pagination style, and size limits.                                                                                                                                           |
| 4. Scenario B implementation     | Approve retention, archival, redaction, and export policies, including integrity behavior.                                                                                                              |
| 5. Access-control implementation | Approve identity, authorization, and sensitive-data policies.                                                                                                                                           |
| 6. Scenario C implementation     | Clarify the business requirement and applicable obligations.                                                                                                                                            |
| 7. Operational acceptance        | Define workload, availability, recovery, migration, backup/restore, health, and monitoring expectations.                                                                                                |

Until the relevant gate is satisfied, the associated architecture choice remains a recommendation or open decision—not a confirmed requirement.

## 13. Relationship to other documents

| Document                         | Responsibility                                                                                                                          |
| -------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------- |
| `docs/requirements.md`           | Defines assessment scope, requirements, acceptance criteria, and unresolved business questions.                                         |
| `docs/architecture.md`           | Describes the proposed architecture, project boundaries, data model, API proposals, integrity strategy, security, and testing approach. |
| `docs/architecture-decisions.md` | Records architectural decisions, alternatives, trade-offs, implementation gates, and decision status.                                   |
| `docs/ai-usage-log.md`           | Records actual AI-assisted work, human review, changes accepted or rejected, and validation evidence.                                   |
