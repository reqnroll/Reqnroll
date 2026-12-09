# Go to Step Definition

With the cursor on a step in a `.feature` file, **Go to Definition** (F12,
or Ctrl+Click / Cmd+Click) jumps to the matching `[Given]`/`[When]`/`[Then]`
method in the C# binding class. If more than one binding matches
(ambiguous), a picker lists the candidates.

```{note}
While you edit a `.cs` file, binding attributes are read from the source text alone, and only
string-literal arguments are understood. A binding written as `[Given(Texts.Login)]` is not
matched on the constant's value, so steps can link to the wrong binding or to none. See
[Bindings that use constants or other non-literal arguments](../troubleshooting.md#bindings-that-use-constants-or-other-non-literal-arguments).
```

:::{tab-set}

```{tab-item} Visual Studio
:sync: vs

![](go-to-definition/go-to-definition-vs.gif)
```

```{tab-item} VS Code
:sync: vscode

![](go-to-definition/go-to-definition-vscode.gif)
```

```{tab-item} Rider
:sync: rider

![](go-to-definition/go-to-definition-rider.gif)
```

:::

## Step definitions in a referenced assembly

A step definition can come from a binding assembly that your solution does not build: a DLL or
a NuGet package named in `bindingAssemblies` in `reqnroll.json`. When its source is not on this
machine, **Visual Studio** still opens it, through Source Link, embedded source or decompilation,
as allowed by its C# navigation options (*Enable navigation to Source Link and Embedded sources*,
*Enable navigation to decompiled sources*). The project must reference the same version of the
assembly that was loaded when the bindings were discovered. If Visual Studio cannot open the
method, the status bar says so; rebuild the project, or enable navigation to decompiled sources.

VS Code and Rider cannot open such a step definition yet; VS Code reports that its source is not
on this machine.
