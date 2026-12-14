---
name: gl-dev-csharp-contracts
description: Use to prepare or review a coherent set of C# declarations for a new module or changed feature before implementation, especially between TRD architecture review and finalization.
---

# GL Dev CSharp Contracts

Prepare the smallest usable set of declarations for review. Keep service behavior, persistence
logic, project scaffolding, DI registrations, migrations and test implementation for the later
implementation phase.

## Establish scope

- When coordinated by GL Analysis, use the approved BRD, reviewed logical architecture, current
  TRD draft and affected use cases. A finalized TRD is a later output. For a standalone contract
  request, use the supplied scope and available sources without fabricating missing approvals.
- Inspect existing public surfaces, implementations, callers, tests and dependency direction.
  Reuse established types and operations with matching meaning, ownership and lifetime.
- Apply `gl-dev-csharp-common`. Use the relevant business, architecture, infrastructure, shared
  and data-access skills for their boundaries. Preserve the target's project layout.
- Show shared end-to-end steps once before asking about individual operations. Include who calls
  whom, what crosses each boundary, who owns state and where completion occurs. Include distinct
  cancellation, partial failure and retry outcomes.

## Prepare declarations together

Include affected persistent models, enums, DTOs, service interfaces, adapters and DAL contracts.
Keep persistence types out of public service inputs and outputs. Preserve domain repository
contracts for internal persistence access. Supply properties and signatures without method bodies,
temporary implementations or throwing stubs. Keep existing implementations intact.

For requested source edits use the owning projects. When the proposed signatures would break
existing implementations or callers before implementation, present the affected declarations as a
reviewable diff first unless the user requests direct edits. For discussion-only work show the
declarations in the response. Identify precisely what is proposed and what was applied.

## Self-review before presentation

1. Trace every method and overload to a concrete caller and scenario. For each argument establish
   who supplies it, when it exists and why the receiver needs it. Identify each result consumer.
   Remove unused variants and speculative abstractions. Compare similar DTOs across modules.
2. Walk every accepted flow through those signatures. Check identity and lifetime across retries,
   required state, duplicate data, missing steps, error propagation, cancellation and partial
   completion. Keep provider-specific behavior inside the provider.
3. Check dependency direction, compatibility, naming, async conventions, cancellation tokens,
   nullability, representations and error contracts. Fix defects in the proposal before review.
4. Decide routine details using existing conventions. Ask only about consequential alternatives
   affecting business outcomes, architecture, public compatibility, data integrity or recovery,
   or a missing or contradictory rule that blocks a safe choice. Give the scenario, consequences
   and recommendation. Include ordinary field and type choices in the set. In a coordinated review
   follow the GL Analysis clarification policy.

## Return to review

Present the coherent declarations or diff, affected flow/requirement IDs, material changes and
trade-offs, and any verification limits. Identify the exact set with a revision, snapshot or
unambiguous proposal reference. Leave it proposed until the user accepts it. On review read back
the user's edits and check the resulting set. Report the accepted reference and covered scope to
the TRD author. Show later public or behavioral changes with their consequences and reopen only
affected decisions. Do not mark the TRD approved or begin implementation during this phase.
