# Grids and pickers

## Reference-selection controls and picker behavior

Use this pattern when a field references another record or group.

- Show the chosen value in an enabled readonly textbox.
- Place a square choose button (`...` or the supplied Select icon) to its right. Match the textbox height.
- If clearing is allowed, add a square clear button (`x` or the supplied Clear icon).
- Choosing opens a modal list/tree picker. Editing the textbox directly must not change the reference.
- On opening, focus the picker grid immediately. Select the current reference, expand all required ancestors and scroll it into view.
- If there is no valid current reference, select the first available row when nonempty. Disable acceptance for ineligible rows. An empty picker has no selection.
- Enter selects the current row. Shift+Enter edits only where that picker permits editing.
- Closing the picker returns focus to the invoking editor control/row. Cancellation preserves the prior reference.

## Grids, trees and stable scrolling

- Keep management rows read-only. Edit them in popups.
- Use named fixed logical-pixel column widths from configuration. Do not implement an interactive Columns dialog, percentage widths or a second persistence mechanism for widths.
- Share column definitions between header and rows. Center headers. Left-align names/descriptions, right-align numeric data and center compact indicators where appropriate.
- Initially select the top row when a grid is nonempty. Refresh should preserve a valid selection when possible.
- Keep headers stationary during vertical scrolling.
- Reserve scrollbar space so adding/removing overflow never changes element widths or horizontal positions. Enabling/disabling a persistent scrollbar is preferred. Showing/hiding is acceptable only with the same reserved space.
- No scrollbar may overlap search, headers, inputs or footer buttons.
- For fixed-width layouts, calculate a flexible text column from the remaining width. Include margins, gaps, fixed columns, button widths and scrollbar space in the calculation.
- When a view omits a column, explicitly redistribute its configured width to the designated flexible column when that layout calls for it. Do not invent unrelated dimensions.
- Avoid horizontal scrolling in these fixed-layout data-entry views. Plan compatible popup and column widths instead.
- Use single-line row text with ellipsis when needed, without text-cell tooltips.

In a tree, Up/Down moves through visible rows. Right expands a group or enters its first visible child. Left collapses a group or selects its parent. Home/End selects the first/last visible row. Preserve actual hierarchy even when visual indentation is limited. The underlying tree-control implementation is not prescribed by this skill.

## Tree behavior when supported

- Keep stable node identities, a single parent per node, acyclic membership and correct depth.
  Project visible rows in tree order. Preserve descendants' expansion state across ordinary
  collapse and reopen. When hiding the selected descendant, select its collapsed ancestor.
  A deliberate collapse-all command may reset deeper expansion too.
- Keep row selection, checkbox state and favorites independent. When hierarchical checkboxes
  are required, propagate changes to descendants and recompute parent states, including mixed
  state. Hiding checkboxes must preserve values. Keep model mutations on the UI thread.
- For Next/Previous search, traverse the current applicable hierarchy including collapsed branches.
  Match current names case-insensitively, wrap around from the selection and reveal a match by
  expanding its ancestors and scrolling it into view. Search must not activate or mutate rows.
  Empty searches do nothing. No match preserves selection and reports the result. A filter may
  retain ancestor paths without changing the model. Keep search and filter semantics distinct.
- For context menus select the pointer target before evaluating commands. Keyboard invocation
  uses the focused row. Preserve native text-editing menus. Let the host supply available commands
  and enabled states. Skip empty menus and close them on unload or cancellation.

## Optional drag and drop

- Enable moves and merges independently for eligible views. Keep read-only pickers passive.
  Ignore drag starts on inputs and buttons. Distinguish sibling insertion from a drop into a
  container with clear feedback. Reject self drops, cycles, no-ops, forbidden destinations and
  unsupported cross-tree moves. Account for hidden siblings when computing final insertion order.
- Support scrolling near viewport edges and delayed expansion of collapsed targets. Clear visual
  feedback on cancellation or Escape. Validate during hover and again at drop without side effects,
  confirmation prompts or writes.
- Send intent to the host. It owns domain validation, required confirmation, persistence and
  error handling. On cancellation or failed save preserve the original tree. After success batch
  related UI changes, refresh hierarchy links and reveal the resulting selection. Batching alone
  does not roll back a failed update.
