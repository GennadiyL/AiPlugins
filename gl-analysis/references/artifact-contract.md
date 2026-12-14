# GL Analysis artifact contract

One invocation concerns one feature folder: `requirements/NNN-feature-name/`. Preserve existing
feature numbering and naming when updating a feature; choose the next available `NNN` for a new one.
Its working `discovery.md`, authoritative `brd.md` and `trd.md`, and review checklists remain distinct.

## Authority and status

| Artifact | Authority |
| --- | --- |
| `discovery.md` | Working record of raw input, alternatives, assumptions, questions, and decisions; never an implementation source. |
| Approved `brd.md` | Authority for business scope, roles, Business Capabilities, rules, and outcomes. |
| Architecture draft of `trd.md` | Solution-neutral design under review. Acceptance of its architecture allows contract preparation. |
| Reviewed C# declarations, where applicable | Evidence for the exact accepted models, DTOs and contracts, including the user's edits. Pending proposals have no authority. |
| Approved `trd.md` | Authority for finalized Detailed Use Cases, technical requirements, and solution-neutral contracts, subject to the approved BRD. |

Use `Draft`, `In Review`, `Approved`, or `Superseded` as artifact status. A status of `Approved` applies
only to the artifact and version presented for approval. Discovery approval does not approve a BRD;
BRD approval does not approve a TRD. When sources disagree, surface the conflict for resolution;
do not silently promote working notes over an approved BRD or TRD.

### Approval-state ownership

The coordinator may record stage decisions in a draft TRD as described under
[Technical review and handoff](#technical-review-and-handoff). Only a finalized TRD is eligible
for full document approval. When the current user explicitly
approves an exact existing `discovery.md`, `brd.md`, or `trd.md` version and supplies the approver
identity, decision date, approval scope, and source, the coordinator may record only that decision,
status `Approved`, and its approval provenance in that same artifact. Apply any stricter repository
authorization policy.
Do not infer a missing version, approver, date, scope, source or authorization. Request any missing
evidence for document approval.

These metadata actions cannot change substantive content, stable IDs, or the artifact version, and cannot
edit another artifact. Record the approval metadata before evaluating downstream prerequisites. If
the same request also asks to continue and the updated state satisfies the next gate, the coordinator
may then route exactly one phase skill in that invocation. The metadata write is not a phase route.
Approval of discovery never approves a BRD, and approval of a BRD never approves a TRD; a promotion
decision is also separate from artifact approval.

## Identifiers

Stable identifiers use `ROLE-###` for roles, `BC-###` for BRD Business Capabilities, `UC-###-##`
for TRD Detailed Use Cases, `BR-###` for business rules, `FR-###` for functional requirements,
`NFR-###` for non-functional requirements, `SC-###` for success criteria, `PM-###` for persistent
models, `DTO-###` for data transfer objects, `SVC-###` for logical services, and `OP-###` for
service operations. The middle number of a Detailed Use Case identifies its parent capability and
the final number identifies one action-level scenario within it. Keep an ID stable when its meaning
persists; use a new ID for a distinct item. Discovery notes need no authoritative IDs.

`BC` means Business Capability, never Business Case. A business case is an investment
justification and is not the artifact defined by this contract.

A Business Capability describes a high-level business ability and intended outcome; it may include
several user actions and alternative paths. A Detailed Use Case describes one specific action or
user goal, its observable result, and meaningful alternatives. Do not duplicate each capability as
one equally broad use case. Keep detailed scenarios in the TRD beside the logical operations they
use, while the BRD retains business scope, roles, policies, requirements, and success criteria.

Use this traceability chain:

```text
Business Capability -> Detailed Use Case -> API/BFF Operation -> Test Scenario
```

An API/BFF operation is a logical contract, not necessarily an HTTP, remote, public, or cloud
operation. Every in-scope capability maps to one or more Detailed Use Cases. Every Detailed Use
Case maps to the operations required for its behavior or explicitly identifies justified
local/UI-only or non-system work. Each operation links back to its use cases and applicable BRD
requirements. Main and alternative flows provide identifiable manual-test scenarios with expected
results. Preserve mappings for roles, rules, functional requirements, non-functional requirements,
and success criteria; the BC/UC distinction does not replace them.

When migrating an existing identifier scheme, preserve meaning and record an explicit old-to-new
mapping. A legacy high-level `UC-003` may become `BC-003`, with specific scenarios assigned
`UC-003-01`, `UC-003-02`, and so on. Inspect the legacy item's meaning first; do not relabel an
already detailed use case as a capability.

## Artifact responsibilities

| Artifact or section | Responsibility |
| --- | --- |
| Discovery | Inputs, decisions, alternatives, assumptions, and open questions. |
| BRD | Business Capabilities, scope, rules, outcomes, and business acceptance criteria. |
| TRD Detailed Use Cases | Action-level scenarios, alternatives, expected results, parent capability, and operation links. |
| TRD API/BFF contracts | Inputs/outputs, validation, authorization, effects, transaction/concurrency, and retry semantics. |
| TRD schemas | Persistent models and separate DTO contracts with explicit decision status. |
| Verification artifacts | Concrete manual/automated tests and execution results linked to scenarios. |

Detailed Use Cases can specify reproducible preconditions, actions, and expected results without
claiming that they are executed test evidence or complete test procedures with concrete fixtures.
Persistent models remain distinct from API DTOs. BRD approval does not approve the TRD or authorize
implementation.

## Promotion and handoff

Promote only information whose source and decision status are clear. Keep the original request
separate from interpretation. Label assumptions and questions until resolved. Rejected and deferred
ideas remain visible in discovery; they cannot silently become BRD or TRD requirements. An explicit
discovery-to-business promotion decision permits BRD drafting. It may be recorded in discovery or
given as an explicit current user instruction to create or revise a BRD from approved discovery,
unless a stricter repository policy names a separate authorized promoter. Record the qualifying
source, date, and scope in the BRD. This decision authorizes drafting only. Discovery approval alone
does not approve the BRD. Questions about the business problem, scope, decision owner, or core rules block
drafting when no safe draft can represent the gap. Other questions may remain clearly labeled in a
draft BRD for clarification before BRD approval and cannot be treated as approved rules. TRD work
requires an approved BRD. The review phase checks requirements quality and traceability before
handoff.

## Material decisions and clarification batches

Apply this policy in discovery, BRD and both TRD passes, including clarification of an existing
artifact. Keep one active document and a single decision per numbered question.

1. Check accepted decisions, relevant BRD/TRD sections, applicable skills, code, callers and tests
   first. Use existing conventions, models and operations when they fit. Resolve a settled question
   from evidence. Implementation precedent alone cannot establish a missing business rule.
2. **Ask** when two or more viable choices remain and the difference materially changes business
   behavior, scope, architecture, public compatibility, data integrity or recovery. Also ask when
   a missing business rule or conflicting requirements prevent a safe decision. Describe a concrete
   scenario, consequences and trade-offs, recommend one choice with a reason, and keep it proposed
   until accepted. Show the complete flow before questions about individual operations.
3. **Decide independently** when the choice is routine and preserves those outcomes. Examples
   include private helpers, temporary names, SQL mechanics, DI wiring and harmless cleanup. Deleting
   the only recoverable copy or discarding unsynchronized changes requires a decision. Group routine
   property names, types, nullability and signatures in contract review. Ask if absence could mean
   either "clear" or "leave unchanged". Defer future features outside the agreed scope.
4. Process answers independently. Update the active document and its decision history for each
   confirmed answer under its revision rules. Keep tentative, conflicting, omitted or partial answers
   open. Briefly report what changed, then in the **same reply** ask a numbered list of **up to
   three** highest-priority independent material questions. Count follow-ups in the limit. Defer
   dependent questions until their prerequisite is settled. Do not wait for "continue".
5. Ask fewer when fewer are ready. When no material questions remain, say so and end clarification.
   Identify any distinct pending review or approval without inventing questions. Respect a pause,
   stop or different batch size. Never use a question-reduction target to suppress a material issue.

## Technical review and handoff

For new modules and changes to existing features use one versioned TRD in two passes. Record the
stage separately from document status. Keep the approved baseline of an existing feature intact
during revision. Carry forward unaffected decisions and stable IDs.

1. **Architecture.** After BRD approval, define logical boundaries, ownership and complete flows.
   Record the user's architecture decision and the reviewed scope/version. The TRD remains a draft.
2. **C# contract review.** For C# work, the coordinator can invoke `gl-dev-csharp-contracts` before
   final TRD approval. The development skill prepares and checks declarations without implementing
   behavior. Review them as a set. Record an identifiable revision or snapshot, scope, source of
   acceptance and any user edits. A response accepting an edited set covers that exact set only.
   Reuse existing reviewed evidence if the relevant declarations are unchanged. Where there is no
   applicable C# boundary, record the reason and proceed directly to finalization.
3. **Finalization.** Reconcile the accepted set with the BRD, architecture and canonical TRD
   contracts. Reference its evidence once for all covered fields. Resolve material discrepancies
   with the user. Changes affecting observable behavior or a public contract require a focused
   comparison and renewed review of affected decisions only. Revalidate dependent links and
   approvals for the resulting version. Acceptance of architecture or declarations does not grant
   final TRD approval.
4. **Handoff.** Require approved BRD, approved final TRD and passing review results. Include the
   accepted declaration reference when applicable. Discovery remains supporting context. The
   implementation phase follows the reviewed contracts, runs automated tests and fixes defects.
   Verify acceptance scenarios, report execution evidence and gaps, and verify fixes. Distinguish
   user acceptance, including manual end-to-end UI flows where applicable, from automated results.
