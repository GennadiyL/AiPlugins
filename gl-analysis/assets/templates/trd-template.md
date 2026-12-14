# Technical Requirements Document: [Feature Name]

## Document Control and BRD Reference

- TRD version: [version]
- Status: [Draft | In Review | Approved | Superseded]
- Date: [YYYY-MM-DD]
- Exact approved BRD source: [path, version, status, approver, approval date]
- TRD owner and intended approver: [owner / approver]
- Revision basis: [new draft or prior TRD version]
- Stage: [Architecture draft | Contract review | Finalized]
- Architecture decision: [scope, reviewed version, decision, source]
- C# review: [pending / accepted revision or snapshot, scope, source, covered IDs / inapplicable with reason]
- Changes since review: [affected IDs, impact and renewed decision where needed]

Approval applies only to the exact version presented. An approved BRD authorizes TRD drafting; it
does not approve this TRD or authorize development.

## Technical Scope and Constraints

- In scope: [solution-neutral contracts derived from BRD IDs]
- Out of scope: [implementation bodies, physical projects and runtime wiring]
- Approved technical constraints: [constraint, source, affected IDs]
- Proposed constraints: [proposal, rationale, affected IDs]
- Unresolved constraints and blockers: [question, owner, affected IDs]

## Logical Architecture and End-to-End Flows

- Modules: [responsibilities, dependencies, identity, data ownership and lifecycle]
- Decisions: [material trade-offs, alternatives, outcome and rationale]
- Shared steps: [define once and reference from each applicable sequence]

| Flow and step | Entry point or caller | Responsible module | Data passed | State change and completion |
| --- | --- | --- | --- | --- |
| [UC or shared step] | [caller] | [owner] | [data and identity] | [observable outcome] |

[Include differences for cancellation, partial failure and retry. Show this sequence before
discussing individual operations. During architecture review defer detailed schemas and operation
shapes. During finalization reference the accepted set for covered fields and complete every
section using canonical types. Keep declarations outside this document.]

## Role and Business-Capability Traceability

| BRD role/capability | Business meaning retained from BRD | Detailed use case(s) or non-system classification | Authorization source | Status/notes |
| --- | --- | --- | --- | --- |
| [ROLE/BC ID] | [BRD reference, not a redefinition] | [UC-###-## or explicit non-system work] | [BRD ID] | [resolved/proposed/unresolved] |

## Detailed Use Cases

### UC-001-01 — [Specific action or user goal]

- Parent capability: [BC-001 — readable capability name]
- Linked requirements: [ROLE/BR/FR/NFR/SC IDs as applicable]
- Role: [ROLE-###]
- Trigger: [Event or user intent that starts this scenario]
- Preconditions: [Reproducible conditions, or an explicit shared-precondition reference]
- Main flow: [Concise action and observable result; avoid button-by-button UI scripting]
- Alternative flows:
  - A1: [Meaningful validation, cancellation, or exceptional condition and resulting state]
  - A2: [Another supported alternative and resulting state]
- Postcondition: [Observable state after success; combine with the main flow when unambiguous]
- API/BFF operations: [OP-### — LogicalService.Operation, or justified local/UI-only/non-system action]
- Manual-test scenarios: [Identifiers for the main and each alternative flow, with expected results]

[Repeat for each action-level scenario. A capability may have several Detailed Use Cases. Do not
copy each capability into one equally broad use case. Use explicit source/destination terms when
selection order matters. Unsupported UI actions, selected state, error policy, or operations remain
proposed/unresolved. State whether data changes, remains unchanged, or awaits further action when
required. Reference shared business rules instead of duplicating them. These scenarios support
manual testing but are not executed test evidence or complete fixture-level procedures.]

## Persistent Model Schemas

### PM-### — [Logical model name]

- Purpose and source: [BRD IDs]
- Identifier: [property and canonical type, or explicit unresolved/proposed decision]
- Relationships and cardinality: [approved/proposed/unresolved, source]
- Lifecycle: [approved/proposed/unresolved, source]
- Concurrency: [approved/proposed/unresolved, source]
- Auditing: [approved/proposed/unresolved, source]

| Property | Canonical type | Nullability | Constraints | Source / decision status |
| --- | --- | --- | --- | --- |
| [name] | [canonical type] | [Required or Nullable] | [constraint] | [BRD ID, approved/proposed/unresolved] |

Every listed property has a canonical type and separate nullability. A proposed schema element is
not active until accepted. A BRD naming a field does not by itself approve its canonical type or
nullability; each active decision needs an explicit source. Do not use a persistent model as a
service input or output.

## DTO Schemas

### DTO-### — [Logical DTO name]

- Direction: [request | response | shared]
- Consuming operations: [OP-###]
- Purpose and source: [BRD IDs]

| Property | Canonical type | Nullability | Validation | Field-to-domain mapping | Source / decision status |
| --- | --- | --- | --- | --- | --- |
| [name] | [canonical type] | [Required or Nullable] | [rule] | [PM property or logical concept] | [BRD ID, approved/proposed/unresolved] |

Record source/decision status separately for direction, consuming-operation assignment, each
canonical type, each nullability decision, and every exposed field. Defining a DTO does not make its
shape active.

## API/BFF Service Contracts

### SVC-### — [Logical service name]

- Purpose: [business capability and BRD IDs]

#### OP-### — [Logical operation name]

- Linked Detailed Use Cases and BRD requirements: [UC/BC/BR/FR/NFR/SC IDs]
- Authorized roles: [ROLE IDs and authorization-rule source]
- Input: [DTO-### or None; explicit source plus approved/proposed/unresolved status]
- Output: [DTO-### or None; explicit source plus approved/proposed/unresolved status]
- Validation and domain errors: [source-backed errors; proposed/unresolved details labeled]
- Side effects: [source-backed effects; proposed/unresolved details labeled]
- Transaction boundary: [approved/proposed/unresolved]
- Retry semantics: [approved/proposed/unresolved]
- Idempotency: [approved/proposed/unresolved]
- Optional transport metadata: [approved/proposed/unresolved/none]

All references must resolve. Each protected operation names authorization. Persistent models are
never operation inputs or outputs. A create, update, or view capability does not itself approve an
input shape, response shape, or exposed field; unsupported selections stay proposed/unresolved.

## Validation and Error Contracts

| Contract/error | Applies to | Trigger or rule | Observable result | Source / decision status |
| --- | --- | --- | --- | --- |
| [name] | [PM/DTO/OP IDs] | [condition] | [solution-neutral outcome] | [BRD ID, approved/proposed/unresolved] |

Do not invent an error taxonomy, detailed error code, or transport status as an active requirement.

## Security and Authorization

| Protected operation | Authorized role(s) | Ownership/scope rule | Source | Unresolved enforcement decisions |
| --- | --- | --- | --- | --- |
| [OP-###] | [ROLE-###] | [rule] | [BRD ID] | [identity/authentication/authorization gaps] |

## Data and Integration Requirements

- Data ownership and persistence needs: [source and status]
- Identifier representation: [approved/proposed/unresolved]
- Relationships and lifecycle: [approved/proposed/unresolved]
- External integrations: [approved/proposed/unresolved/none identified]
- Storage, mapping, and migration constraints: [approved/proposed/unresolved]

## Performance, Reliability, and Observability

| Requirement | Technical contract | Measurement context | Status/blocker |
| --- | --- | --- | --- |
| [NFR/SC ID] | [solution-neutral behavior] | [load, percentile, interval, boundary] | [resolved/proposed/unresolved] |

## Assumptions and Open Technical Questions

[Apply the shared materiality test. Record each accepted answer independently, then report updates
and ask up to three independent material questions in the same reply. Defer dependent items.]

| Item | Type | Affected IDs | Decision owner | Approval/handoff impact |
| --- | --- | --- | --- | --- |
| [statement/question] | [assumption/proposal/open question] | [IDs] | [owner] | [blocking/non-blocking and why] |

## BRD-to-TRD Traceability Matrix

| BRD ID | TRD ID(s) / section | Coverage | Notes |
| --- | --- | --- | --- |
| [ROLE/BC/BR/FR/NFR/SC ID] | [UC/PM/DTO/SVC/OP ID or section] | [covered/partial/non-system/unresolved] | [source-status detail] |

Every BRD role, Business Capability, business rule, functional requirement, non-functional
requirement, and success criterion receives one row. Do not add child Detailed Use Cases to this
BRD coverage denominator.

## Detailed-Use-Case-to-Operation Matrix

| Detailed Use Case | Parent capability | Operation(s) or classification | Manual-test scenarios | Status/notes |
| --- | --- | --- | --- | --- |
| UC-001-01 | BC-001 | [OP-### — LogicalService.Operation, or justified local/UI-only/non-system action] | [Main; A1; A2] | [covered/partial/missing/conflict] |

Every Detailed Use Case receives one row, every operation reference resolves to a readable logical
service and operation name, and every operation links back to its use cases and applicable BRD
requirements. Shared operations may serve multiple use cases and a use case may require multiple
operations. Evaluate this matrix separately from BRD coverage so capability and child-use-case rows
do not inflate the coverage percentage.

## Development Handoff Readiness

- Readiness: [Ready | Not ready]
- Blocking decisions: [open item and affected IDs]
- Mandatory contract checks: [capability-to-use-case and use-case-to-operation coverage, manual-test
  usefulness, reference resolution, DTO separation, typing/nullability, authorization, errors,
  effects, transaction/retry/idempotency, traceability]
- Handoff package when ready: approved BRD, approved final TRD, applicable reviewed declaration reference and passing review results

The separate C# contract stage prepares declarations only. Implementation follows final approval and review.

## Approval

- Current decision: [Not submitted | Changes requested | Approved | Rejected]
- Exact TRD version reviewed: [none/not applicable when Not submitted; version only after actual submission or review]
- Approver: [name/role]
- Decision date: [YYYY-MM-DD]
- Approval scope and conditions: [scope]

Leave the document `Draft` or `In Review` until the exact version receives explicit approval and no
material blocker remains. Approval of another artifact or a request to draft this TRD is not TRD
approval. When the current decision is `Not submitted`, no version has been reviewed; record the
reviewed version only after actual submission or review.

## Clarification Log

| Date | Exact question | Accepted answer | Affected IDs or sections | Source |
| --- | --- | --- | --- | --- |
| [date] | [one decision] | [confirmed answer] | [references] | [evidence] |
