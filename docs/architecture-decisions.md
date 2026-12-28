# AuditLogService — Architecture Decision Records

| Document detail | Description                                                                                     |
| --------------- | ----------------------------------------------------------------------------------------------- |
| Status          | Approved hash-chain architecture decisions with implementation and operational items still open |
| Parent document | `docs/architecture.md`                                                                          |
| Purpose         | Record architectural decisions, alternatives, trade-offs, and unresolved approvals.             |
| Scope           | Scenario A, Scenario B, Scenario C, and cross-cutting architecture.                             |

## Decision status definitions

- **Recommendation:** A proposed technical direction, not yet an approved business requirement.
- **Open:** Requires technical or stakeholder clarification.
- **Stakeholder approval required:** Must be approved before the affected contract or behavior is finalized.
- **Business clarification required:** Cannot be finalized until the business requirement is understood.
- **Approved:** Human-reviewed architectural decision; implementation and validation may still be pending.
- **Deferred:** Intentionally excluded from current implementation scope pending a future decision.

## 1. Architecture Decision Register

| ID     | Decision                          | Alternatives and trade-offs                                                                                                                     | Status                                                                                                                                                                       |
| ------ | --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| ADR-01 | Layering and dependency direction | Direct cross-project dependencies are simpler initially but increase coupling; inward dependencies preserve isolation and testability.          | Recommendation: Use the dependency rules in `architecture.md`.                                                                                                               |
| ADR-02 | Event contract                    | Approve the candidate fields, revise them, or define another schema. Additional fields increase context but also privacy and validation burden. | Initial project-level assumptions recorded in ADR-17; stakeholder confirmation remains open (FR-A06).                                                                        |
| ADR-03 | Payload representation            | `jsonb` is flexible and queryable; rigid fields are more constrained; arbitrary payloads complicate validation and canonicalization.            | Open: Approve payload structure, versioning, and query needs.                                                                                                                |
| ADR-04 | Timestamp authority               | Caller time may reflect source occurrence but may be inaccurate; service time is controlled but may not represent source time.                  | Stakeholder approval required.                                                                                                                                               |
| ADR-05 | Chain scope                       | Global chain gives one order but serializes appends; partitioned chains require extra identity and verification rules.                          | Approved: one global chain, 1-based position, and fixed zero-byte genesis sentinel (`SEC-A05`, `REC-02`).                                                                    |
| ADR-06 | Canonical hash format             | Ad hoc serialization is fragile; versioned JCS supports deterministic verification and future compatibility.                                    | Approved: SHA-256 over UTF-8 bytes of the version-1 JCS envelope, as specified in ADR-18; implementation selection and profile validation remain open (`SEC-A04`, `REC-01`). |
| ADR-07 | Chain coordination                | Head-row locking serializes writes; optimistic concurrency would require different conflict and retry behavior.                                 | Approved: PostgreSQL singleton-head `SELECT FOR UPDATE` and atomic event/head transaction; no automatic retries (`NFR-A02`).                                                 |
| ADR-08 | Retry and idempotency             | Blind retries risk duplicates; idempotency changes the request contract; surfacing uncertain outcomes requires caller reconciliation.           | No automatic retries approved for chain append; idempotency and uncertain-commit behavior remain open under ADR-19.                                                          |
| ADR-09 | Pagination                        | Offset pagination is familiar but may shift during appends; cursor pagination can be stable but adds token and ordering complexity.             | Open: AI-019B implements the AI-019A chain-position cursor proposal as an implementation assumption; stakeholder/SRS approval and formal acceptance remain open (`FR-A03`). |
| ADR-10 | Verification mode                 | Full-chain synchronous verification is simple but O(n); background verification needs operation lifecycle and state.                            | Approved: consistent-snapshot full-chain verification at `GET /audit/verify`; tampering is an `isValid: false` result.                                                       |
| ADR-11 | Trusted checkpoints               | External checkpoints add trust and operational dependencies beyond an internally consistent chain.                                              | Deferred future enhancement only; not part of current design (`REC-04`).                                                                                                     |
| ADR-12 | Scenario B policies               | Retention, archive, redaction, and export choices affect integrity, privacy, and recovery.                                                      | Stakeholder approval required before feature behavior is fixed (`FR-B01–FR-B05`).                                                                                            |
| ADR-13 | Identity and authorization        | Identity provider and permissions vary; selecting roles without requirements invents policy.                                                    | Stakeholder approval required (`SCP-05`, `SEC-X01`).                                                                                                                         |
| ADR-14 | Migration operations              | Startup migrations are convenient but blur deployment privilege and failure behavior; controlled deployment migrations add operational steps.   | Explicit reviewed process remains recommended; data inspection and migration/reset approval precede chain migration (`OPS-R04`).                                             |
| ADR-15 | Operational objectives            | No workload, availability, latency, backup, or recovery targets are specified.                                                                  | Stakeholder/operations decision required (`NFR-A03`, `NFR-B01`, `OPS-R05`).                                                                                                  |
| ADR-16 | Scenario C                        | Access recording, reporting, scoped regulator queries, or a combination are possible interpretations.                                           | Business clarification required (`BR-C02`, `ALT-C01–ALT-C04`).                                                                                                               |
| ADR-17 | Initial Audit Event Contract      | Required fields and service-generated values provide a consistent baseline; final business confirmation may require revisions.                  | Accepted — Initial project-level assumptions; see detailed record below.                                                                                                     |
| ADR-18 | Hash input and canonicalization   | Different serialization approaches affect deterministic verification and future compatibility.                                                  | Approved version-1 envelope; Jcs.Net 0.2.0 selected for Infrastructure; six representative JSONB round-trip cases passed against `auditlog_integration_test`.                  |
| ADR-19 | Event idempotency                 | Idempotency keys can prevent duplicate effects but introduce request-contract and retention considerations.                                     | Deferred — Open decision; no idempotency behavior approved.                                                                                                                  |

### ADR-05: Global Chain Scope and Genesis

**Status:** Approved by human review — 27 December 2026

Use one global chain for this assessment. Assign monotonically increasing, 1-based `chain_position` values; positions, not timestamps, define order. The first event's `previous_hash` is a reserved 32-byte all-zero sentinel. Initialize the singleton global chain head at position `0` with that sentinel. Store event and previous digests as PostgreSQL `bytea`, exactly 32 bytes.

The global chain is simpler to order and verify than partitioned chains but serializes append operations on one head. Partitioned chains are not part of this design.

**Traceability:** `FR-A04`, `SEC-A05`, `NFR-A02`, `REC-02`.

### ADR-07: Chain Coordination and Transaction

**Status:** Approved by human review — 27 December 2026

Serialize concurrent appends by locking the singleton global chain-head row with PostgreSQL `SELECT FOR UPDATE`. In a single database transaction, read the current position/hash, compute the next position and event hash, insert the event, advance the head, and commit. Event insertion and head advancement must not commit independently.

Do not add automatic retries or claim exactly-once behavior. Idempotency remains deferred under ADR-19. A commit whose result is uncertain may remain uncertain to the caller.

**Traceability:** `FR-A01`, `NFR-A02`, `INT-X01`, `AC-A06`.

### ADR-09: Pagination Implementation Assumptions — AI-019B

**Status:** Implemented as AI-019B technical assumptions; not a stakeholder-approved requirement or formal SRS acceptance.

Prefer keyset pagination ordered by `chain_position` ascending. The existing unique chain position gives deterministic ordering even for equal timestamps, and appends receive larger positions. Offset pagination is simpler for clients but concurrent appends can shift page boundaries, while large offsets require skipping earlier rows.

Use `pageSize=50` by default and a maximum of `200`; accept only values from 1 through 200 and return a client validation error instead of clamping. On the first request, capture the current chain-head position as a fixed upper bound. An opaque, authenticated Data Protection continuation token binds the last returned position, the upper bound, normalized filters, and page size. Later pages use the same bounded range and the unchanged token. New appends above the bound are excluded from that traversal. This is not a cross-request database snapshot; the no-duplicate/no-omission expectation applies to unchanged server-issued tokens under the append-only service model.

The Data Protection key ring must be persisted/shared where tokens need to remain valid across restarts or instances. This does not set performance targets or provide protection against privileged out-of-band data changes. Formal approval, SRS status, and acceptance criteria remain unchanged.

**Traceability:** `FR-A02`, `FR-A03`, `EDGE-A04`, `AC-A03`, `AC-A04`.

### ADR-10: Verification Scope and Route

**Status:** Approved by human review — 27 December 2026

Verification traverses the full global chain in a consistent database snapshot. It checks contiguous positions, previous-hash links, recomputed event hashes, and final chain-head consistency. The assessment route is `GET /audit/verify`. A tampered chain is a verification result (`isValid: false`), not an HTTP server error. The first inconsistency and violation type are reported; an initialized empty chain is valid.

**Traceability:** `FR-A04`, `SEC-A05`, `AC-A02`.

### ADR-17: Initial Audit Event Contract

**Status:** Accepted — Initial project-level assumptions for Scenario A
**Date:** 26 December 2026

The following assumptions define the initial `AuditEvent` domain contract for implementation planning. They are project-level decisions for this assessment and are not represented as stakeholder-confirmed business requirements.

| Field          | Initial decision                                                                                          | Rationale                                                                            |
| -------------- | --------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------ |
| `EventId`      | Required; service-generated unique `Guid`.                                                                | Provides a stable event identifier.                                                  |
| `EventType`    | Required; non-empty string.                                                                               | Identifies the type of recorded event.                                               |
| `ActorId`      | Required; opaque string. System events must use an explicit system principal convention.                  | Ensures every event has an identified actor.                                         |
| `ResourceType` | Optional; must be supplied together with `ResourceId`.                                                    | Supports resource association without requiring it for every event.                  |
| `ResourceId`   | Optional; must be supplied together with `ResourceType`.                                                  | Prevents incomplete resource references.                                             |
| `Payload`      | Optional structured JSON object; hash-profile constraints are recorded in ADR-18.                         | Supports event-specific data while preserving a structured contract.                 |
| `Timestamp`    | Required; service-generated UTC `DateTimeOffset`, truncated to microseconds before Domain event creation. | Provides a consistent service acceptance timestamp compatible with `timestamptz(6)`. |

**Domain invariants**

1. An audit event is immutable after creation.
2. Ordinary application operations must not update or delete persisted audit events.
3. `ResourceType` and `ResourceId` must either both be present or both be absent.
4. Required string fields must not be null, empty, or whitespace.
5. The service-generated timestamp represents the time the service accepts the event, not necessarily the time the underlying business action occurred.

**Hash-chain precision clarification — approved 27 December 2026:** Normalize the service timestamp to UTC and truncate sub-microsecond precision before creating the Domain event. Use that same value for the Domain event, append result, persisted timestamp, and hash input.

**Traceability:** `FR-A01`, `FR-A06`, `SEC-A01`, `SEC-A02`, `SEC-A03`, `NFR-A01`, `AC-A01`.

### ADR-18: Hash Input and Canonicalization

**Status:** Approved technical design and exact version-1 envelope contract — Jcs.Net 0.2.0 selected; six PostgreSQL JSONB round-trip cases executed successfully against the dedicated integration-test database on 28 December 2026
**Proposed:** 26 December 2026
**Approved:** 27 December 2026

The version-1 envelope contract below was explicitly approved by human review on 27 December 2026. Property names are case-sensitive JSON keys:

| Property | JSON type | Representation |
| --- | --- | --- |
| `eventId` | String | Lowercase, hyphenated GUID in `D` format. |
| `eventType` | String | Exact stored Domain string, without case folding or Unicode normalization. |
| `actorId` | String | Exact stored Domain string, without case folding or Unicode normalization. |
| `resourceType` | String or `null` | Exact stored Domain string without case folding or Unicode normalization, or explicit JSON `null`. |
| `resourceId` | String or `null` | Exact stored Domain string without case folding or Unicode normalization, or explicit JSON `null`. |
| `payload` | JSON object or `null` | JSON object canonicalized recursively by JCS as part of the complete envelope, or explicit JSON `null`. |
| `timestamp` | String | UTC, formatted exactly as `yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'`. |
| `previousHash` | String | Lowercase hexadecimal encoding of exactly 32 bytes: 64 characters, no prefix. |
| `canonicalizationVersion` | JSON integer | `1`. |

The envelope includes all seven immutable `AuditEvent` fields shown above, `previousHash`, and `canonicalizationVersion`. It excludes the resulting event hash. RFC 8785 JCS determines property ordering, including UTF-16 code-unit ordering; no separate manual property-sorting algorithm is used. Encode the complete canonical JSON envelope as UTF-8 without a byte-order mark and compute SHA-256 over those bytes.

Store `previous_hash` and `event_hash` as PostgreSQL `bytea`, exactly 32 bytes. The first event's previous hash is a reserved 32-byte all-zero sentinel. Duplicate JSON property names are rejected recursively. Numeric values use RFC 8785's IEEE-754 binary64 profile. The implementation rejects negative zero, non-finite/out-of-range values, and non-zero inputs that underflow to zero as described below; it does not introduce other application-specific numeric restrictions. Canonicalization determines numeric spelling as RFC 8785 requires and does not mutate the stored payload.

**Selected implementation and constraints:**

1. Use `Jcs.Net` version `0.2.0` only from the Infrastructure project. The Infrastructure-owned adapter calls `Jcs.Net.JsonCanonicalizer.CanonicalizeToUtf8(JsonElement)`; Domain remains independent of serialization packages. The adapter passes the original `JsonElement` directly to the library so its strict recursive duplicate-name detection sees duplicate properties, including escaped duplicate spellings. No parse-and-reserialize step or manual property sorting is used.
2. The Infrastructure append path uses the existing ADR-18 hash calculator, which invokes the adapter and rejects negative zero, non-finite/out-of-range binary64 numbers, non-zero values that underflow to zero, U+0000 in JSON property names or string values, and nesting beyond 64 levels. The package supplies RFC 8785 canonicalization and its maximum-depth constraint; these input checks do not alter accepted payload values.
3. PostgreSQL `jsonb` cannot store U+0000, so such property names and string values are rejected by the adapter before persistence. PostgreSQL `jsonb` also accepts duplicate property names but retains only one value; JCS rejects duplicate names, so they are not valid hash-profile inputs and must be rejected before persistence. PostgreSQL `jsonb` uses PostgreSQL `numeric` constraints, while the adapter accepts only finite IEEE-754 binary64 values; JSON values outside the adapter's numeric profile are unsupported even if `jsonb` can store them. AI-017 integrates the existing Infrastructure hash calculator and its JCS adapter into the atomic append flow. This implementation status does not establish PostgreSQL runtime behavior: the append, locking, concurrency, and rollback integration tests have not been run.

   AI-014 adds a six-case integration test that uses this adapter before and after storing JSONB in a temporary table on one connection and transaction. The test requires `AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING` to name exactly `auditlog_integration_test` (case-insensitive), retains the AI-013 development-database guard, and does not run application migrations. The supplied successful execution reported all six cases passing; it is recorded as using `auditlog_integration_test`, as the test's pre-connection gate rejects any other database name. This validates only the representative tested values, not every JSONB value.

**Implementation validation:**

1. The focused JCS unit tests passed (21 passed, 0 failed, 0 skipped); this was not the full unit-test suite. The PostgreSQL round-trip run passed all six cases (0 failed, 0 skipped), covering nested objects and arrays, property ordering, Unicode and escaping, JCS numeric formatting, finite binary64 boundary values, and JSON literals. The solution test command also reported no matching tests in `AuditLog.UnitTests`, as expected for this integration-test filter, and one warning for that unmatched filter. An earlier Copilot attempt failed before database access because the required connection-string environment variable was missing; the later supplied manual VS Code PowerShell execution succeeded.

Chain scope/genesis and transaction coordination are recorded in ADR-05 and ADR-07. Verification semantics and route are recorded in ADR-10. This architecture approval does not mean hashing or any acceptance criterion has been implemented or validated.

**Traceability:** `FR-A04`, `FR-A05`, `FR-A06`, `NFR-A01`, `SEC-A04`, `SEC-A05`, `AC-A02`, `AC-A05`.

### ADR-08: Retry and Idempotency Policy

**Status:** No automatic retries approved; idempotency remains open under ADR-19.

The chain append operation must not automatically retry failed or uncertain transactions. A database commit whose result is uncertain may remain uncertain to the caller. The system does not claim exactly-once or retry-safe behavior.

The idempotency contract, including duplicate-request detection and behavior after uncertain commits, remains deferred under ADR-19.

**Traceability:** `FR-A01`, `NFR-A02`, `INT-X01`, `EDGE-A02`.

### ADR-19: Event Idempotency Is Deferred

**Status:** Deferred — Open decision; no idempotency behavior approved.
**Date:** 26 December 2026

The append operation may encounter client retries when the client does not receive a response after the server has committed an event.

The following decisions remain open:

1. Whether the append API requires a client-provided idempotency key.
2. How duplicate requests are detected.
3. How long idempotency records must be retained.
4. How the service handles retries after an uncertain commit.
5. Whether the original response is returned for duplicate requests.

The implementation must not claim retry-safe or exactly-once behavior until the idempotency contract is defined, implemented, and tested.

**Traceability:** `EDGE-A02`, `FR-A01`, `NFR-A02`, `INT-X01`.

## 2. Implementation Gates

The following decisions must be addressed before implementation of the affected functionality.

| Gate                                   | Decision required before proceeding                                                                                                                                                                   |
| -------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Gate 1 — Append/persistence contracts  | Use ADR-17 as the baseline; implement the approved timestamp normalization and JCS payload-profile checks. Resolve remaining business event/data-policy questions separately.                         |
| Gate 2 — Chain persistence             | Inspect the intended PostgreSQL database and obtain migration/reset approval; evaluate JCS implementation before generating the migration; then implement the approved schema and transaction design. |
| Gate 3 — Query endpoints               | Approve filters, ordering, pagination style, and size limits.                                                                                                                                         |
| Gate 4 — Scenario B implementation     | Approve retention, archival, redaction, and export policies, including integrity behavior.                                                                                                            |
| Gate 5 — Access-control implementation | Approve identity, authorization, and sensitive-data policies.                                                                                                                                         |
| Gate 6 — Scenario C implementation     | Clarify the business requirement and applicable obligations.                                                                                                                                          |
| Gate 7 — Operational acceptance        | Define workload, availability, recovery, migration, backup/restore, health, and monitoring expectations.                                                                                              |

**SRS status and evidence:** `requirements.md` is intentionally unchanged. Its original status wording still identifies FR-A04 verification semantics and SEC-A05 chain scope/genesis as needing clarification/blocking, and AC-A02 as blocked on verification scope/result format. The human-approved architecture decisions resolve those technical choices for this assessment; they do not amend the SRS or establish that any acceptance criterion has been implemented or validated. AC-A05 still depends on JCS implementation/profile validation, while AC-A06 still has no measurable concurrency target.

## 3. Decision Management Guidelines

1. Do not treat recommendations as approved requirements.
2. Record stakeholder decisions before implementing behavior that depends on them.
3. When a decision changes, update the corresponding ADR and the relevant architecture or requirements documentation.
4. Preserve the rationale and alternatives considered so reviewers can understand why a decision was made.
5. Link implemented decisions to relevant requirements, implementation tasks, and test cases.
6. Do not close an ADR merely because code has been written; close it only after the decision has been reviewed and accepted.

## 4. Relationship to Other Documents

| Document                         | Responsibility                                                                                                                          |
| -------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------- |
| `docs/requirements.md`           | Defines assessment scope, requirements, acceptance criteria, and unresolved business questions.                                         |
| `docs/architecture.md`           | Describes the proposed architecture, project boundaries, data model, API proposals, integrity strategy, security, and testing approach. |
| `docs/architecture-decisions.md` | Records architectural decisions, alternatives, trade-offs, implementation gates, and decision status.                                   |
| `docs/ai-usage-log.md`           | Records actual AI-assisted work, human review, changes accepted or rejected, and validation evidence.                                   |
