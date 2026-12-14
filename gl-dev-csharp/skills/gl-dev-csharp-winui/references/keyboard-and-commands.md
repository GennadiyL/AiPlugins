# Keyboard and commands

## Toolbars, command buttons and tooltips

- Use compact square icon buttons for view toolbars. Group related commands with separators.
- Reuse supplied icons and consistent enabled/disabled presentation. Keep a meaningful accessible command name independent of the icon.
- Put command names and assigned keyboard shortcuts in tooltips and context menus.
- Tooltips belong only on command buttons and sidebar navigation items. Do not add them to textboxes, decimal controls, date/time pickers, comboboxes, checkboxes, labels or grid/tree text cells.
- Keep tooltips non-modal. Showing one must not steal focus, alter ownership, block the editor or change an input's pointer behavior.
- Hints must work repeatedly after leaving/returning to a button, including Save and Cancel in every popup. No app shutdown, permanent disappearance or pointer oscillation is acceptable.
- Do not preserve temporary diagnostic tracing in the completed feature. Keep functional tooltip code separate from debugging code.

## Keyboard access and focus

### Routing and traversal

- Scope shortcuts to the active view or top modal. Hidden views, blocked owners and disabled commands must not react.
- Route view-level commands independently of whether search or another input currently has focus. Do not override native editing shortcuts accidentally.
- Keep row-level commands scoped to the focused row. Preserve current-row context when a command button is clicked.
- Exclude command buttons and sidebar items from Tab traversal. Tab/Shift+Tab cycle through inputs, checkboxes, lists and trees within the active main view.
- Provide keyboard command access for buttons excluded from Tab. Do not leave an essential command mouse-only. Retain accessible names and activation support.
- Changing views through a shortcut must move keyboard focus into the new view and remove stale focus visuals from the previous navigation item.
- Keep selection and keyboard focus distinct. A selected row is not proof that the grid has keyboard focus.
- Let an open input flyout or confirmation handle its own keyboard input. Do not run background commands through it.

### Reusable shortcut conventions

Apply these only where the corresponding command exists. Check for conflicts with the active surface and existing bindings.

| Command | Preferred shortcut | Scope |
| --- | --- | --- |
| Save | Ctrl+Enter | Editor |
| Cancel/Close | Esc | Active popup. Respect active child flyouts/confirmations |
| Select current row | Enter | Selection picker grid |
| Edit current row | Shift+Enter | Focused grid/tree row |
| Next/previous search match | Enter / Shift+Enter | Search textbox |
| Refresh | Ctrl+R | Active view |
| Focus search | Ctrl+F | View with search |
| Focus first input | F5 | Active view/editor |
| Focus grid/first detail input | F8 | View/editor. Switch grids where appropriate |
| Collapse to roots and immediate children | F6 | Tree view. Collapse hidden descendants too |
| Expand all | F7 | Tree view |
| Add item/detail row | Alt+Shift+Insert | Applicable view/editor |
| Delete item/detail row | Alt+Shift+Delete | Applicable selection/focused row |
| Add group | Ctrl+Shift+Insert | Hierarchical management view |
| Move | Ctrl+M | View supporting moves |
| Merge | Ctrl+U | View supporting merges |
| Toggle Favorite | Ctrl+S | Feature with Favorite. Never interpret as Save here |
| Toggle favorites-only filter | Ctrl+Shift+S | Feature with that filter |
| Choose group/parent | Ctrl+G | Editor with group/parent reference |
| Context menu | Shift+F10 or Menu key | Grid/tree supporting a context menu |

Assign navigation and domain shortcuts per application. Test candidates on target keyboard
layouts, including OS and input-language conflicts. Avoid `Ctrl+Shift+0` by default because it can conflict with input switching. Derive visible hints and context-menu text
from actual enabled commands. An active operation follows its cancellation flow on Escape or close.
