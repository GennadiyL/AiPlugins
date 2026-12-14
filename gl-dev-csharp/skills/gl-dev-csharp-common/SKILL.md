---
name: gl-dev-csharp-common
description: Use when creating, modifying, or reviewing C# source in a GL .NET solution, including formatting, comments, XML documentation, and repository-defined code style.
---

# GL Dev CSharp Common

Apply this baseline to every C# source change. Layer-specific skills add architecture and technology rules without replacing these conventions.

## Formatting precedence

Apply the same order when writing, formatting and reviewing C# code.

1. Apply the rules in `gl-dev-csharp-common` first. They take precedence over conflicting
   `.editorconfig` settings, including formatter and ReSharper preferences.
2. For formatting choices this skill leaves open, use the matching C# settings in the
   `.editorconfig` beside the solution's `.sln` or `.slnx`. Do not import settings from other
   directories, neighboring code, analyzers or build properties.

If a formatter changes the required layout, restore it in the affected code. Leave repository
settings unchanged unless the user requests a configuration change.

## Formatting and constructors

- Declare constructors explicitly inside the type. Never use primary constructors, including
  positional record declarations. Inject dependencies into explicit fields, normally readonly.
  Target-typed `new()` is permitted at the call site.
- Use braces for conditional bodies. In nonempty statement blocks put the opening brace on a new
  line after the header, each statement on its own line, and the closing brace on its own line.
  Empty blocks may use `{ }`.
- For declarations and calls of methods, local functions and constructors, **0–2** parameters or
  arguments stay on one line. For **3 or more**, keep `(` after the name, start the first item on
  the next line, place each item on its own line and close `)` after the last item. Count every
  item actually present, including optional parameters, named arguments and cancellation tokens.
  Count each nested list independently. Available line length never changes the threshold.
  Preserve required line breaks inside a nested expression, initializer or lambda body.
- Object initializers with up to two assignments may stay on one line. With three or more put both
  braces and each assignment on separate lines.
- In multiline conditions put each sibling operand on its own line. Indent nested groups. When
  wrapping at an operator leave it at the end of the preceding line, preserving short-circuit order.
- Prefer overloads for distinct supported call forms over optional defaults. Exceptions include
  `CancellationToken cancellationToken = default`, caller-information parameters and justified
  compatibility requirements. Avoid speculative overloads.

## Method design and names

- Follow SLAP (Single Level of Abstraction Principle). Keep ordinary methods focused, usually
  around 10–15 lines. Extract cohesive steps without compressing statements or splitting a
  transaction, resource lifetime or cancellation flow to meet a line count.
- Use `nameof` for a C# identifier when its spelling matches the required format. Reference the
  semantically correct declaring type, even if another type has an identically named property.
  Preserve external contracts. Do not infer SQL identifiers from CLR names.
- Give business limits and special values meaningful named constants.

## Custom exceptions

- Every custom exception derives from `BaseException` directly or through an established domain
  base. `BaseException` itself is the root derived from `Exception`. Respect dependency direction
  when choosing the owner of the exception.
- Provide paired public constructors with identical domain arguments. The second appends
  `Exception? innerException` and forwards it to `base(message, innerException)`. Prefer delegating
  from the first with `null` so the message and domain properties are initialized once.
- When creating a custom exception in a `catch`, always pass the caught exception as the cause.
  To propagate the original unchanged, use `throw;`.

## Argument style

- Use solution-level `resharper_csharp_arguments_*` preferences only where the following rules
  leave a choice. Argument naming never changes the parameter and argument layout rules.
- When positional arguments are preferred, do not add redundant argument names such as `cancellationToken: cancellationToken`; pass `cancellationToken` positionally.
- Keep named arguments only when needed to skip optional parameters or select the intended overload.

## Source files

- Place every class and enum in its own `.cs` file. Name the file exactly after the class or enum it contains.

## Folder naming

- Use plural names for folders that contain domain types or DTOs: `Accounts`, `Groups`, `Categories`, `CurrencyRates`, `Transactions`, and `LocalConfigs`.
- Match namespace segments to the plural folder names. Keep individual type and file names singular, such as `Groups/GroupInfo.cs`.
- Structural or role names such as `Base` are not domain collection names and do not need artificial pluralization.
- Apply this convention when creating or explicitly renaming folders; do not rename unrelated existing folders.

## Comments and XML documentation

- Use XML documentation only; do not add ordinary line, block, or property comments.
- Put all XML documentation content inside a single `<summary>` element. Do not use `<remarks>` or other XML documentation elements.
- Limit each XML documentation line to **130 columns**, including indentation, the `/// ` prefix
  and XML tags. Count spaces from the start of the line and expand tabs to four-column stops.
  With four spaces of indentation, `/// ` leaves 122 columns for text on a line without tags.
  Wrap at a word boundary before exceeding the limit. Start each continuation line with the
  same indentation and `/// `. Check the final width after formatting.
- Add medium-detail XML documentation to every class and enum (about 8-12 lines), covering responsibility, lifecycle, important relationships, and exclusions.
- Add method-level XML documentation only to public methods declared by service interfaces. An interface method without an explicit accessibility modifier is implicitly public and must be documented.
- State the service operation and where its result is used. Do not document individual parameters or return values.
- Do not add XML documentation to service implementation methods, including public implementation methods.
- Method names must be self-documenting. Do not use XML documentation to compensate for an unclear method name.

## Existing guideline violations

- Apply these rules to declarations being generated or directly changed for the requested task. A containing type is not directly changed merely because one of its members is changed.
- When existing code outside the requested change violates these guidelines, report the violation as a remark to the user or in review output. Do not add a source-code comment for the remark.
- Do not fix, reformat, rename, or refactor such code without explicit instructions. Treat the existing violation as a potentially intentional exception.
