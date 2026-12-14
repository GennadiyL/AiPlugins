# Appearance and settings

## Portable UI configuration

### Storage and lifecycle

- Keep appearance configuration separate from business/application configuration. Continue using appsettings.json for application configuration.
- Store `Assets/uisettings.json` and `Assets/uisettings.default.json` in the project and in build/publish output.
- Resolve both relative to the executable directory regardless of the current working directory.
- The active uisettings.json is the single source of runtime appearance values. Reserve the default copy for manual restoration. Never load it automatically on failure.
- Load once at startup before constructing the normal UI. Changes take effect after restart. No settings editor or live reload is required by this baseline.
- Use a plain `UiSettings` data model and a separate `UiSettingsLoader` for loading/validation. The loader may be static.
- Do not automatically rewrite active settings. Fresh output receives both files. Rebuilding/publishing/updating must preserve an existing user-edited active file.
- Do not maintain competing column-width stores, profile-based appearance files or database copies of the same values. Runtime window position/geometry, when persisted, is separate from user-authored appearance settings.

### Validation and failure behavior

- Use a versioned schema and required typed properties.
- Reject malformed JSON, duplicate/unknown properties, missing required properties, null required objects, unsupported versions and incorrect value types.
- Require finite positive dimensions and valid RGB colors in #RRGGBB format. Popup dimensions are positive integers. Row height must accommodate the configured font.
- Show a startup error with the active file path and useful parser/property detail. Do not open the normal workspace with partially loaded or silently substituted settings.
- The initial recovery experience is an error message explaining manual correction/restoration. Do not introduce automatic repair, silent defaults or recovery buttons unless requested.
- Do not overwrite user settings to resolve a new required-property mismatch during an update. Configuration migration/version compatibility must be decided for that project's release policy.

### Configuration categories

| Category | Reusable fields/purpose |
| --- | --- |
| Root | version |
| appearance | fontSize, rowHeight, buttonWidth, buttonHeight |
| Appearance colors | backgroundStartColor, backgroundEndColor, selectionBorderColor, focusBorderColor, readonlyColor, errorColor |
| Appearance outlines | selectionBorderThickness, focusBorderThickness |
| mainWindow | Sidebar color/font/item height and applicable window dimensions |
| Named grids | Named logical-pixel column widths. Optional filter-control widths |
| Named popups | width and height. Extra field widths only where the popup requires them |

Use the JSON key `appearance`. Type names and project namespaces must follow the target repository's conventions. Choose semantic names such as `itemEditor`, `itemPicker` and `itemsGrid`.

Exact colors, dimensions and font sizes are project defaults. They are not mandatory values of the skill. 

## Consistent appearance and readonly data

- Apply shared font size throughout views, editors, inputs, menus, row text and headers. Give sidebar text its own configurable font size. Icon sizes may remain independent.
- Apply configured row height to every list and tree row across all views.
- Use the same selection appearance in every grid/list/tree. Configure keyboard-focus color/thickness separately from selection.
- Make focus borders consistent for textboxes, comboboxes, decimal inputs and date/time controls. Remove conflicting red underlines, thick default focus rectangles and bottom-only dark borders where they violate the configured style.
- Checkbox focus outlines must include suitable padding and must not clip the checkbox glyph or label.
- Use enabled readonly controls when the value must remain readable, focusable, selectable and copyable. Prevent typing without preventing selection/copy.
- Apply readonly background in normal, hovered and focused states, including composite decimal controls.
- For an immutable choice/date whose native control cannot provide the desired readonly interaction, display its value in an enabled readonly textbox.
- Use errorColor for editor errors and field-validation messages. Do not replace the user's input with a default on error.
- When a gradient background is supported, equal start/end colors must produce a solid background.

## Conditional application patterns

Apply each pattern only when the corresponding feature is requested.

- For a **fixed-width main window**, configure `Width`, allow height resizing and make maximize fill only the monitor work-area height while retaining width. Never cover content with the taskbar.
- For **mutually exclusive command buttons**, allow exactly one pressed state and use the configured sidebar color for its selected background. State names and count are project-specific.
- A **Help** dialog can use a small fixed modal to show centered application/version information, a User guide button and Close. Keep its dimensions configurable.
- Ship the **user guide** as editable Markdown in Assets, grouped by view/popup, describing commands and shortcuts. Keep it synchronized with hints and actual bindings. Markdown is sufficient. PDF conversion is not a baseline requirement.
- For **portable distribution**, publish an unpackaged folder with all assets and both .NET and Windows App SDK runtimes bundled. Preserve user data/settings across updates. Verify on a clean target machine. Do not assume a developer-machine build proves deployability.
