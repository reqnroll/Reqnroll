# Rename Step

Renaming a step's text — from either the `.feature` file step line or the
C# `[Given("...")]`/`[When("...")]`/`[Then("...")]` attribute string —
updates every occurrence across the workspace: the attribute string in the
binding class, and every matching step in every `.feature` file.

```{note}
Rename can only rewrite an attribute argument that is a string literal. If the binding uses a
constant, `nameof(...)`, a concatenation or an interpolated string, the rename is refused. See
[Bindings that use constants or other non-literal arguments](../troubleshooting.md#bindings-that-use-constants-or-other-non-literal-arguments).
```

Only a step definition whose source file is part of the open solution or workspace can be
renamed. For one that comes from a referenced assembly (a DLL or NuGet package) whose source is
not on this machine, has no source information, or lies outside the solution, the rename is
refused and the reason is shown. Rename it in the project that declares it. When a step matches
several step definitions and only some of them can be renamed, the others are not offered.

A step definition written as a regular expression, such as `^I have (\d+) cukes$`, can be renamed
too. The step text written into `.feature` files is plain text, and
optional parts such as `cukes?` or `(?:green )?` keep the text the step already had. When you rename
by editing the step in the `.feature` file, the step definition keeps its anchors. If the rename
changes a part that has no plain-text form for one of the steps, the rename is refused with a
message naming that step, and nothing is changed.

::::{tab-set}

```{tab-item} Visual Studio
:sync: vs

Place the cursor on the step (in a `.feature` file) or the attribute string
(in a `.cs` file) and invoke the standard **Rename** gesture (F2). This
handles the common, unambiguous case directly.

**Renaming from the feature file**

![Renaming a step from the .feature file in Visual Studio](rename-step/rename-step-vs-feature.gif)

**Renaming from the binding expression**

![](rename-step/rename-step-vs-cs.gif)

**Renaming an ambiguously bound step**

If a binding method has more than one candidate attribute, use
right-click → **Rename Step...** (in the Reqnroll group of the editor context menu) instead — it opens a dialog with a
picker to choose which binding to rename.

![](rename-step/rename-step-vs-picker.gif)

**Read-only files**

If the rename needs to change files that are read-only (for example, not checked out from
source control), Visual Studio asks about all of them at once before changing anything. If you
decline, or the files cannot be made writable, nothing is renamed and a dialog explains why.
```

```{tab-item} VS Code
:sync: vscode

Place the cursor on the step (in a `.feature` file) or on the attribute string (in a `.cs`
file) and press **F2**. You can also use right-click → **Reqnroll: Rename Step...** or the
Command Palette in either file type.

**Renaming from the feature file**

![](rename-step/rename-step-vscode-feature.gif)

**Renaming from the binding expression**

![](rename-step/rename-step-vscode-cs.gif)

**Renaming an ambiguously bound step**

If the step matches more than one candidate binding attribute, a Quick Pick asks which one you
mean before the rename prompt appears.

If the language server rejects the rename for a reason you can fix (for example a changed
parameter count), the reason is shown in a modal dialog.
```

```{tab-item} Rider
:sync: rider

- **On the `.feature` step line:** press **Shift+F6**, or right-click →
  **Reqnroll: Rename Step...**. Rider's own **Rename** from the Refactor menu or the context menu
  does the same thing there: it renames the step and its step definition.
- **On the C# attribute:** right-click → **Reqnroll: Rename Step...** — it sits
  in the Reqnroll group of the context menu, set off by separators from Rider's
  native "Rename" entry, and the `Reqnroll: ` prefix marks it as ours, since
  native Shift+F6 stays bound to ordinary C# symbol rename here.

Both surfaces handle disambiguation via a picker when the binding has more
than one candidate attribute.

**Renaming from the feature file**

![](rename-step/rename-step-rider-feature.gif)

**Renaming from the binding expression**

![](rename-step/rename-step-rider-cs.gif)

**Renaming an ambiguously bound step**

![](rename-step/rename-step-rider-picker.gif)
```

::::
