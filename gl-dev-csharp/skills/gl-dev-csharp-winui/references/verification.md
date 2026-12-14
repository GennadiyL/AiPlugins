# Verification

Exercise applicable behavior across affected surfaces. Record what was actually checked.

1. Build and run applicable existing tests. State any unavailable runtime or environment limitation.
2. Test invalid JSON, unknown or missing properties, invalid dimensions and invalid colors. Verify the normal workspace never starts with partial settings.
3. Check build/publish Assets contents, executable-relative loading, and preservation of an edited active settings file.
4. Open every affected editor and picker, including rarely used ones. Check fixed DPI-scaled dimensions, close-only title bar, visible footer and absence of an outer scrollbar.
5. Open nested popups, switch applications and return through the taskbar. Verify the top modal is visible and owners stay blocked.
6. Exercise Tab traversal and navigation shortcuts from different focused controls. Verify no stale focus border or commands reaching hidden views.
7. Verify each shortcut from its allowed scope and verify that disabled/ineligible commands cannot execute.
8. Open pickers for existing references, including deeply nested/off-screen items. Verify selection, expansion, scrolling and initial grid focus.
9. Add/remove detail rows and invoke row commands from every row control. Verify the affected row and subsequent focus.
10. Add/remove enough data to toggle scrolling. Verify no horizontal shifts or width changes and no overlaps.
11. Verify copy/selection from readonly controls, inability to edit, and consistent normal/hover/focus appearance.
12. Hover every command repeatedly in main views and modal windows. Verify hints and shortcut text. Hover ordinary inputs. Verify no hints or cursor oscillation caused by hints.
13. Verify configured font/row sizes at representative DPI scales. Check date/time content, checkbox focus padding and button labels for clipping.
14. Confirm the shipped guide, hints, context menus and actual command bindings agree.
15. Inspect for obsolete feature code and temporary diagnostic output after changes.

Do not report visual behavior as verified unless the application was actually exercised. Distinguish a static review, a successful build, unit tests and interactive checks.

## Focused verification scenarios

- Show short and long dialog messages. Confirm wrapping, scrollbar clearance and access to the footer.
- Confirm that a single Close button is centered, displays `Close (Escape)` and closes the active informational dialog with Escape.
- Enter an incomplete or invalid amount, move focus away, then correct the value. Confirm that adjacent fields and picker buttons retain their normal height and the error space disappears.
- Repeat the invalid/valid cycle to detect persistent size growth.

These scenarios verify the UI conventions. They do not define a deployment or database-testing workflow.

## Conditional tree checks

Where applicable, test selection when collapsing an ancestor, search through hidden branches,
mixed checkbox states, context-menu targeting and drag cancellation. Verify invalid drops,
failed saves, hidden siblings, correct order and focus after a successful change.
