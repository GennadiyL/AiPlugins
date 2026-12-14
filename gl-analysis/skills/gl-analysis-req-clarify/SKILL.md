---
name: gl-analysis-req-clarify
description: Use when an existing discovery.md, brd.md, or trd.md has material ambiguity, unresolved decisions, contradictions, or requirements that are not testable enough for their next approval gate.
---

# GL Analysis: Clarify Requirements

Resolve material ambiguity in exactly one existing requirements artifact. An accepted answer changes
the requirement it owns; it does not authorize another artifact or implementation.

Before acting, read [the artifact contract](../../references/artifact-contract.md), the one active
`discovery.md`, `brd.md`, or `trd.md`, and its cited sources. Do not create an artifact that is
missing. Route creation to `gl-analysis-req-discover`, `gl-analysis-req-write-brd`, or
`gl-analysis-req-write-trd` after that skill's prerequisites are met.

## Select the next batch

1. Read the artifact's decision register, current active requirements, cited sources, and relevant
   conversation answers before treating an item as unresolved. Reconcile summaries, assumptions,
   risks, acceptance scenarios, traceability, and open questions with already accepted decisions.
   Do not ask a settled question again because stale wording still lists it as open.
2. Find unresolved decisions, conflicts, vague terms, and requirements whose acceptance cannot be
   determined. Classify each by its owner: discovery owns exploratory uncertainty; the BRD owns
   business scope, roles, Business Capabilities, rules, outcomes, and business-facing expectations;
   the TRD owns Detailed Use Cases, solution-neutral models, DTOs, service contracts, errors, and
   technical qualities. Keep an accepted business rule settled when only its implementation
   mechanism remains unresolved.
3. Apply the [materiality test and batching policy](../../references/artifact-contract.md#material-decisions-and-clarification-batches).
   Inspect related material as evidence, but edit only the active artifact. Route a question owned
   elsewhere to the corresponding phase. Report its impact without copying decisions across files.
4. Prioritize impact on scope, acceptance, safe implementation and testability. Ask one independently
   answerable decision per item, including inseparable boundary behavior. Avoid generic requests for
   additional fields. Present the end-to-end flow before asking about a particular operation.

## Apply answers

Evaluate each item separately. A partial reply to one item cannot block updates for other accepted
answers. Leave unclear items open without logging them as decisions. Count any focused follow-up
toward the next batch.

Before changing an `Approved` artifact, establish a controlled revision of that same artifact with
a new version and status `Draft` or `In Review`. Preserve the prior approved version, approver,
approval date, and scope as provenance, and state that its approval does not cover the modified
version. If a controlled revision cannot be established, do not change the approved content.

For each accepted answer, perform the following updates.

1. Update the existing requirement, rule, use case, schema, or contract in place. Preserve its stable
   ID and trace links, remove superseded ambiguity and contradictory active wording, and do not add a
   second statement of the same requirement. Close the answered question and update related
   summaries, risks, acceptance scenarios, and traceability so they no longer call it unresolved.
2. Append one entry to that artifact's `## Clarification Log` with the date, exact question, accepted
   answer, affected IDs, and source. The log records provenance; the updated item remains the only
   active requirement definition.

After processing the batch, briefly report the updates and ask up to three independent material
questions in the same reply. Include follow-ups in the limit. Stop clarification when none remain.

Do not infer more than the accepted answer supports. Preserve substantive unanswered questions and
the provenance of superseded decisions; clearly separate historical statements from current rules.
Before an approval gate, remove stale generic questions already answered by concrete rules, but do
not delete a real unresolved decision merely to claim readiness.

Do not create or edit a second artifact, claim approval, generate C# declarations, generate
tasks or tests, or write code. A conflict in a downstream approved artifact requires its own
controlled revision.
