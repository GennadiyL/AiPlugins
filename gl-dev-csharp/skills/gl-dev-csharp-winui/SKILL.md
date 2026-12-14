---
name: gl-dev-csharp-winui
description: Use when implementing or reviewing WinUI desktop data-entry applications, XAML controls, modal editors, pickers, grids, trees, UI settings, keyboard interaction, focus or validation.
---

# GL Dev CSharp WinUI

Apply these GL defaults to relevant features. Follow explicit target requirements and reuse the
application's suitable controls and infrastructure. Keep domain behavior, exact sizes, colors,
bindings, SDK versions and deployment choices local to the target. Apply `gl-dev-csharp-common` to
C# and `gl-dev-csharp-architecture` to project boundaries. Keep reusable controls independent of
business and persistence. Let the host supply commands, validation policies and persistence.

- Edit management rows in dedicated modal editors. Keep the top modal reachable, block its owners,
  preserve unsaved input and restore focus on return. For dialogs, inline validation, exact decimal
  inputs or editable detail rows read [Dialogs and editors](references/dialogs-and-editors.md).
- Read [Appearance and settings](references/appearance-and-settings.md) for portable UI settings,
  startup validation, shared styles, readonly states and asset distribution.
- Read [Grids and pickers](references/grids-and-pickers.md) for configured widths, stable scrolling,
  reference selection, hierarchy, search, context menus and optional drag and drop.
- Keep command names, shortcuts, enabled state and hints consistent. Scope actions to the active
  surface. For commands or navigation read [Keyboard and commands](references/keyboard-and-commands.md).
- Use [Verification](references/verification.md) for affected paths. Distinguish static review,
  builds and automated tests from observed interaction.

Share popup ownership, styling, focus behavior and command definitions where practical. Prefer a
shared style when sufficient. Choose control subclasses, overlays and toolkits only when justified
by the target. When replacing a feature, retire its superseded wiring, settings and tests within
scope. Preserve helpers still used elsewhere and supplied assets outside the requested change.
