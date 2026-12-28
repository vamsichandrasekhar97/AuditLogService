# Stakeholder Clarifications — Scenarios B and C

## Purpose and status

This document consolidates decisions needed before finalizing unresolved Scenario B and Scenario C behavior. The confirmed statements below summarize the current SRS; questions and options are not approved requirements. Some provisional engineering scaffolding may exist, but it does not constitute stakeholder approval. Answers should be recorded against the existing requirement and acceptance-criterion identifiers in [requirements.md](./requirements.md). The architecture and ADRs remain the technical baseline, not a substitute for stakeholder decisions.

No regulatory obligation, retention period, deletion rule, authorization model, or business policy is inferred here.

## Scenario B — Retention, archival, structured redaction, and bulk export

### Confirmed requirements

- **FR-B01–FR-B04:** The service shall support configurable retention, archival, structured redaction, and bulk export. Each capability is confirmed, but its policy or behavior needs clarification.
- **FR-B05:** Retention, archival, redaction, and export behavior shall preserve audit integrity.
- **AC-B01–AC-B04:** Each criterion is conditional on an approved policy/request: apply its specified retention outcome; identify and handle archived records according to approved retrieval and verification rules; apply approved redaction and produce the approved verification result; and export exactly the records and fields authorized by the approved request contract.
- **SEC-B01:** Redaction must be consistent with the approved meaning of append-only and preserved audit integrity.
- **SEC-B02:** Export access and delivery must protect sensitive data included in an export.

These are capabilities and integrity constraints, not authorization to choose the policies or implementation options below. Related open requirements include **SEC-B03/B04**, **NFR-B01–B03**, **EDGE-B01–B06**, and **REC-05–07**.

### Retention — FR-B01, FR-B05, AC-B01, SEC-B04

**Confirmed:** Configurable retention must apply the outcome specified by an approved policy to records meeting its conditions.

**Undecided:** Retention duration and time basis; record eligibility and scope; what happens at expiry (including whether any original is deleted); exceptions; legal holds and precedence; schedule/trigger; and how policy changes affect already-selected or in-progress records.

**Stakeholder question:** What records are covered, what starts and ends each retention period, what outcome is required at expiry, and which exceptions or legal holds override it? Who approves policy changes, when do they take effect, and how should in-progress processing be handled?

**Why it matters:** Deleting or changing an event can conflict with the append-only invariant and break global-chain continuity or verification. The approved policy must define the retained evidence and verification boundary before any destructive behavior is designed.

### Archival — FR-B02, FR-B05, AC-B02, SEC-B03

**Confirmed:** Archival must be supported; archived records must be identifiable and handled under approved retrieval and verification rules while preserving required integrity evidence.

**Undecided:** What “archive” means; destination; copy versus move; whether source records remain; who can retrieve records and how they are queried; required integrity evidence; durability/retrieval expectations; and handling of partial failure, duplicates, reconciliation, and concurrent writes or verification.

**Stakeholder question:** What records are archived, to what approved destination, and does archival copy or move them? How must they be identified, retrieved, and verified—including the event hash, previous hash, chain position, and relationship to the retained chain? What recovery behavior is required if archival is interrupted?

**Why it matters:** Moving or removing records may leave gaps in the current chain, whose verification expects a contiguous global history. Archive retrieval and integrity behavior must be defined before choosing storage boundaries or processing semantics.

### Structured redaction — FR-B03, FR-B05, AC-B03, SEC-B01

**Confirmed:** Structured redaction must apply an approved field policy and produce the approved integrity-verification result, consistently with append-only behavior.

**Undecided:** Which fields and records are eligible; who may request and approve redaction; whether redaction changes stored records or only a query/export projection; whether it is reversible; what must be recorded about the action; and what queries, exports, and verification see during or after redaction.

**Stakeholder question:** Which fields may be redacted, by whom and under what approval? Must the original stored event remain unchanged, or is a stored-record change expressly intended? What should authorized users, exports, and verification return before and after redaction, and can it be reversed?

**Why it matters:** ADR-18 hashes a canonical envelope containing immutable event fields, including the payload. Altering a hashed value changes the input expected by SHA-256 verification. A separate redacted view or append-only redaction record are documented alternatives, not selected behavior. A projection can preserve the original chain but leaves the original data stored; the approved privacy and integrity outcomes must address both facts.

### Bulk export — FR-B04, FR-B05, AC-B04, SEC-B02

**Confirmed:** An approved export request must return exactly the authorized records and fields, protect sensitive exported data, and preserve the approved integrity behavior.

**Undecided:** Record-selection scope and filters; fields included/excluded; format; requester authorization and oversight; delivery mechanism; point-in-time consistency; size/processing limits; and interrupted, retried, resumed, or repeated export behavior.

**Stakeholder question:** Who may request and approve an export, which records and fields may it contain, what format and delivery method are required, and what consistency boundary applies? What limits and recovery behavior should apply if an export is interrupted?

**Why it matters:** Export content and delivery affect confidentiality, authorization, completeness, and whether the result can be checked against the original chain. A transformed or redacted export must not be represented as the original event bytes or as independently verifiable unless the approved design supports that claim.

## Scenario C — Regulatory auditing of client-account access

### Confirmed requirements and criteria

- **BR-C01** is the narrowly confirmed business requirement: “The assessment includes a compliance scenario concerning regulators auditing access to client account data.”
- **BR-C02** states that the business meaning, required capabilities, and applicable compliance obligations have not been established; no implementation behavior is confirmed.
- **AC-C01** cannot be finalized until in-scope access events, required fields, and completeness expectations are specified.
- **AC-C02** cannot be finalized until the access model, authorization, scope, output, and response-time requirements are approved.
- **AC-C03** cannot be finalized until applicable obligations and stakeholder-approved retention, privacy, and integrity policies are identified.

**ALT-C01–ALT-C04**—recording access, reporting, scoped regulator queries, or a combination—are possible interpretations only. They are not approved requirements.

### Access activities and client/account scope — Q-C01/Q-C02

**Confirmed:** The scenario concerns regulators auditing access to client account data.

**Undecided:** Which activities count as access (for example, viewing, searching, exporting, changes, failed attempts, or automated/system access); which clients, account types, data, and systems are in scope; and whether access includes delegated or background processing.

**Stakeholder question:** Which precise user and system activities must create an audit event, and which client accounts, data categories, and systems are covered?

**Why it matters:** Without an agreed scope, the service cannot identify which access points to instrument or define completeness for AC-C01.

### Actor identity, capture, and event contents — Q-C02/Q-C03

**Confirmed:** No specific actor model, event schema, or required access-event fields are confirmed.

**Undecided:** How people, services, and automated actors are represented and trusted; where capture occurs; what fields are required; what sensitive data must be excluded, masked, or separately protected; and how missing, delayed, disputed, or corrected events are represented.

**Stakeholder question:** How should each user or system actor be identified and trusted, and at which approved access boundary is the event captured? What information must each event contain, and what must it exclude or mask?

**Why it matters:** The current API accepts a caller-supplied `actorId`; the hash chain does not authenticate the actor or prove that every real-world access was recorded. Event contents and capture points determine privacy and completeness evidence.

### Regulator access, authorization, and outputs — Q-C04/Q-C05/Q-C06

**Confirmed:** The assessment does not establish whether regulators need reports, scoped queries, direct access, or some combination.

**Undecided:** Who may query or verify records; who approves and fulfills requests; oversight; permitted query scope and criteria; output/report format; response deadlines; and whether a request must be tied to a case or investigation.

**Stakeholder question:** Which access model is required—recording for internal review, approved reports, scoped queries, direct regulator access, or a combination? Who may authorize, execute, query, and verify a request, under what oversight, and what output, criteria, response time, and case context are required?

**Why it matters:** The current query and verification APIs are general Scenario A capabilities, not regulator-scoped access controls or reports. ADR-13 leaves identity and authorization decisions open; no external exposure is approved.

### Retention, privacy, completeness, and integrity — Q-C07/Q-C08/Q-C09/Q-C10

**Confirmed:** AC-C03 requires approved retention, privacy, and integrity policies before acceptance can be defined. No jurisdictional or regulatory obligation is named by the confirmed requirement.

**Undecided:** Applicable stakeholder-specified jurisdictions or obligations; retention periods and legal holds; privacy restrictions; notification limits; required completeness evidence and verification results; and handling of missing, delayed, disputed, or corrected access events.

**Stakeholder question:** What retention, privacy, legal-hold, and notification policies have stakeholders approved? What evidence demonstrates completeness and integrity, how should exceptions or corrections be handled, and may clients or staff be notified of regulator access?

**Why it matters:** These answers define what evidence remains available and what the service can truthfully claim about completeness and verification. They must not be inferred from the word “regulatory.”

## Provisional engineering assumptions for Scenario B

These are implementation scaffolding only, not stakeholder decisions or completion of FR-B01–FR-B05:

- Retention has a representation for an explicitly supplied optional duration and a non-destructive evaluator that reports whether that duration has elapsed relative to an event timestamp and supplied evaluation instant. It has no default, execution, deletion, or mutation; the time basis is a proposal, not an approved policy.
- Archival has no implementation because no durable destination or retrieval/verification contract has been approved.
- Redaction is a separate export projection that removes caller-selected exact payload property names recursively; it does not change original events or hashes. The redacted projection is not a substitute for original-chain verification.
- Bulk export is an Application-level asynchronous stream over existing query pages, carrying original event identifiers, chain positions, hashes, and canonicalization version. It is not a file, HTTP endpoint, or delivery system, and it does not claim a cross-page database snapshot or independently verify a filtered chain.

The recursive payload-property selector and in-process stream are provisional technical choices, not approved redaction policy, export format, authorization, or delivery requirements.

## Minimal next steps after approval

1. Record stakeholder answers against the existing IDs; refine AC-B01–B04 and AC-C01–C03 only after the relevant contracts are approved.
2. Decide and document retention, archival, redaction, export, event-capture, and regulator-access semantics before implementation. Do not select among alternatives by default.
3. Implement only the approved event capture and operations, preserving original records and chain evidence unless an explicitly approved integrity design specifies otherwise.
4. Add tests for approved policy boundaries, authorization, data scope, failure/recovery, completeness, and verification outcomes. Define measurable operational tests only after targets are approved.
5. Make no claim of regulatory compliance without an explicit, applicable requirement and evidence of meeting it.

## Provisional engineering assumptions for Scenario C recording

The following implementation is an unapproved technical assumption, not resolution of `BR-C02`, acceptance of `AC-C01–AC-C03`, or selection of `ALT-C01–ALT-C04`:

- `POST /api/v1/client-account-access-audits` records a structured `client-account.access` event through the existing atomic append path. The account ID is the `client-account` resource ID; client ID, account ID, activity category, access outcome, and optional correlation ID are included in the payload.
- Event categories and outcomes are required non-empty strings, but there is no approved catalog or allow-list. The API field is `assertedActorId`; it maps to the event's `ActorId` field and the payload records `actorIdentitySource` as `caller-supplied`. This is not authenticated identity. The existing append use case generates the UTC timestamp and event ID.
- Existing audit-event query filters can query by actor, event type, account resource, and timestamp. Client ID and activity category are payload-only and are not independently queryable through the current endpoint.
- This service records submitted audit events only. Instrumentation of real access points, trusted actor capture, completeness guarantees, regulator authorization or portal/reporting, retention and privacy policies, notification behavior, and compliance claims remain deferred pending stakeholder decisions.

These assumptions preserve original audit events and reuse the existing SHA-256 chain; they do not establish which activities must be captured or that all real-world access is recorded.

## Provisional engineering proposals added during gap closure

These are implementation proposals for review, not stakeholder decisions or acceptance of any blocked criterion:

- The retention-window evaluator uses the event timestamp as the elapsed-duration basis and returns only a boolean; it performs no action. Stakeholders still need to approve the time basis, duration, eligible scope, expiry outcome, exceptions/holds, schedule, and authorization before retention execution.
- The Scenario C request names the client-supplied value `assertedActorId` and records `actorIdentitySource: caller-supplied` in the event payload. This clarifies provenance but does not authenticate the actor, establish an identity provider, or guarantee access-event completeness.
- No HTTP export/delivery endpoint, durable archive, or new client/activity payload filters are proposed for implementation until export authorization/delivery and archival/query contracts are approved.
