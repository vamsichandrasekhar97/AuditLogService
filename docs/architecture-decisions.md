# AuditLogService — Architecture Decision Records

| Document detail | Description                                                                         |
| --------------- | ----------------------------------------------------------------------------------- |
| Status          | Proposed decisions; pending approval where indicated                                |
| Parent document | `docs/architecture.md`                                                              |
| Purpose         | Record architectural decisions, alternatives, trade-offs, and unresolved approvals. |
| Scope           | Scenario A, Scenario B, Scenario C, and cross-cutting architecture.                 |

## Decision status definitions

- **Recommendation:** A proposed technical direction, not yet an approved business requirement.
- **Open:** Requires technical or stakeholder clarification.
- **Stakeholder approval required:** Must be approved before the affected contract or behavior is finalized.
- **Business clarification required:** Cannot be finalized until the business requirement is understood.

## 1. Architecture Decision Register

| ID     | Decision                          | Alternatives and trade-offs                                                                                                                     | Status                                                                                                                           |
| ------ | --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| ADR-01 | Layering and dependency direction | Direct cross-project dependencies are simpler initially but increase coupling; inward dependencies preserve isolation and testability.          | Recommendation: Use the dependency rules in `architecture.md`.                                                                   |
| ADR-02 | Event contract                    | Approve the candidate fields, revise them, or define another schema. Additional fields increase context but also privacy and validation burden. | Stakeholder approval required (`FR-A06`).                                                                                        |
| ADR-03 | Payload representation            | `jsonb` is flexible and queryable; rigid fields are more constrained; arbitrary payloads complicate validation and canonicalization.            | Open: Approve payload structure, versioning, and query needs.                                                                    |
| ADR-04 | Timestamp authority               | Caller time may reflect source occurrence but may be inaccurate; service time is controlled but may not represent source time.                  | Stakeholder approval required.                                                                                                   |
| ADR-05 | Chain scope                       | Global chain is simpler to order but contended; partitioned chains reduce contention but require partition and verification rules.              | Stakeholder approval required (`SEC-A05`, `REC-02`).                                                                             |
| ADR-06 | Canonical hash format             | Ad hoc serialization is fragile; a versioned canonical envelope is stable but must be specified and tested.                                     | Recommendation: Version the format; approve before persisted data relies on it (`SEC-A04`, `REC-01`).                            |
| ADR-07 | Chain coordination                | Locking serializes writes; optimistic concurrency may require retries; stronger isolation has different contention costs.                       | Recommendation: Evaluate chain-head locking in one transaction; decide after scope/workload clarification (`NFR-A02`, `REC-03`). |
| ADR-08 | Retry and idempotency             | Blind retries risk duplicates; idempotency changes the request contract; surfacing uncertain outcomes requires caller reconciliation.           | Stakeholder approval required before append contract is finalized.                                                               |
| ADR-09 | Pagination                        | Offset pagination is familiar but may shift during appends; cursor pagination can be stable but adds token and ordering complexity.             | Open: Approve pagination contract (`FR-A03`).                                                                                    |
| ADR-10 | Verification mode                 | Synchronous verification is simpler; long-running verification needs operation lifecycle and state.                                             | Open: Decide scope and response-time expectations.                                                                               |
| ADR-11 | Trusted checkpoints               | Internal chain is simpler but weaker against full database rewrite; external checkpoints add trust and operational dependencies.                | Recommendation: Evaluate only if the threat model requires it (`REC-04`).                                                        |
| ADR-12 | Scenario B policies               | Retention, archive, redaction, and export choices affect integrity, privacy, and recovery.                                                      | Stakeholder approval required before feature behavior is fixed (`FR-B01–FR-B05`).                                                |
| ADR-13 | Identity and authorization        | Identity provider and permissions vary; selecting roles without requirements invents policy.                                                    | Stakeholder approval required (`SCP-05`, `SEC-X01`).                                                                             |
| ADR-14 | Migration operations              | Startup migrations are convenient but blur deployment privilege and failure behavior; controlled deployment migrations add operational steps.   | Recommendation: Use an explicit reviewed process; operations ownership remains open (`OPS-R04`).                                 |
| ADR-15 | Operational objectives            | No workload, availability, latency, backup, or recovery targets are specified.                                                                  | Stakeholder/operations decision required (`NFR-A03`, `NFR-B01`, `OPS-R05`).                                                      |
| ADR-16 | Scenario C                        | Access recording, reporting, scoped regulator queries, or a combination are possible interpretations.                                           | Business clarification required (`BR-C02`, `ALT-C01–ALT-C04`).                                                                   |

## 2. Implementation Gates

The following decisions must be addressed before implementation of the affected functionality.

| Gate                                   | Decision required before proceeding                                                                      |
| -------------------------------------- | -------------------------------------------------------------------------------------------------------- |
| Gate 1 — Append/persistence contracts  | Approve event fields, timestamp rules, payload constraints, and duplicate/retry semantics.               |
| Gate 2 — Chain persistence             | Approve chain scope, canonical hash envelope, initialization, ordering, and verification semantics.      |
| Gate 3 — Query endpoints               | Approve filters, ordering, pagination style, and size limits.                                            |
| Gate 4 — Scenario B implementation     | Approve retention, archival, redaction, and export policies, including integrity behavior.               |
| Gate 5 — Access-control implementation | Approve identity, authorization, and sensitive-data policies.                                            |
| Gate 6 — Scenario C implementation     | Clarify the business requirement and applicable obligations.                                             |
| Gate 7 — Operational acceptance        | Define workload, availability, recovery, migration, backup/restore, health, and monitoring expectations. |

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
