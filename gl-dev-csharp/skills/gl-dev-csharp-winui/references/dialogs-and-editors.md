# Dialogs and editors

## Editing and modal windows

### Core requirements

- Prefer dedicated Add/Edit popup editors over inline editing in management grids and trees. This does not prohibit editable detail rows inside a dedicated editor.
- Reuse one editor for Add and Edit when their fields and layout are the same. Use one settings object for their shared size. Separate settings are appropriate when layouts materially differ.
- Editor and selection popups are fixed-size modal windows. Show only Close in the title bar. Disable minimize, maximize and user resizing.
- Read width and height from UI settings. Treat dimensions as logical pixels and apply DPI scaling consistently.
- Use owned windows for nested editors and selectors. Simple confirmations may use ContentDialog.
- Only the top modal accepts interaction. Its parent stays blocked until the child closes. Restore the parent's focus on close.
- Keep one application taskbar entry. Do not expose each popup as a separate taskbar window.
- Returning from another application through the taskbar must reveal the active top modal above its owners. A blocked main window with an inaccessible hidden popup is unacceptable.
- Center the popup over the main window, accounting for the monitor work area. Do not silently change configured dimensions or compress fields.
- Keep unsaved edits in the editor until Save. Cancel must not commit them. Closing a dirty editor uses the application's discard-confirmation policy.
- Validation failure preserves entered data, keeps the editor open, reports the error and focuses the first invalid field where applicable.

### Layout

- No scrollbar around the whole editor. Keep its footer visible.
- Use 24 logical-pixel left/right content margins and a 12-pixel label-to-control gap as the preferred form baseline. Keep inter-field spacing consistent, including controls with different native templates.
- Put each ordinary field on its own row. Explicit detail-row layouts are an exception.
- Stretch controls between the content margins. Avoid independent hardcoded widths that cause clipping or uneven alignment.
- Align Save and Cancel together at the bottom left. Put auxiliary editor commands at the bottom right on the same footer line.
- Size Save/Cancel from shared appearance settings. Ensure chosen font and button sizes remain usable.
- Use shared layout and popup infrastructure so all editors inherit these rules, including less frequently opened editors.

Check for clipping at the intended font sizes, DPI scales and minimum supported display area. The target project must define any behavior for a display smaller than the configured popup. Do not invent an automatic resizing policy.

## Informational dialogs

- In an informational dialog with a single Close button, center the button horizontally across the dialog footer.
- Support Escape to close the dialog and use the exact tooltip `Close (Escape)`.
- Keep long text readable and wrapped within the available content width. Text must not overlap a vertical scrollbar, including an overlay scrollbar.
- Allow long content to scroll while keeping the footer and Close button accessible.
- Do not generalize the centered single-button layout to multi-action editors such as Save/Cancel dialogs.

## Command hints and keyboard behavior

- Include the keyboard shortcut in a command's tooltip when that shortcut is supported. The hint must match the actual behavior.
- Scope keyboard actions to the active dialog. A shortcut must not activate a command in a disabled owner window or bypass a foreground modal interaction.
- For a running operation, treat Escape or the window close action according to the cancellation flow. Do not interpret the informational-dialog Close convention as permission to dismiss an unfinished operation.

## Inline validation layout

- Showing a validation error beneath an input may increase the row height, but must not stretch adjacent input fields or picker buttons vertically.
- Clearing the error must release the space occupied by the error. No neighboring control may retain an enlarged height caused by validation.
- Preserve the entered text while showing an error so the user can correct it.

### Prevent persistent row growth

- Align an adjacent picker to the top of a row that contains an input with an inline error message. Keep the picker's text field at its natural input height.
- Avoid deriving button height from a sibling that stretches to fill the validation row. Such a button can prevent the row from shrinking after the error disappears.
- If a picker button follows the text field's height, ensure the text field itself cannot grow with the error region.
- Reuse the correction in other editors that use the same affected picker layout.

## Editors with repeated detail rows

Apply these rules only when the editor has child rows.

- Place rows in an independently scrolling panel filling the body between ordinary fields and the fixed footer.
- Put Add row at the footer's right side. Keep auxiliary collection commands beside it.
- Keep narrow data columns configurable. Calculate the main reference/text field's remaining width after padding, gaps, scrollbar and buttons.
- Put the remove action at the row's right edge with a recognizable icon. Do not give an enabled destructive action a disabled-looking appearance.
- Center column headers and align headers with their corresponding controls.
- Adding focuses the new row's first suitable input.
- Removing focuses the previous row. If removing the first, focus the first remaining row. If no rows remain, focus the editor's designated primary field.
- Choose/remove/reset commands act on the row containing focus, including focus in its numeric input.
- Leave domain calculations and state transitions to the host.

## Exact decimal inputs

Where exact arithmetic matters, use a decimal-aware control. Keep the editable text distinct from
the last committed value. Permit incomplete input while typing. Validate on commit and before Save,
preserve invalid text, report errors inline and focus the first invalid input. Keep precision,
rounding, nullability and allowed ranges consistent with the target contract. Readonly mode must
block all mutation paths, including spin buttons. Leave domain validation to the host.
