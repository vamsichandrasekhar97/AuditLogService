# Software Requirements Specification: AuditLogService

| Document detail | Description                                                                                                                                                                                            |
| --------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Status          | Revised draft for review                                                                                                                                                                               |
| Purpose         | Record confirmed assessment requirements, identify engineering constraints, and make unresolved business decisions visible. This draft does not authorize implementation of unresolved policy choices. |

## Source Register

Each requirement below identifies its source. Source references mean:

| Source ID    | Source description                                                                                                                                                                                   |
| ------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [SRC-A]      | Assessment brief: The user-provided project context and Scenarios A, B, and C, including the stated technology stack.                                                                                |
| [SRC-G]      | Repository engineering guidance: `.github/copilot-instructions.md`.                                                                                                                                  |
| [SRC-R]      | This review request: The user’s request to add traceability, a candidate event schema, a hash-chain threat-model discussion, operational-readiness considerations, and testable acceptance criteria. |
| [SRC-README] | Repository status: README.md, which says requirements analysis and implementation are pending.                                                                                                       |

A source reference records why a requirement or consideration appears here. It does not make an item a confirmed business requirement if the item is marked as a recommendation or needing clarification.

## Requirement Status

| Status              | Description                                                                              |
| ------------------- | ---------------------------------------------------------------------------------------- |
| Confirmed           | Explicitly present in the assessment brief or repository engineering guidance.           |
| Needs clarification | The capability is in scope, but required business behavior or limits are not defined.    |
| Blocking            | A decision is needed before implementation or final acceptance of the affected behavior. |
| Recommendation      | An architectural or operational suggestion, not an approved requirement.                 |

## Traceability Approach

Each requirement has an identifier, a scenario or cross-cutting classification, and a source. Once stakeholders approve the unresolved decisions, requirements should be decomposed into implementation work items and linked tests:

| Step | Activity                                                                                                                                     |
| ---- | -------------------------------------------------------------------------------------------------------------------------------------------- |
| 1    | Assign work-item IDs to the approved requirement and its implementation tasks.                                                               |
| 2    | Assign test-case IDs to acceptance criteria, with unit, integration, or operational test type as applicable.                                 |
| 3    | Record the links in a traceability matrix: requirement → task(s) → acceptance criterion(s) → test case(s).                                   |
| 4    | Keep a requirement without a task or test visibly unimplemented or unverified; do not mark it complete based on a related but indirect test. |

The “Future task/test mapping” column below describes the expected mapping target, not a claim that tasks or tests already exist. Task and test IDs remain TBD until implementation planning.

---

## 1. Project Overview and Objectives

AuditLogService is an individual AI-assisted engineering assessment using C#, .NET 10, ASP.NET Core Web API, PostgreSQL, Entity Framework Core, SHA-256, and xUnit. Source: [SRC-A], [SRC-G]

The assessment objectives are:

| No. | Objective                                                                                                                         | Source  |
| --- | --------------------------------------------------------------------------------------------------------------------------------- | ------- |
| 1   | Provide append-only audit logging, querying, pagination, and hash-chain verification.                                             | [SRC-A] |
| 2   | Address configurable retention, archival, structured redaction, and bulk export while preserving audit integrity.                 | [SRC-A] |
| 3   | Clarify the business requirement concerning regulators auditing access to client account data before proposing an implementation. | [SRC-A] |

The repository describes requirements analysis and implementation as pending. Source: [SRC-README] No detailed operational targets or Scenario C policy have been established in the inspected project context.

## 2. Scope and Out-of-Scope Items

| ID     | Status              | Scope                                                                                                                                       | Source           | Future task/test mapping                                                                                    |
| ------ | ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- | ---------------- | ----------------------------------------------------------------------------------------------------------- |
| SCP-01 | Confirmed           | Scenario A: core append-only audit logging, querying, pagination, and hash-chain verification.                                              | [SRC-A]          | Decompose into event-write, query, pagination, and verification tasks; link to Scenario A acceptance tests. |
| SCP-02 | Confirmed           | Scenario B: configurable retention, archival, structured redaction, and bulk export while preserving audit integrity.                       | [SRC-A]          | Decompose after policy decisions; link each approved operation to behavior and integrity tests.             |
| SCP-03 | Confirmed           | Scenario C: clarify the regulatory business requirement concerning audit of access to client account data.                                  | [SRC-A]          | Stakeholder decision record first; derive implementation and tests only after clarification.                |
| SCP-04 | Needs clarification | No particular regulator access model, report format, retention duration, jurisdiction, or compliance obligation is established by this SRS. | [SRC-A]          | Track each clarification as a decision; no implementation task until decided.                               |
| SCP-05 | Needs clarification | No deployment topology, identity provider, monitoring platform, or external archival service is established.                                | [SRC-A], [SRC-G] | Resolve in design/operations decisions if needed; do not infer a product requirement.                       |
| SCP-06 | Confirmed           | No capabilities beyond the stated assessment scenarios are included without stakeholder approval.                                           | [SRC-A], [SRC-R] | Scope review for proposed work; tests are not applicable until scope is approved.                           |

## 3. Scenario A — Core Audit Logging

### Functional Requirements

| ID     | Status                                               | Requirement                                                                                                               | Source           | Future task/test mapping                                                                            |
| ------ | ---------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------- | ---------------- | --------------------------------------------------------------------------------------------------- |
| FR-A01 | Confirmed; contract needs clarification              | The service shall support appending audit events to an audit log.                                                         | [SRC-A]          | Event-write task; integration test for persisted and retrievable event under the approved contract. |
| FR-A02 | Confirmed; query behavior needs clarification        | The service shall support querying audit events.                                                                          | [SRC-A]          | Query task; tests for approved filters, ordering, and validation rules.                             |
| FR-A03 | Confirmed; pagination model needs clarification      | The service shall support paginated query results.                                                                        | [SRC-A]          | Pagination task; tests for approved page contract, ordering, and boundary cases.                    |
| FR-A04 | Confirmed; verification semantics need clarification | The service shall support hash-chain verification of audit records.                                                       | [SRC-A], [SRC-G] | Verification task; tests for valid and deliberately altered chains within approved scope.           |
| FR-A05 | Confirmed; hash input needs definition               | Hash generation shall use SHA-256.                                                                                        | [SRC-A], [SRC-G] | Hashing task; deterministic-hash tests against the approved canonical input definition.             |
| FR-A06 | Needs clarification; blocking                        | The event contract shall define required fields, accepted values, and validation rules before that contract is finalized. | [SRC-A], [SRC-R] | Contract decision followed by validation task and tests for valid and invalid inputs.               |

### Candidate Audit Event Contract — Proposed, Pending Approval

The following is a candidate schema, not a confirmed business requirement. Field names and meanings are proposed because the review request asks for a candidate contract. Source: [SRC-R]

| Proposed field  | Candidate purpose                                        | Decisions required before approval                                                                                             |
| --------------- | -------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------ |
| `event_id`      | Identify an individual audit event.                      | Identifier format, uniqueness scope, and whether it is generated by the service or supplied by a caller.                       |
| `event_type`    | Describe the kind of event recorded.                     | Vocabulary, extensibility, case/format rules, and whether unknown types are accepted.                                          |
| `actor_id`      | Identify the person or system associated with the event. | Actor identity source, representation, treatment of anonymous/system actors, and privacy constraints.                          |
| `resource_type` | Identify the category of affected resource.              | Vocabulary and whether resource types are standardized or caller-defined.                                                      |
| `resource_id`   | Identify the affected resource.                          | Format, whether it may contain sensitive information, and tenant or namespace semantics if applicable.                         |
| `payload`       | Carry event-specific structured details.                 | Permitted shape, size limits, schema/versioning, prohibited data, and redaction rules.                                         |
| `timestamp`     | Record the event’s time.                                 | Whether caller-supplied, service-assigned, or both; accepted precision; time-zone/UTC representation; and clock-skew handling. |

**Candidate-contract considerations, not requirements:**

| No. | Consideration                                                                                                                                                           |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Validate required fields, lengths, formats, and payload structure after the business contract is approved.                                                              |
| 2   | Establish whether unknown event types and payload fields are rejected, accepted, or retained under a versioning policy.                                                 |
| 3   | Minimize payload contents and prohibit or redact sensitive data according to a stakeholder-approved classification policy.                                              |
| 4   | Do not assume a timestamp is trustworthy merely because it is present. If both client and service time are needed, that must be approved and represented unambiguously. |
| 5   | Define canonical field ordering, encoding, null representation, and timestamp serialization before using the event representation as hash input.                        |

### Non-Functional Requirements

| ID      | Status                                                   | Requirement                                                                                          | Source           | Future task/test mapping                                                                   |
| ------- | -------------------------------------------------------- | ---------------------------------------------------------------------------------------------------- | ---------------- | ------------------------------------------------------------------------------------------ |
| NFR-A01 | Confirmed                                                | Hash generation shall be deterministic for the same canonical event data and chain state.            | [SRC-G], [SRC-R] | Hashing task; repeatability tests using approved canonicalization rules.                   |
| NFR-A02 | Confirmed concern; behavior needs clarification          | Concurrent audit writes shall be considered so they do not silently lose or corrupt chain integrity. | [SRC-G]          | Concurrency design/task; integration tests for approved concurrent-write outcomes.         |
| NFR-A03 | Needs clarification; blocking for operational acceptance | Write/query volumes, event-size limits, latency, availability, and recovery targets are unspecified. | [SRC-A], [SRC-R] | Stakeholder/operations decisions; workload and operational tests only after targets exist. |

### Security and Integrity Requirements

| ID      | Status                                                            | Requirement                                                                                             | Source           | Future task/test mapping                                                                                            |
| ------- | ----------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------- | ---------------- | ------------------------------------------------------------------------------------------------------------------- |
| SEC-A01 | Confirmed; threat boundary needs clarification                    | Supported service behavior shall be append-only.                                                        | [SRC-A], [SRC-G] | Write-path and authorization design tasks; tests that supported operations do not update or delete existing events. |
| SEC-A02 | Confirmed engineering constraint                                  | External input shall be validated.                                                                      | [SRC-G]          | Validation task; tests derived from the approved event and query contracts.                                         |
| SEC-A03 | Confirmed engineering constraint; policy needs clarification      | Sensitive information shall be protected.                                                               | [SRC-G]          | Data-protection task; tests based on approved data classification, access, and redaction policies.                  |
| SEC-A04 | Required to meet deterministic hashing; details pending           | Hash input encoding and canonicalization shall be defined sufficiently to produce deterministic hashes. | [SRC-G], [SRC-R] | Canonicalization task; tests for equivalent approved inputs and relevant encoding edge cases.                       |
| SEC-A05 | Needs clarification; blocking for complete verification semantics | Chain scope, initial-chain behavior, and any trusted reference used for verification shall be defined.  | [SRC-A], [SRC-R] | Decision and verification tasks; tests for approved chain boundaries and initial state.                             |

### Hash-Chain Threat Model

| Area                                   | Description                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| -------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Application-level append-only behavior | Application-level append-only behavior means the service exposes supported operations that append records and does not provide ordinary application operations to edit or delete existing records. This is a service behavior, not proof that data cannot be altered outside the service.                                                                                                                                                               |
| Privileged database modification       | Privileged database modification is a different threat. A user with sufficient database privileges may be able to modify, remove, reorder, or replace records. If that user can also recompute subsequent hashes, an internally consistent chain may be recreated. A hash chain alone does not establish who created the records, guarantee that every real-world event was recorded, provide confidentiality, or prevent deletion of the entire chain. |
| SHA-256 limitations                    | SHA-256 provides a digest for supplied input; it does not by itself provide authenticity, authorization, non-repudiation, trusted timestamps, or protection against a party that can rewrite both data and hashes. Hashing low-entropy or guessable sensitive values may also permit guessing attacks.                                                                                                                                                  |
| Canonicalization and concurrency       | Canonicalization and concurrency behavior remain important: different encodings can produce different hashes, and conflicting chain advancement can compromise the intended order.                                                                                                                                                                                                                                                                      |

**Recommendation, not an assumed requirement:** Consider storing periodic chain checkpoints in a separately controlled or externally trusted location if the approved threat model requires detection of privileged database rewriting. No external anchoring, checkpoint frequency, or trust service is required by this SRS. Source: [SRC-R]

### Edge Cases

| ID       | Status              | Case and unresolved behavior                                                                                                                                      | Source           |
| -------- | ------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------- |
| EDGE-A01 | Needs clarification | Concurrent writes may contend for the same prior chain state; ordering, conflict handling, and response behavior need definition.                                 | [SRC-G], [SRC-R] |
| EDGE-A02 | Needs clarification | A timeout may leave a caller uncertain whether a write committed; retry and duplicate-submission behavior need definition.                                        | [SRC-R]          |
| EDGE-A03 | Needs clarification | Verification may encounter missing, altered, duplicated, reordered, or malformed records; failure reporting needs definition.                                     | [SRC-A], [SRC-R] |
| EDGE-A04 | Needs clarification | Queries may contain invalid filters, return no results, meet timestamp boundaries, or include equal timestamps; validation and ordering behavior need definition. | [SRC-A], [SRC-R] |
| EDGE-A05 | Needs clarification | Partial-range verification and verification of large logs need defined scope and limits.                                                                          | [SRC-A], [SRC-R] |

### Acceptance Criteria

| ID     | Testable criterion                                                                                                                                                        | Status/blocker                                                                                         | Source           |
| ------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------ | ---------------- |
| AC-A01 | Given an event valid under the approved contract, an append operation results in an event retrievable under the approved query contract.                                  | Testable once FR-A06 and query semantics are approved.                                                 | [SRC-A], [SRC-R] |
| AC-A02 | Given an unchanged valid chain within the approved verification scope, verification reports success; given a controlled alteration within that scope, it reports failure. | Scope and result format are blocking decisions under SEC-A05.                                          | [SRC-A], [SRC-R] |
| AC-A03 | A paginated query returns no more records than the approved requested page size.                                                                                          | Page-size validity and pagination contract are blocking decisions under FR-A03.                        | [SRC-A], [SRC-R] |
| AC-A04 | Against an unchanged dataset, traversing all pages under the approved pagination contract returns each matching record once.                                              | Ordering and pagination semantics are blocking decisions under FR-A03.                                 | [SRC-A], [SRC-R] |
| AC-A05 | Repeated hash generation for identical approved canonical input and chain state produces identical output.                                                                | Canonicalization rules are blocking under SEC-A04.                                                     | [SRC-G], [SRC-R] |
| AC-A06 | Concurrent writes produce the stakeholder-approved ordering and integrity outcome without silent loss or chain corruption.                                                | The expected outcome and any measurable concurrency target are not yet defined; acceptance is blocked. | [SRC-G], [SRC-R] |

## 4. Scenario B — Retention, Archival, Redaction and Export

### Functional Requirements

| ID     | Status                                             | Requirement                                                                         | Source  | Future task/test mapping                                                        |
| ------ | -------------------------------------------------- | ----------------------------------------------------------------------------------- | ------- | ------------------------------------------------------------------------------- |
| FR-B01 | Confirmed capability; policy needs clarification   | The service shall support configurable retention.                                   | [SRC-A] | Policy decision followed by retention task and tests for approved policy cases. |
| FR-B02 | Confirmed capability; meaning needs clarification  | The service shall support archival.                                                 | [SRC-A] | Archival decision followed by task and retrieval/integrity tests.               |
| FR-B03 | Confirmed capability; behavior needs clarification | The service shall support structured redaction.                                     | [SRC-A] | Redaction policy decision followed by task and field/integrity tests.           |
| FR-B04 | Confirmed capability; contract needs clarification | The service shall support bulk export.                                              | [SRC-A] | Export contract decision followed by task and scope/content tests.              |
| FR-B05 | Confirmed                                          | Retention, archival, redaction, and export behavior shall preserve audit integrity. | [SRC-A] | Integrity semantics decision followed by operation-specific verification tests. |

### Non-Functional Requirements

| ID      | Status              | Requirement                                                                                                      | Source           | Future task/test mapping                                                             |
| ------- | ------------------- | ---------------------------------------------------------------------------------------------------------------- | ---------------- | ------------------------------------------------------------------------------------ |
| NFR-B01 | Needs clarification | Archive durability and retrieval time, export throughput and size limits, and processing limits are unspecified. | [SRC-A], [SRC-R] | Operations decisions; tests only after measurable targets are approved.              |
| NFR-B02 | Needs clarification | Recovery and reconciliation behavior for interrupted or partially completed operations is unspecified.           | [SRC-R]          | Failure-recovery task; fault-injection or recovery tests based on approved behavior. |
| NFR-B03 | Needs clarification | Monitoring and operational auditability expectations for these operations are unspecified.                       | [SRC-G], [SRC-R] | Operations design and monitoring tests after approval.                               |

### Security and Integrity Requirements

| ID      | Status                        | Requirement                                                                                                    | Source           | Future task/test mapping                                                                  |
| ------- | ----------------------------- | -------------------------------------------------------------------------------------------------------------- | ---------------- | ----------------------------------------------------------------------------------------- |
| SEC-B01 | Needs clarification; blocking | Redaction behavior shall be consistent with the approved meaning of append-only and preserved audit integrity. | [SRC-A], [SRC-R] | Policy decision first; redaction and verification tests after approval.                   |
| SEC-B02 | Needs clarification           | Export access and delivery shall protect sensitive data included in an export.                                 | [SRC-G], [SRC-A] | Authorization and data-protection decisions followed by access and content tests.         |
| SEC-B03 | Needs clarification           | Archived records shall retain the integrity evidence required by the approved verification policy.             | [SRC-A], [SRC-R] | Archive/verification tasks; tests after archival and verification contracts are approved. |
| SEC-B04 | Needs clarification           | Retention, legal holds, and other restrictions shall follow stakeholder-approved policy.                       | [SRC-A], [SRC-R] | Policy decision followed by precedence and exception tests.                               |

### Edge Cases

| ID       | Status              | Case and unresolved behavior                                                                                                | Source           |
| -------- | ------------------- | --------------------------------------------------------------------------------------------------------------------------- | ---------------- |
| EDGE-B01 | Needs clarification | Retention may conflict with a legal hold or another policy; precedence is undefined.                                        | [SRC-A], [SRC-R] |
| EDGE-B02 | Needs clarification | Archival may fail partway and leave incomplete or duplicated results; completion and reconciliation behavior is undefined.  | [SRC-R]          |
| EDGE-B03 | Needs clarification | Redaction may overlap with a query, export, or verification operation; each operation’s data view is undefined.             | [SRC-R]          |
| EDGE-B04 | Needs clarification | Retention or archival may run during writes or verification; consistency and coordination requirements are undefined.       | [SRC-G], [SRC-R] |
| EDGE-B05 | Needs clarification | An export may be interrupted, retried, or requested more than once; resumption and duplicate-request behavior is undefined. | [SRC-R]          |
| EDGE-B06 | Needs clarification | A policy change may affect records already selected for processing; effective-date and in-progress behavior is undefined.   | [SRC-R]          |

### Acceptance Criteria

| ID     | Testable criterion                                                                                                                                         | Status/blocker                                                        | Source           |
| ------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------- | ---------------- |
| AC-B01 | Given an approved retention policy and a record that meets its stated conditions, the service applies the policy’s specified outcome.                      | Policy, outcome, and exceptions must be approved.                     | [SRC-A], [SRC-R] |
| AC-B02 | Given an approved archival policy, archived records can be identified and handled according to the approved retrieval and verification rules.              | Archival and retrieval semantics must be approved.                    | [SRC-A], [SRC-R] |
| AC-B03 | Given an approved redaction request and field policy, the service applies the specified redaction and produces the approved integrity-verification result. | Authority, representation, and integrity semantics must be approved.  | [SRC-A], [SRC-R] |
| AC-B04 | Given an approved export request, the export contains exactly the records and fields authorized by the approved request contract.                          | Scope, authorization, format, and consistency rules must be approved. | [SRC-A], [SRC-R] |
| AC-B05 | Tests demonstrate the approved throughput, retrieval, export-size, and recovery targets.                                                                   | Targets are unspecified; measurable acceptance is blocked.            | [SRC-A], [SRC-R] |

## 5. Scenario C — Regulatory Compliance

### Confirmed Business Requirement

| ID     | Status                     | Description                                                                                                                                            | Source  |
| ------ | -------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ | ------- |
| BR-C01 | Confirmed, narrowly scoped | The assessment includes a compliance scenario concerning regulators auditing access to client account data.                                            | [SRC-A] |
| BR-C02 | Clarification required     | The business meaning, required capabilities, and applicable compliance obligations have not been established. No implementation behavior is confirmed. | [SRC-A] |

### Ambiguities

The following points are unresolved, not implied requirements:

| No. | Ambiguity                                                                                                      |
| --- | -------------------------------------------------------------------------------------------------------------- |
| 1   | Which actions count as access: viewing, searching, exporting, modifying, failed attempts, or automated access? |
| 2   | Which client data and account types are covered?                                                               |
| 3   | Which people and systems must be represented as actors?                                                        |
| 4   | Does “auditing” mean recording access, providing regulator queries, generating reports, or a combination?      |
| 5   | What authorization, approval, and oversight govern regulator requests?                                         |
| 6   | Which jurisdictions, retention rules, privacy restrictions, or legal holds apply?                              |
| 7   | What evidence, completeness guarantees, and verification results must be provided?                             |
| 8   | Must requests be associated with an investigation or case?                                                     |

### Questions Requiring Stakeholder Clarification

| ID    | Question                                                                                               | Source           |
| ----- | ------------------------------------------------------------------------------------------------------ | ---------------- |
| Q-C01 | Which specific events constitute access to client account data?                                        | [SRC-A]          |
| Q-C02 | Which data, account types, actors, and systems are in scope?                                           | [SRC-A]          |
| Q-C03 | What information must each record contain, and what information must it exclude or mask?               | [SRC-A], [SRC-G] |
| Q-C04 | What capabilities does a regulator need: reports, scoped queries, direct access, or another mechanism? | [SRC-A]          |
| Q-C05 | Who may authorize and fulfill regulator requests, and what approval process applies?                   | [SRC-A]          |
| Q-C06 | What query criteria, output format, response deadline, and investigation context are required?         | [SRC-A]          |
| Q-C07 | Which jurisdictional obligations, retention periods, and privacy constraints apply?                    | [SRC-A]          |
| Q-C08 | What proof of record completeness and integrity is required?                                           | [SRC-A]          |
| Q-C09 | How should missing, delayed, disputed, or corrected access records be handled?                         | [SRC-A]          |
| Q-C10 | Are there restrictions on notifying clients or staff about regulatory access?                          | [SRC-A]          |

### Possible Interpretations — Alternatives, Not Requirements

These interpretations are included to expose ambiguity. None is selected or confirmed.

| ID      | Possible interpretation                                                                                                            | Source           |
| ------- | ---------------------------------------------------------------------------------------------------------------------------------- | ---------------- |
| ALT-C01 | Access-event recording: The primary need may be to record each in-scope access event for later review.                             | [SRC-A], [SRC-R] |
| ALT-C02 | Regulatory reporting: The primary need may be to generate reports for authorized regulatory requests.                              | [SRC-A], [SRC-R] |
| ALT-C03 | Scoped regulator queries: The primary need may be to permit an authorized regulator or intermediary to query a restricted dataset. | [SRC-A], [SRC-R] |
| ALT-C04 | Combined capability: The need may include event recording plus reports or queries.                                                 | [SRC-A], [SRC-R] |

### Acceptance Criteria That Cannot Yet Be Finalized

| ID     | Criterion blocked by missing decision                                                                                                                        | Source  |
| ------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------- |
| AC-C01 | Acceptance for recording cannot be defined until in-scope access events, required fields, and completeness expectations are specified.                       | [SRC-A] |
| AC-C02 | Acceptance for regulator reports or queries cannot be defined until access model, authorization, scope, output, and response-time requirements are approved. | [SRC-A] |
| AC-C03 | Acceptance for retention, privacy, and integrity cannot be defined until applicable obligations and stakeholder-approved policies are identified.            | [SRC-A] |

Implementation status: Scenario C is blocked pending stakeholder clarification. The alternatives above must not be used as authorization to build a particular capability.

## 6. Cross-Cutting Requirements and Operational Readiness

### Cross-Cutting Engineering Constraints

| ID      | Status    | Requirement                                                                               | Source           | Future task/test mapping                                                                                         |
| ------- | --------- | ----------------------------------------------------------------------------------------- | ---------------- | ---------------------------------------------------------------------------------------------------------------- |
| NFR-X01 | Confirmed | The solution shall use the project’s specified technology stack and layered architecture. | [SRC-A], [SRC-G] | Project-structure and dependency tasks; build/architecture validation as appropriate.                            |
| NFR-X02 | Confirmed | I/O shall use asynchronous programming.                                                   | [SRC-G]          | I/O implementation tasks; code review and relevant integration tests.                                            |
| NFR-X03 | Confirmed | Structured logging shall be used.                                                         | [SRC-G]          | Logging task; tests or inspection that verify required structured fields after logging requirements are defined. |
| NFR-X04 | Confirmed | Meaningful unit and integration tests shall be provided for implemented behavior.         | [SRC-G]          | Each implementation task links to its unit/integration test cases and acceptance criteria.                       |
| SEC-X01 | Confirmed | External input shall be validated and sensitive information protected.                    | [SRC-G]          | Validation/data-protection tasks; tests based on approved contracts and policies.                                |
| INT-X01 | Confirmed | PostgreSQL transactions shall be used where atomicity is required.                        | [SRC-G]          | Transaction-boundary design and implementation tasks; integration tests for approved atomic operations.          |

### Operational Readiness Considerations

The following are readiness considerations requested for this review. They are not additional confirmed product requirements. No numerical target is implied.

| ID      | Status                                | Consideration                                                                                                                                                                                                         | Source           | Future task/test mapping                                                                                |
| ------- | ------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------- | ------------------------------------------------------------------------------------------------------- |
| OPS-R01 | Recommendation                        | Define health checks that distinguish process health from dependency/readiness health, including database availability where appropriate.                                                                             | [SRC-R]          | If approved, operations task and health-check tests; required semantics remain TBD.                     |
| OPS-R02 | Confirmed constraint plus open detail | Use structured logging; define fields, redaction, correlation, retention, and access rules without logging sensitive payloads by default.                                                                             | [SRC-G], [SRC-R] | Logging policy/task and tests after log content and privacy rules are approved.                         |
| OPS-R03 | Recommendation                        | Consider metrics for write/query activity, verification outcomes, operation failures, and dependency health. Define names, cardinality, access, and alert thresholds before treating them as acceptance requirements. | [SRC-R]          | If approved, observability task and metric/alert validation; no targets specified here.                 |
| OPS-R04 | Recommendation                        | Define how database migrations are created, reviewed, applied, and recovered across environments.                                                                                                                     | [SRC-R]          | If approved, migration process task and migration/upgrade tests.                                        |
| OPS-R05 | Open operational decision             | Define backup and restore policy, responsibility, recovery objectives, and how restored audit data is integrity-checked.                                                                                              | [SRC-R]          | Blocking for operational recovery acceptance; restore and verification exercises after policy approval. |
| OPS-R06 | Recommendation                        | Define failure behavior and recovery for database unavailability, interrupted writes, and interrupted retention/archive/export operations. Avoid silently reporting success for incomplete work.                      | [SRC-G], [SRC-R] | Failure-handling tasks and fault/recovery tests based on approved outcomes.                             |
| OPS-R07 | Open operational decision             | Define monitoring ownership, alerting conditions, escalation, and response expectations.                                                                                                                              | [SRC-R]          | Operations decision followed by monitoring/alert validation; no availability targets implied.           |

### Cross-Cutting Acceptance Criteria

| ID     | Acceptance criterion                                                                                                                                                        | Source / Testability                                                                                     |
| ------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- |
| AC-X01 | Build and test results shall be recorded for implemented changes; test coverage shall correspond to approved requirements and acceptance criteria.                          | Source: [SRC-G]. Testability: Verify through the project’s build/test evidence and traceability records. |
| AC-X02 | Operational acceptance for health checks, metrics, migrations, backup/restore, and monitoring cannot be finalized until their required behavior and ownership are approved. | Source: [SRC-R]                                                                                          |

## 7. Assumptions and Technical Recommendations

### Assumptions

No unconfirmed business assumption is adopted as a requirement in this SRS. In particular, this document does not assume:

| No. | Item not assumed                                             |
| --- | ------------------------------------------------------------ |
| 1   | An event schema or required payload fields.                  |
| 2   | A global or per-tenant hash chain.                           |
| 3   | Retention periods, legal-hold policy, or deletion behavior.  |
| 4   | Authorization roles or direct regulator access.              |
| 5   | Performance, availability, recovery, or export-size targets. |
| 6   | External checkpointing or anchoring.                         |

### Recommendations — Not Requirements

| ID     | Recommendation                                                                                                                                                                                                                                  | Source           |
| ------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------- |
| REC-01 | Define a canonical, versioned event representation before hashing, so serialization changes do not silently change hash results.                                                                                                                | [SRC-G], [SRC-R] |
| REC-02 | Explicitly choose chain scope; global and per-tenant chains have different isolation and concurrency characteristics.                                                                                                                           | [SRC-G], [SRC-R] |
| REC-03 | Specify how concurrent writers coordinate chain advancement and how transaction failures and retries are reported.                                                                                                                              | [SRC-G], [SRC-R] |
| REC-04 | If the threat model includes privileged database modification, evaluate a separately controlled trusted checkpoint or external anchoring mechanism. This is optional pending approval and does not alone solve completeness or confidentiality. | [SRC-R]          |
| REC-05 | Resolve the relationship between redaction, append-only behavior, and verification before selecting a technical redaction approach.                                                                                                             | [SRC-A], [SRC-R] |
| REC-06 | Define whether exports are point-in-time consistent and how interrupted exports are resumed or reconciled.                                                                                                                                      | [SRC-R]          |
| REC-07 | Minimize event and export contents to the approved business purpose and data-protection policy.                                                                                                                                                 | [SRC-G], [SRC-R] |
| REC-08 | Establish and test database migration and backup/restore procedures before relying on them operationally.                                                                                                                                       | [SRC-R]          |

## 8. Open Questions and Decisions Pending

| Decision                                                                                                      | Affected requirements                                      | Status                                         |
| ------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------- | ---------------------------------------------- |
| Event fields, validation, timestamp source, and sensitive-data classification                                 | FR-A01, FR-A06, SEC-A02, SEC-A03, candidate event contract | Blocking                                       |
| Chain boundary, canonical hash input, genesis behavior, verification scope, and trusted reference             | FR-A04, FR-A05, NFR-A01, SEC-A04, SEC-A05                  | Blocking                                       |
| Concurrent-write ordering, duplicate submission, and transaction failure behavior                             | NFR-A02, EDGE-A01, EDGE-A02, AC-A06                        | Blocking                                       |
| Query filters, ordering, pagination style, and size limits                                                    | FR-A02, FR-A03, EDGE-A04, AC-A03, AC-A04                   | Blocking                                       |
| Retention duration, scope, outcome, exceptions, and legal-hold precedence                                     | FR-B01, SEC-B04, EDGE-B01, AC-B01                          | Blocking                                       |
| Meaning of archival, retrieval behavior, and integrity evidence                                               | FR-B02, SEC-B03, EDGE-B02, AC-B02                          | Blocking                                       |
| Redactable fields, authority, reversibility, and integrity semantics                                          | FR-B03, SEC-B01, EDGE-B03, AC-B03                          | Blocking                                       |
| Export scope, format, authorization, delivery, consistency, and limits                                        | FR-B04, SEC-B02, EDGE-B05, AC-B04                          | Blocking                                       |
| Scenario C event scope, regulator capabilities, authorization, jurisdiction, retention, privacy, and evidence | BR-C02, Q-C01–Q-C10, AC-C01–AC-C03                         | Blocking                                       |
| Workload and measurable performance/availability/recovery targets                                             | NFR-A03, NFR-B01, AC-B05, OPS-R05                          | Blocking for measurable operational acceptance |
| Health-check, metric, migration, backup/restore, failure-recovery, and monitoring expectations and ownership  | OPS-R01–OPS-R07, AC-X02                                    | Open operational decisions                     |

No implementation should treat these unresolved decisions or recommendations as approved business requirements.

## 9. Implementation Evidence Snapshot — 28 December 2026

This supplemental snapshot records current implementation evidence without changing the original requirement statuses or acceptance criteria. Partial implementation and focused tests do not establish stakeholder acceptance or complete a scenario.

| Area | Current evidence | Status and remaining boundary |
| --- | --- | --- |
| Scenario A persistence and chain | The additive chain migration was reported applied only to `auditlog_integration_test`; migration history/schema and the position-0 zero-hash genesis head were verified. The reported PostgreSQL integration project run was 60 passed, 0 failed, 0 skipped; the focused verifier run was 3 passed, 0 failed, 0 skipped, including restored event/head tampering. | Implemented and exercised for the tested disposable database and cases. This does not establish all environments, operational acceptance, or all Scenario A contract decisions. |
| Scenario B retention | An optional duration representation and a pure evaluator report whether an explicit duration has elapsed relative to the event timestamp and supplied evaluation time. Seven focused evaluator tests passed, including unset/negative durations and time boundaries. | Partial, non-destructive engineering proposal only. No default, approved time basis, policy binding, eligibility scope/holds, scheduling, archival, deletion, or execution. |
| Scenario B redaction and export | A recursive payload projection and asynchronous stream over existing query pages are implemented; prior focused tests cover event/chain evidence and preservation of stored source payload and original hashes. | Partial scaffolding only. No approved field policy, durable archive/retrieval, HTTP export/delivery, authorization, point-in-time snapshot, or independently verifiable filtered-chain claim. |
| Scenario C recording | A recording endpoint reuses the append path. The request names the caller value `assertedActorId`; the event payload records `actorIdentitySource: caller-supplied`. Two focused use-case unit tests and five controller/API tests passed, including wire-field naming and validation. | Partial provisional recording only. The endpoint does not authenticate actors or instrument real access points, and no completeness guarantee, regulator authorization/reporting, or compliance claim exists. Client ID and activity category remain payload-only filters. |

The retention timestamp basis and Scenario C recording shape remain engineering proposals pending stakeholder review. The earlier full-suite run's nine failures were associated with the then-missing `audit_chain_head` schema and enforced `AUDITLOG_TEST_CONNECTION_STRING` gate; later reported PostgreSQL integration results apply to the dedicated disposable database only. Do not treat any of these results as proof that the entire assessment or all acceptance criteria passed.
