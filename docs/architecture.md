# AuditLogService — Reviewed Architecture Design

| Document detail          | Description                                                                                                                         |
| ------------------------ | ----------------------------------------------------------------------------------------------------------------------------------- |
| Status                   | Approved technical baseline for the hash-chain design; remaining open items noted                                                   |
| Basis                    | Current Software Requirements Specification (SRS) and repository instructions                                                       |
| Implementation status    | AI-017 implemented atomic hash-chain append; AI-018 implemented the full-chain evaluator, Application use case, and `GET /audit/verify` endpoint. PostgreSQL acceptance/runtime validation remains outstanding. |
| Parent decision document | `docs/architecture-decisions.md`                                                                                                    |

## Design labels

- **Confirmed:** Stated in the SRS or repository instructions.
- **Accepted project-level assumption:** An initial technical or domain decision accepted for this assessment, but not necessarily a stakeholder-confirmed business requirement.
- **Recommendation:** A proposed technical direction, not an approved business requirement.
- **Open decision:** Requires clarification or approval before the affected contract or behavior is finalized.

## Review findings and corrections

- The SRS identifiers referenced in this design are based on the requirements document.
- The dependency diagram and project descriptions are consistent. `AuditLog.Api` may reference Infrastructure to compose dependency injection at startup, but controllers and Application use cases must not depend on Infrastructure types.
- Application-level append-only behavior is distinguished from database-level protection. The former constrains supported service operations; it does not prevent sufficiently privileged database users from modifying records.
- The hash-chain technical design is approved as documented in ADR-05, ADR-06, ADR-07, ADR-10, and ADR-18. `Jcs.Net` 0.2.0 is selected for Infrastructure; the six representative PostgreSQL JSONB round-trip cases passed against the explicitly selected `auditlog_integration_test` database on 28 December 2026. This result is limited to the tested values and does not establish support for all JSONB values. Migration policy remains open, and idempotency remains deferred under ADR-19.
- Scenario B policies remain unresolved. Scenario C business requirements remain open; the small recording slice documented below is an unapproved engineering assumption and does not resolve them.
- The initial Scenario A event-field assumptions are recorded in ADR-17. The hash design is approved under ADR-18, and six representative JSONB round-trip cases passed against `auditlog_integration_test`; idempotency remains deferred under ADR-19.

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
- **Scenario C:** Clarify the regulatory requirement about auditing access to client account data (`SCP-03`, `BR-C01–BR-C02`). A provisional recording slice is described below but does not establish stakeholder requirements or acceptance.

The repository also specifies .NET 10, ASP.NET Core, PostgreSQL, EF Core, SHA-256, xUnit, layered architecture, dependency injection, asynchronous I/O, input validation, structured logging, transactions where atomicity is required, deterministic hashing, attention to concurrent writes, protection of sensitive information, and meaningful tests.

The SRS retains its original wording and status labels. Human-approved architecture decisions settle the technical hash-chain design choices documented here; they do not amend the SRS or establish that any acceptance criterion has been validated. Event/business details, API contracts beyond the approved verification route, operational targets, Scenario B policies, and Scenario C requirements remain subject to their existing clarifications.

**SRS status note:** `requirements.md` still marks verification semantics and chain scope as needing clarification/blocking, and AC-A02 still describes scope/result format as blocking. The approvals documented here resolve those technical design choices for this assessment; they do not amend the requirements or formally accept AC-A02. The requirements document is intentionally left unchanged. AI-017 implemented atomic hash-chain append; AI-018 implemented the full-chain evaluator, Application use case, and `GET /audit/verify` endpoint. Acceptance and runtime validation remain outstanding.

**AI-018 validation and deployment limitations:** PostgreSQL runtime snapshot, concurrency, and tampering verification has not been performed. The existing migration and model snapshot do not yet contain the chain schema. Database deployment remains subject to inspection, explicit approval, and the empty-table preconditions documented under ADR-14. Authorization for external exposure remains unresolved under ADR-13.

## 2. Proposed architecture

```mermaid
flowchart TB
    Client[API consumers]
    Api[AuditLog.Api - Controllers, validation, serialization]
    App[AuditLog.Application - Use cases, ports, orchestration]
    Domain[AuditLog.Domain - Audit event and chain rules]
    Infra[AuditLog.Infrastructure - EF Core, PostgreSQL, hashing adapters]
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

The SRS confirms capabilities, not HTTP routes or wire contracts. AI-019B implemented query behavior based on the AI-019A proposal; AI-020 adds the append HTTP route by reusing the existing append use case and atomic appender. These API contracts remain implementation assumptions, do not amend the SRS, and do not resolve FR-A06. The verification route remains the human-approved assessment route.

| Capability     | Proposed route              | Contract status                                                                                                                 |
| -------------- | --------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| Append         | `POST /api/v1/audit-events` | Implemented by AI-020 using the existing append use case and appender; the API contract is an implementation assumption and FR-A06 remains open. |
| Query/paginate | `GET /api/v1/audit-events`  | AI-019B query implementation assumptions; formal SRS acceptance remains open under FR-A02, FR-A03, and ADR-09.                    |
| Verify chain   | `GET /audit/verify`         | Full global-chain verification is synchronous; its result contract is described in Section 5.                                   |

The API should not expose update or delete operations for audit records. Error response formats and exact client-visible failure semantics also require approval. A consistent problem-details format is a recommendation, not an SRS requirement.

### Append HTTP contract — AI-020 implementation assumptions

`POST /api/v1/audit-events` accepts `eventType`, `actorId`, required `resourceType` and `resourceId`, and an optional object-valued `payload`. The endpoint does not accept an event ID or timestamp: the existing Application use case generates the event ID and obtains/truncates the UTC timestamp using `TimeProvider`, then delegates persistence and atomic chain append to the existing Infrastructure appender.

A successful append returns `201 Created` with `eventId`, `timestamp`, and `chainPosition`. Its `Location` identifies the existing audit-event query resource filtered by the new event ID. Invalid required values, an incomplete/blank resource pair, or a supplied non-object payload return `400 Bad Request` with Problem Details. Operational append failures are not converted into validation errors. The caller-supplied `actorId` is not an authenticated identity; no authentication or authorization policy is added.

These are API implementation assumptions only. They do not formally accept FR-A01/FR-A06 or finalize the business event contract; FR-A06 remains unresolved. The atomic transaction, hash-chain behavior, validation rules, and server-generated values continue to be owned by the existing Application, Domain, and Infrastructure implementations.

### Query and pagination implementation assumptions — AI-019B

These assumptions implement the AI-019A proposal for this task; they are not approved stakeholder requirements. They use the existing `AuditEvent` fields and persisted global `chain_position`; they do not add Domain fields or change ADR-18.

**Filters:** Support exact matches for `eventId`, `eventType`, and `actorId`; exact `resourceType` plus `resourceId` as a pair; and an optional `timestampFrom`/`timestampTo` range. These fields locate one event, narrow by the existing event classification/actor/resource metadata, or bound an investigation by the existing service timestamp. Do not support arbitrary payload searches: payload query syntax, indexing, and sensitive-data semantics have not been approved. String filters use exact, case-sensitive equality without wildcard, prefix, or implicit trimming behavior. If supplied, `resourceType` and `resourceId` must be supplied together.

Timestamp bounds are UTC instants: `timestampFrom` is inclusive and `timestampTo` is exclusive. Require an explicit RFC 3339 offset and normalize the instant to UTC; reject input precision finer than the persisted six fractional digits. If both bounds are supplied, require `timestampFrom < timestampTo`. A malformed identifier or timestamp, blank string filter, incomplete resource pair, or invalid range returns `400 Bad Request` with Problem Details. A valid query with no matches returns `200 OK` with an empty `items` array and no continuation token.

**Ordering:** Return events by `chain_position` ascending. It is the existing unique, monotonically increasing global-chain position and therefore provides deterministic ordering, including when multiple events share the same microsecond timestamp. Timestamp is a filter, not the ordering key.

**Pagination:** Prefer keyset/cursor pagination over offset pagination. Offset pagination is familiar and simple, but appends can shift page boundaries and large offsets require increasingly costly skips. A cursor keyed by the unique chain position follows the existing indexed chain order and avoids those shifts.

Use page size 50 by default and cap it at 200. Accept only integer values from 1 through 200; reject invalid values with `400 Bad Request` rather than silently clamping. The first request captures the current global chain-head position as an upper bound and returns only events at or below it. A versioned opaque `nextPageToken` binds the last returned position, that upper bound, the normalized filters, and page size. Protect the token with ASP.NET Core Data Protection so tampering is rejected; it is not an authorization credential, and no confidentiality or authorization guarantee is claimed. Continuation requests supply only the unchanged token. A malformed or unsupported token returns `400`. Return `nextPageToken: null` when no further matching events remain; do not calculate a total count. Deployments that expect tokens to survive restarts or work across instances must persist and share a compatible Data Protection key ring.

The upper bound prevents later appends, which receive higher chain positions, from shifting or entering the traversal. Under the append-only service model, following unchanged server-issued tokens therefore avoids duplicates and omissions for the bounded set. This is not a database snapshot spanning HTTP requests and does not protect against privileged out-of-band updates or deletions. The first-page head/read behavior and each page query still need appropriate per-request consistency in implementation.

### Query HTTP contract — AI-019B implementation assumptions

- **Query:** `GET /api/v1/audit-events`, with optional `eventId`, `eventType`, `actorId`, `resourceType`, `resourceId`, `timestampFrom`, `timestampTo`, `pageSize`, and `continuationToken` parameters. A first-page response is `200 OK` with `{ "items": [...], "nextPageToken": ... }`; each item contains the existing event fields and `chainPosition`, but not internal hash-chain digests. A continuation request supplies only the returned token unchanged; it does not supply or change filters or page size.
- **Error behavior:** Return `400 Bad Request` with Problem Details for malformed requests or invalid tokens; return `200 OK` for empty query results. Operational failures are not represented as empty results. These are implementation choices for this assessment, not approved SRS requirements.

No authorization policy is proposed. Authorization for external exposure remains unresolved under ADR-13; query results may include the stored payload, so external exposure requires an approved access-control and data-classification decision.

These implementation assumptions do not formally accept AC-A03 or AC-A04; acceptance remains subject to their stated criteria and human review.

**Verification mode:** The approved assessment design is a synchronous, full-chain verification with no request body. A tampered chain is reported as a verification result (`isValid: false`), not as an HTTP server error. Performance and response-time targets remain unspecified.

## 4. Audit Event Model — Initial Scenario A Contract

**Status:** Initial project-level assumptions accepted; subject to future stakeholder clarification.

The initial Scenario A domain model uses an immutable `AuditEvent` entity. The following contract provides a working baseline for implementation without claiming that all field semantics were explicitly specified in the original SRS.

### Initial event fields

| Field          | Required | Initial representation | Description                                                                                                  |
| -------------- | -------- | ---------------------- | ------------------------------------------------------------------------------------------------------------ |
| `EventId`      | Yes      | `Guid`                 | Service-generated event identifier.                                                                          |
| `EventType`    | Yes      | `string`               | Non-empty event type.                                                                                        |
| `ActorId`      | Yes      | `string`               | Opaque identifier of the responsible actor.                                                                  |
| `ResourceType` | No       | `string?`              | Type of the affected resource.                                                                               |
| `ResourceId`   | No       | `string?`              | Identifier of the affected resource.                                                                         |
| `Payload`      | No       | Structured JSON object | Event-specific information.                                                                                  |
| `Timestamp`    | Yes      | `DateTimeOffset`       | Service-generated UTC acceptance timestamp, truncated to microsecond precision before Domain event creation. |

### Domain invariants

1. `EventId` must be unique and service-generated.
2. `EventType` must contain a non-whitespace value.
3. `ActorId` must contain a non-whitespace value.
4. System-originated events must identify an explicit system principal.
5. `ResourceType` and `ResourceId` must either both be present or both be absent.
6. `Payload` is optional and, when supplied, must represent a JCS-compatible JSON object; duplicate property names are rejected recursively and array order remains significant.
7. `Timestamp` must represent a UTC service acceptance time, normalized to microsecond precision before Domain event creation.
8. An accepted event is immutable and must not expose ordinary modification or deletion operations.

### Timestamp semantics

The initial timestamp records when the audit service accepts the event. It does not necessarily represent the time when the underlying business action occurred.

### Payload and sensitive data

Payload is optional. Its concrete representation must preserve structured JSON semantics and avoid unintended mutation after event creation. The approved hash profile requires recursively rejecting duplicate JSON property names, representing absent payload as JSON `null`, and preserving array ordering. Numeric values must conform to RFC 8785's JCS profile. The exact implementation behavior for numeric edge cases must be tested before relying on persisted hashes.

Sensitive-data restrictions and permitted payload contents must follow `SEC-A03`. The initial implementation must not assume that arbitrary client-provided data is safe to persist.

The in-memory representation and ownership strategy must be reviewed during implementation. For example, a JSON representation must not allow callers to mutate an already accepted event through a shared mutable object.

### Hash-chain boundary

The approved hash envelope includes all seven immutable `AuditEvent` fields, the previous hash, and canonicalization version; it excludes the event's own hash. The envelope is serialized with RFC 8785 JCS version 1 and encoded as UTF-8 before SHA-256 is computed. The versioned envelope and byte-level details are specified in Section 5 and ADR-18.

The approved chain is global, ordered by monotonically increasing 1-based `chain_position`, and starts from a fixed 32-byte all-zero previous-hash sentinel. The hash columns are PostgreSQL `bytea` values exactly 32 bytes long; the canonicalization version is a positive small integer.

`Jcs.Net` 0.2.0 is selected for Infrastructure only; Domain remains independent of serialization packages. The Infrastructure adapter uses the library's `JsonElement` API and strict recursive duplicate-property detection. The adapter rejects negative zero, numbers outside finite binary64 support or underflowing to zero, U+0000 in property names or string values, and nesting beyond 64 levels. PostgreSQL `jsonb` cannot store U+0000 and discards duplicate property names; both are therefore excluded from accepted hash-profile inputs and rejected by the adapter. `jsonb` may store numbers outside the adapter's IEEE-754 binary64 profile, but those values are likewise unsupported by JCS canonicalization.

**AI-015 hash implementation status:** At the completion of AI-015, before AI-017, Infrastructure constructed the approved version-1 envelope, canonicalized it through the existing adapter, computed SHA-256 over the canonical UTF-8 bytes, and returned the raw 32-byte digest. The calculator required a 32-byte previous hash and a UTC timestamp aligned to microsecond precision, but was not yet integrated into append persistence or chain sequencing. **AI-017 status:** AI-017 subsequently integrated this existing ADR-18 calculator into Infrastructure atomic append and chain sequencing. PostgreSQL runtime locking, concurrency, and rollback behavior remain unverified because the AI-017 PostgreSQL integration tests were not run.

**AI-014 validation status:** The initial JSONB integration-test attempt did not proceed because `AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING` was missing; no database was accessed during that attempt. A subsequent run using the configured connection succeeded: 6 JSONB integration tests passed, 0 failed, 0 skipped. The `AuditLog.UnitTests` project had no matching tests for this filter, as expected; the build succeeded with one warning for that unmatched filter. The full unit-test suite was not run. The successful result covers only these six tested JSONB cases and does not establish general JSONB compatibility; append integration is implemented separately under AI-017.

### Layer responsibilities

| Layer          | Responsibility                                                                                                    |
| -------------- | ----------------------------------------------------------------------------------------------------------------- |
| Domain         | `AuditEvent` representation, timestamp precision normalization contract, and canonical hash input rules.          |
| Application    | Append and verification use-case orchestration through interfaces.                                                |
| Infrastructure | PostgreSQL persistence, hash computation, row locking, transaction coordination, and verification data retrieval. |

Application must not depend on EF Core or manage EF Core transactions directly. AI-017 implements event insertion and chain-head advancement atomically at the Infrastructure persistence boundary; the Application receives only an Application-owned append metadata type.

### Deferred decisions

Idempotency and system principal naming remain separate decisions. Broader PostgreSQL `jsonb`/JCS compatibility beyond the six representative AI-014 cases, and migration treatment of any existing event rows, remain unverified; no historical ordering may be invented. AI-017 wires the selected `Jcs.Net` 0.2.0 canonicalizer and ADR-18 hash calculator into the Infrastructure append path; this requires the chain schema to be deployed before the append path can run against PostgreSQL.

**Related decisions:** ADR-17, ADR-18, ADR-19.

**Related requirements:** `FR-A01`, `FR-A04`, `FR-A05`, `FR-A06`, `SEC-A01`, `SEC-A02`, `SEC-A03`, `SEC-A04`, `SEC-A05`, `EDGE-A02`, `NFR-A01`, `NFR-A02`, and `INT-X01`.

## 5. Approved SHA-256 chain, consistency, and threat model

The following technical design is human-approved for this assessment. It addresses `FR-A04`, `FR-A05`, `NFR-A01`, `NFR-A02`, `SEC-A01`, `SEC-A04`, `SEC-A05`, `INT-X01`, `AC-A02`, `AC-A05`, and the technical ordering aspect of `AC-A06`. This approval records architecture decisions; it does not modify the original SRS status wording or claim acceptance criteria have been validated.

### Canonical envelope and hashing formula

For each event, build a versioned canonical JSON envelope containing the seven immutable `AuditEvent` fields (`EventId`, `EventType`, `ActorId`, `ResourceType`, `ResourceId`, `Payload`, and `Timestamp`), `previousHash`, and `canonicalizationVersion`. Exclude `event_hash` itself.

The exact formula is:

`event_hash = SHA-256(UTF-8(JCS(canonical_envelope)))`

Use RFC 8785 JSON Canonicalization Scheme (JCS), version 1. Its canonical property-name ordering is lexicographic by UTF-16 code units. The envelope property names and their resulting JCS order are:

1. `actorId`
2. `canonicalizationVersion`
3. `eventId`
4. `eventType`
5. `payload`
6. `previousHash`
7. `resourceId`
8. `resourceType`
9. `timestamp`

Field encoding rules:

- `eventId` is the lowercase canonical GUID `D` representation.
- Event and resource strings are hashed exactly as stored; no case-folding or Unicode normalization is applied.
- `resourceType`, `resourceId`, and absent `payload` are represented explicitly as JSON `null`; fields are not omitted.
- `previousHash` is represented in the envelope as 64 lowercase hexadecimal characters derived from the preceding 32-byte digest.
- `timestamp` is UTC and formatted with exactly six fractional digits, for example `2026-12-27T10:14:50.123456Z`.
- `canonicalizationVersion` is the positive integer `1` for the initial version.
- Nested payload objects use JCS recursively. Object key order and insignificant JSON whitespace do not affect the canonical bytes; array order remains significant.
- Duplicate property names are rejected recursively. Numeric values must conform to RFC 8785's JCS profile. The implementation must reject values it cannot canonicalize under that profile rather than silently changing them.
- Encode the complete canonical envelope as UTF-8 without a byte-order mark. Compute SHA-256 over those bytes. Store the resulting digest as 32 bytes; lowercase hex is a textual representation only.

`Jcs.Net` 0.2.0 is selected and referenced only by `AuditLog.Infrastructure`. The adapter uses `JsonCanonicalizer.CanonicalizeToUtf8(JsonElement)` directly, without manual property sorting or parse-and-reserialize before duplicate detection. It applies the approved input checks for negative zero, unsupported binary64 values, underflow to zero, U+0000, and the 64-level nesting limit. PostgreSQL `jsonb` rejects U+0000; the adapter rejects it before persistence. Unit tests cover the adapter's canonical bytes and rejection behavior. AI-014's six PostgreSQL `jsonb` round-trip tests passed and validated canonical-byte equivalence for their representative inputs only; equivalence for every possible JSON value and edge case is not established and must not be assumed before hash-chain persistence is enabled.

### Timestamp precision and event compatibility

PostgreSQL persists the timestamp as `timestamptz(6)`. The Application must normalize the UTC `TimeProvider` timestamp by truncating sub-microsecond precision **before** creating the Domain event. The same normalized instant is used for the Domain event, append result, persistence, and hash input. This avoids hashing a 100-nanosecond value that PostgreSQL later stores at microsecond precision.

The current Domain payload validation only requires an object root. The Infrastructure adapter rejects duplicate property names recursively and enforces the approved numeric profile. AI-017 invokes it before event or head writes, while keeping Domain independent of serialization packages. This approved hash profile does not select a payload schema, impose new size limits, or settle sensitive-data policy.

### Global chain and genesis behavior

Use one global chain for this assessment. Each event receives a monotonically increasing, 1-based `chain_position`, which defines its order; timestamps are not ordering keys.

The first event's `previous_hash` is a reserved 32-byte all-zero sentinel:

`0000000000000000000000000000000000000000000000000000000000000000`

This value is a genesis marker, not a digest of a genesis event. The first event hash includes that sentinel as its `previousHash`. The singleton chain-head row is initialized to position `0` and the same sentinel.

Partitioned chains are not in the current design. A global chain gives one verifiable order and a straightforward assessment demonstration, at the cost of serializing all appends on one head. Changing scope later would require a separately approved chain identity, genesis, and verification contract.

### Persistence schema

Retain the existing immutable event fields and add:

| Column                     | PostgreSQL type              | Purpose                                                    |
| -------------------------- | ---------------------------- | ---------------------------------------------------------- |
| `chain_position`           | `bigint NOT NULL`            | 1-based global order; unique.                              |
| `previous_hash`            | `bytea NOT NULL`             | Preceding digest or the 32-byte genesis sentinel.          |
| `event_hash`               | `bytea NOT NULL`             | SHA-256 digest, exactly 32 bytes.                          |
| `canonicalization_version` | positive `smallint NOT NULL` | Selects the canonical envelope version used for the event. |

Add a separate singleton chain-head table holding the global chain key, last position, and last hash. Keep event rows append-only; only this separate head row is advanced by normal appends. Retain the event primary key and add a unique constraint/index for `chain_position`; add constraints for 32-byte hash lengths and positive canonicalization version.

**Infrastructure model and migration status (AI-016, AI-024, subsequent database validation):** `AuditEventRecord` and the singleton `AuditChainHeadRecord` are mapped in the Infrastructure EF Core model, including the approved PostgreSQL types, uniqueness and check constraints, and the global position-0 genesis seed. ADR-05 approves a singleton global chain head but does not mandate a literal key value. Infrastructure uses the fixed text key `"global"` as a storage-level convention: the primary key and fixed-key check allow at most one head row and prevent additional chain keys, without introducing a new chain identity or partitioning rule. The model seeds that row at position `0` with the 32-byte zero sentinel. Its check constraints require that position `0` retain that exact sentinel, while allowing any 32-byte hash at positions greater than `0`. AI-016 initially delivered only the model and snapshot; AI-024 subsequently generated the additive `20261228145232_AddAuditChainPersistence` migration without changing the historical initial migration. The migration was later applied successfully to the dedicated `auditlog_integration_test` database only. Before application, `audit_events` was verified empty; afterward, migration history and schema were inspected in pgAdmin, including the initialized global head at position `0` with the 32-byte zero hash. This establishes migration behavior for that disposable database, not for other environments or populated databases. No historical event positions or hashes were backfilled.

**Atomic append status (AI-017):** Infrastructure begins a transaction, locks the singleton head with PostgreSQL `SELECT FOR UPDATE`, validates the head and checked next position, computes the event hash with the existing ADR-18 calculator, inserts the event, updates the head, and commits both changes atomically. The Application receives the normalized event timestamp and committed chain metadata through Application-owned types. No automatic retries or exactly-once behavior are introduced. The PostgreSQL integration-test project, including append and concurrency coverage, subsequently passed with 60 passed, 0 failed, and 0 skipped against the configured disposable database. This runtime evidence does not establish unspecified workload targets, exactly-once behavior, or stakeholder acceptance of open append/query contracts.

### Concurrent append and transaction boundary

Infrastructure serializes appends through the singleton head row using PostgreSQL `SELECT ... FOR UPDATE`. In one database transaction it:

1. Locks and reads the current head.
2. Assigns the next `chain_position` and uses the head hash as `previous_hash`.
3. Computes the event hash.
4. Inserts the event and updates the head.
5. Commits both changes atomically.

The row lock is held until commit or rollback. The unique position constraint is a second integrity check. Failures or cancellation before transaction commit roll back the event insertion and chain-head update together; exceptions are not converted into success. No automatic retries are added. A commit failure can have an uncertain outcome, leaving the caller unsure whether the operation committed, as specified by ADR-07; the design makes no exactly-once claim. Idempotency remains deferred under ADR-19.

### Verification algorithm and response

`GET /audit/verify` performs a read-only traversal of the **entire global chain** using a consistent database snapshot. The verifier:

1. Starts at expected position `1` and the genesis sentinel.
2. Reads events ordered by `chain_position`.
3. Checks positions are contiguous.
4. Checks each `previous_hash` equals the preceding verified digest.
5. Recomputes each event hash using the existing ADR-18 calculator for supported canonicalization version 1 and compares it to `event_hash`. Unsupported versions are integrity failures and are never passed to the version-1 calculator.
6. Compares the final position and digest with the chain-head row.

An initialized empty chain (head position `0`, genesis hash, no events) is valid. Missing head state or disagreement between the events and head is invalid. The response reports verification outcome, not a server fault, when the chain is inconsistent. A recommended result shape is:

```json
{
  "isValid": false,
  "checkedEventCount": 17,
  "firstInconsistency": {
    "chainPosition": 12,
    "eventId": "2f7c18af-61ad-40d2-8b39-fcae0b07c026",
    "violation": "EventHashMismatch"
  }
}
```

For a valid or empty chain, `isValid` is `true` and `firstInconsistency` is `null`. For a missing position, `eventId` may be null while the expected `chainPosition` and violation are reported. Violation types should distinguish at least sequence gaps, previous-hash mismatch, event-hash mismatch, head mismatch, invalid genesis/missing head, and unsupported canonicalization version. An inability to access the database is an operational error, not an `isValid: false` chain result.

Full verification is O(n); no performance or availability target is implied. A consistent snapshot prevents one verification run from observing a mixture of database states during concurrent appends.

**AI-018 implementation status:** The Application owns `IAuditChainVerifier`, `VerifyAuditChainUseCase`, and the verification result/inconsistency types. Infrastructure reads events in chain-position order and the chain head in one read-only PostgreSQL `Repeatable Read` transaction; transaction lifetime includes both reads and verification. It checks the genesis/head state, contiguous positions, previous-hash links, event hashes using the existing ADR-18 version-1 calculator, and the final chain-head position/digest. It returns only the first integrity inconsistency. The empty chain is valid only when the global head exists at position 0 with the zero sentinel. The API exposes `GET /audit/verify`; chain integrity failures return HTTP 200 with the result, while database/operational exceptions remain errors handled as HTTP 500.

The response fields `isValid`, `checkedEventCount`, and `firstInconsistency`, including `chainPosition`, optional `eventId`, and a violation name, are an implementation choice based on the architecture recommendation, not a newly approved stakeholder wire contract. Authorization remains unresolved under ADR-13; no custom policy was introduced, and external exposure requires an approved access-control decision.

**AI-018 validation and limits:** The evaluator and application use-case delegation have focused unit coverage, and controller-level tests verify that valid and invalid verification results map to HTTP 200 responses. At the AI-018 milestone, PostgreSQL runtime verification had not yet been performed and the chain migration had not yet been generated or applied. Subsequent work generated and applied the additive migration to `auditlog_integration_test` under the empty-table precondition described above. The later full PostgreSQL integration-test project passed with 60 passed, 0 failed, and 0 skipped. The focused real-verifier tests passed with 3 passed, 0 failed, and 0 skipped; the valid persisted chain/genesis test, tampered-event test, and tampered-head-hash test all passed. Both tampering tests verified restoration of the original persisted values. The user-reported full solution build succeeded for all 6 projects with 0 warnings and 0 errors, and `git diff --check` passed. This evidence validates the tested database and cases, not every possible corruption, deployment environment, or operational condition. Runtime connection configuration uses the conventional `ConnectionStrings:AuditLog` key and fails clearly when absent; this key remains an implementation assumption.

### Tampering demonstration and security limits

In the dedicated PostgreSQL integration database, append a valid event, then use a privileged test connection to change its payload to another valid JSON object without changing its hashes. `GET /audit/verify` should return `isValid: false` and identify that event as the first `EventHashMismatch`. Tests should also cover a broken previous hash, a missing middle or tail position, and a chain-head mismatch. The direct database mutation is a test demonstration, not an application update operation.

The hash chain detects changes relative to the stored chain state; it does not authenticate the actor or event source, prove completeness, provide confidentiality or trusted time, or prevent deletion of the entire chain. A privileged database administrator able to rewrite all events, hashes, positions, and the head can create a new internally consistent chain. External trusted checkpoints are a future enhancement only and are not part of this design (`REC-04`).

### Migration precondition

Existing PostgreSQL test or development records may exist. Before generating the hash-chain migration, inspect the intended database and obtain explicit migration/reset approval. Do not silently backfill existing events with an invented historical order. The initial chain migration requires an empty `audit_events` table unless a separate backfill policy is approved. Migration ownership and operational procedures remain open under ADR-14.

## 6. PostgreSQL and EF Core

- Keep EF Core entities and DbContext inside Infrastructure.
- Use EF Core for mappings, ordinary query execution, and migrations; keep canonicalization rules independent of EF Core.
- Use PostgreSQL `bytea` for `previous_hash` and `event_hash`, each exactly 32 bytes, and a positive small integer for `canonicalization_version`.
- Enforce unique 1-based `chain_position`; keep the global chain head in a separate singleton table.
- Use PostgreSQL constraints for approved uniqueness, digest lengths, positive versions, and chain-position invariants.
- Use bounded result retrieval and parameterized queries.
- Add indexes only after the actual query contract is approved.
- Keep event-row behavior append-only through the application; separate any mutable chain-head bookkeeping.
- Use asynchronous database I/O and propagate cancellation, consistent with `NFR-X02`.

EF Core migrations are the proposed schema-evolution mechanism. Running schema-changing migrations implicitly at application startup is not assumed. Migration ownership, deployment timing, environment process, and recovery remain open under `OPS-R04` and ADR-14.

### Approved hash-chain implementation sequence

1. Inspect the intended PostgreSQL database and determine whether `audit_events` contains records. Obtain explicit migration/reset approval before generating a chain migration. Require an empty table unless a separate backfill policy is approved; do not infer historical order.
2. Implement and test the Infrastructure-owned JCS adapter using the selected `Jcs.Net` 0.2.0 API; preserve the Domain's independence from serialization packages and validate against RFC 8785 standard vectors.
3. Enforce the approved duplicate-name, numeric, U+0000, and nesting constraints before persistence, and ensure the Application truncates timestamps to microsecond precision before creating the Domain event.
4. Define and test the Infrastructure EF model for chain metadata and the singleton head. Do not generate or apply its migration until the intended database has been inspected and explicit migration/reset approval obtained; require an empty `audit_events` table unless a separate backfill policy is approved.
5. Implement Infrastructure append coordination with the head-row lock and one transaction for event insert plus head advancement; add no automatic retries.
6. Implement full-chain verification over a consistent PostgreSQL snapshot and expose the approved `GET /audit/verify` contract in the API layer.
7. Verify deterministic hashing, concurrent appends, transaction rollback, valid and empty chains, tampering, missing positions, and head mismatches with unit and PostgreSQL integration tests.

This sequence records the intended implementation order. The implementation and PostgreSQL test evidence recorded in the status paragraphs above supersede the sequence's earlier pending state; they do not establish stakeholder acceptance of unresolved requirements or operational policies.

## 7. Scenario B accommodation

Scenario B capabilities are confirmed, but policies and behavior remain open (`FR-B01–FR-B05`, `SEC-B01–SEC-B04`). The following initial scaffolding is an explicitly unapproved engineering assumption; it does not select stakeholder policy or complete Scenario B.

| Capability  | Architectural accommodation                                                                          | Unresolved decisions                                                        |
| ----------- | ---------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------- |
| Retention   | `AuditRetentionPolicy` represents an explicitly supplied optional duration. `AuditRetentionWindowEvaluator` non-destructively checks whether that duration has elapsed relative to the event timestamp and a supplied evaluation time; it does not select or execute an expiry outcome. No default duration or deletion behavior exists. | Duration, authoritative time basis, scope, outcome, holds, precedence, schedule, authorization. |
| Archival    | No archival workflow is implemented. A storage boundary can be introduced when destination and retrieval needs are known. | Archive meaning, destination, queryability, verification, failure recovery. |
| Redaction   | The Application export projection can remove caller-selected exact property names recursively from payload JSON. Stored events and hashes are not changed. This does not define a mandatory field policy. | Eligible fields, authority, reversibility, and integrity semantics. |
| Bulk export | An Application async stream pages through the existing query using its chain-head upper bound and includes event IDs, chain positions, previous/event hashes, and canonicalization version. It creates no file or external delivery. | Scope, format, access, size, delivery, consistency, resumability. |

These are provisional implementation assumptions, not approved decisions or acceptance of `FR-B01–FR-B05`. The retention evaluator only compares the supplied event timestamp and evaluation instant against an explicit duration; the use of event time as the retention basis is a technical proposal requiring approval. It does not mark, delete, archive, or mutate records. The export is an in-process stream, not a durable artifact or HTTP endpoint; its pages are not one database snapshot, and it does not claim that a filtered export independently verifies the full chain. A redacted projection is labeled separately, retains the original hash evidence, and is not itself the original hash input; original chain verification continues against the stored unmodified events. A separate redacted view, append-only redaction record, destructive mutation, and cryptographic erasure remain alternatives, not selected behavior. Retention deletion may also affect chain continuity; the approved policy must define retained evidence and verification boundaries.

No Scenario B HTTP endpoint, job scheduler, durable archival provider, or policy engine is implemented or specified.

## 8. Scenario C — Provisional recording slice; requirements unresolved

The confirmed scope remains only that the assessment concerns regulators auditing access to client account data (`BR-C01`). The business meaning and applicable obligations remain unresolved (`BR-C02`, `Q-C01–Q-C10`); this provisional implementation does not complete Scenario C or satisfy `AC-C01–AC-C03`.

The `POST /api/v1/client-account-access-audits` contract records a structured event through the existing Application append use case and atomic Infrastructure appender. It uses event type `client-account.access`, resource type `client-account`, and the account ID as the queryable resource ID. Its payload contains `activityCategory`, `clientId`, `accountId`, `accessOutcome`, `actorIdentitySource` (`caller-supplied`), and optional `correlationId`. The request field is `assertedActorId`; it maps to the existing event `ActorId` field but is explicitly a caller claim, not authenticated identity. The existing append use case supplies the event ID and UTC timestamp and preserves the existing SHA-256 chain behavior.

These are explicitly unapproved engineering assumptions. Activity category and access outcome are non-empty caller-supplied strings; no category or outcome catalog is defined or enforced. The endpoint does not authenticate or verify `assertedActorId`. Client ID and activity category are stored in the payload and are not independently filterable by the existing query API; account resource, actor, event type, and time filters remain available.

The endpoint records only events submitted to this service. Instrumentation of actual client-account access points, trusted identity capture, completeness guarantees, regulator-specific queries/reports, regulator authorization, retention/privacy policy, notifications, and regulatory compliance claims are not implemented or specified. `ALT-C01–ALT-C04` remain alternatives, not approved requirements. Stakeholder clarification remains necessary before Scenario C acceptance.

## 9. Cross-cutting implementation guidance

### Security and validation

- Authentication and authorization policies are not specified; do not invent roles or select a regulator access model (`SCP-04`, `SCP-05`, `SEC-X01`).
- Hash-chain integrity does not authenticate actor identity or event source; trusted actor identity remains a separate authentication/authorization concern under ADR-13.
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

- **AuditLog.UnitTests:** Test Domain invariants, JCS standard vectors, canonical envelope ordering/encoding, timestamp precision, null handling, duplicate-name rejection, numeric-profile rejection, deterministic hashes, and chain-link validation.
- **AuditLog.IntegrationTests:** Against PostgreSQL, test mappings and constraints, full-chain verification, empty-chain behavior, concurrent appends and contiguous positions, atomic event/head persistence and rollback, and database tampering/missing-record detection.
- **API integration tests:** Test the approved `GET /audit/verify` route and its verification-result contract; a tampered chain must return `isValid: false`, not a server-error result.
- **Operational tests:** Test migrations, restore, health checks, and monitoring only when their required behavior and ownership are defined.

PostgreSQL-specific `SELECT FOR UPDATE`, transaction, and snapshot behavior must be tested against PostgreSQL, not an in-memory substitute. Tampering demonstrations use a privileged test connection to modify a valid event field directly; they do not add an application update operation. Do not treat these planned tests as evidence that AC-A02, AC-A05, or AC-A06 has passed. Map implemented behavior and executed test evidence to requirements as described in the SRS traceability approach (`NFR-X04`, `AC-X01`).

## 11. Architecture decision register

| ID     | Decision                          | Alternatives and trade-offs                                                                                                                     | Status                                                                                                                                                                      |
| ------ | --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| ADR-01 | Layering and dependency direction | Direct cross-project dependencies are simpler initially but increase coupling; inward dependencies preserve isolation and testability.          | Recommendation: Use the dependency rules in Section 2.                                                                                                                      |
| ADR-02 | Event contract                    | Approve the candidate fields, revise them, or define another schema. Additional fields increase context but also privacy and validation burden. | Initial project-level assumptions recorded in ADR-17; stakeholder confirmation remains open (`FR-A06`).                                                                     |
| ADR-03 | Payload representation            | `jsonb` is flexible and queryable; rigid fields are more constrained; arbitrary payloads complicate validation and canonicalization.            | Open: Approve payload structure, versioning, and query needs.                                                                                                               |
| ADR-04 | Timestamp authority               | Caller time may reflect source occurrence but may be inaccurate; service time is controlled but may not represent source time.                  | Initial project-level assumption recorded in ADR-17; stakeholder confirmation remains open.                                                                                 |
| ADR-05 | Chain scope                       | Global chain gives a single order but serializes appends; partitioned chains require additional identity and verification rules.                | Approved: one global chain, 1-based position, and fixed zero-byte genesis sentinel (`SEC-A05`, `REC-02`).                                                                   |
| ADR-06 | Canonical hash format             | Ad hoc serialization is fragile; versioned JCS supports deterministic verification and future compatibility.                                    | Approved: SHA-256 over UTF-8 bytes of the version-1 JCS envelope as specified in ADR-18; implementation selection and profile validation remain open (`SEC-A04`, `REC-01`). |
| ADR-07 | Chain coordination                | Head-row locking serializes writes; optimistic concurrency would require different conflict/retry behavior.                                     | Approved: PostgreSQL singleton-head `SELECT FOR UPDATE` and atomic event/head transaction; no automatic retries (`NFR-A02`).                                                |
| ADR-08 | Retry and idempotency             | Blind retries risk duplicates; idempotency changes the request contract; surfacing uncertain outcomes requires caller reconciliation.           | No automatic retries approved; idempotency and uncertain-commit behavior remain open under ADR-19.                                                                          |
| ADR-09 | Pagination                        | Offset pagination is familiar but may shift during appends; cursor pagination can be stable but adds token and ordering complexity.             | Open: Approve pagination contract (`FR-A03`).                                                                                                                               |
| ADR-10 | Verification mode                 | Full-chain synchronous verification is simple but O(n); background verification needs operation lifecycle and state.                            | Approved: consistent-snapshot full-chain verification at `GET /audit/verify`; tampering is an `isValid: false` result.                                                      |
| ADR-11 | Trusted checkpoints               | External checkpoints add trust and operational dependencies beyond an internally consistent chain.                                              | Deferred future enhancement only; not part of current design (`REC-04`).                                                                                                    |
| ADR-12 | Scenario B policies               | Retention, archive, redaction, and export choices affect integrity, privacy, and recovery.                                                      | Stakeholder approval required before feature behavior is fixed (`FR-B01–FR-B05`).                                                                                           |
| ADR-13 | Identity and authorization        | Identity provider and permissions vary; selecting roles without requirements invents policy.                                                    | Stakeholder approval required (`SCP-05`, `SEC-X01`).                                                                                                                        |
| ADR-14 | Migration operations              | Startup migrations are convenient but blur deployment privilege and failure behavior; controlled deployment migrations add operational steps.   | Explicit reviewed process remains recommended; inspect data and obtain migration/reset approval before chain migration (`OPS-R04`).                                         |
| ADR-15 | Operational objectives            | No workload, availability, latency, backup, or recovery targets are specified.                                                                  | Stakeholder/operations decision required (`NFR-A03`, `NFR-B01`, `OPS-R05`).                                                                                                 |
| ADR-16 | Scenario C                        | Access recording, reporting, scoped regulator queries, or a combination are possible interpretations.                                           | Business clarification required (`BR-C02`, `ALT-C01–ALT-C04`).                                                                                                              |
| ADR-17 | Initial Audit Event Contract      | Required fields and service-generated values provide a consistent baseline; final business confirmation may require revisions.                  | Accepted — Initial project-level assumptions; timestamp truncated to microseconds before Domain event creation.                                                             |
| ADR-18 | Hash input and canonicalization   | Different serialization approaches affect deterministic verification and future compatibility.                                                  | Approved version-1 JCS envelope and SHA-256; `Jcs.Net` 0.2.0 selected; six representative JSONB round-trip cases passed against `auditlog_integration_test`.                    |
| ADR-19 | Event idempotency                 | Idempotency keys can prevent duplicate effects but introduce request-contract and retention considerations.                                     | Deferred — Open decision; no idempotency behavior approved.                                                                                                                 |

For the detailed rationale, alternatives, and decision history, refer to `docs/architecture-decisions.md`.

## 12. Implementation gates and remaining open decisions

| Gate                             | Decision required before proceeding                                                                                                                                           |
| -------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1. Append/persistence contracts  | Use ADR-17 as the baseline; enforce approved JCS duplicate-name and numeric-profile rules. Actor authentication and remaining event/payload policy questions remain separate. |
| 2. Chain persistence             | The schema and chain transaction design are implemented; the additive migration was applied and verified on the empty dedicated integration database. Any other database deployment still requires its own inspection, migration approval, and safe empty-table/backfill decision. |
| 3. Query endpoints               | Approve filters, ordering, pagination style, and size limits.                                                                                                                 |
| 4. Scenario B implementation     | Approve retention, archival, redaction, and export policies, including integrity behavior.                                                                                    |
| 5. Access-control implementation | Approve identity, authorization, and sensitive-data policies.                                                                                                                 |
| 6. Scenario C implementation     | Clarify the business requirement and applicable obligations.                                                                                                                  |
| 7. Operational acceptance        | Define workload, availability, recovery, migration, backup/restore, health, and monitoring expectations.                                                                      |

The approved hash-chain choices have been implemented and exercised by the reported PostgreSQL migration and integration-test evidence above. That evidence is limited to the dedicated disposable database and the tested cases; it does not establish every acceptance criterion, deployment readiness, or stakeholder acceptance. Remaining gates and unresolved requirements still apply, and architecture approval does not change original SRS statuses.

## 13. Relationship to other documents

| Document                         | Responsibility                                                                                                                          |
| -------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------- |
| `docs/requirements.md`           | Defines assessment scope, requirements, acceptance criteria, and unresolved business questions.                                         |
| `docs/architecture.md`           | Describes the proposed architecture, project boundaries, data model, API proposals, integrity strategy, security, and testing approach. |
| `docs/architecture-decisions.md` | Records architectural decisions, alternatives, trade-offs, implementation gates, and decision status.                                   |
| `docs/ai-usage-log.md`           | Records actual AI-assisted work, human review, changes accepted or rejected, and validation evidence.                                   |
