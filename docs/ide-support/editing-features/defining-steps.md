# Defining Steps

When a step in a `.feature` file has no matching binding, a quick-fix /
code action **"Define missing step"** (or **"Define all missing steps in
file"** when more than one step is undefined) appears — the lightbulb in
VS Code and Visual Studio, Alt+Enter in Rider. Activating it generates stub
binding methods with method signatures and parameter types inferred from
the step text.

## Where the generated method goes

If any existing step definition file in the project already has bindings
matched to steps in the same feature, that's offered as the default
target — the new method is **appended** to that file. When more than one
existing file already covers steps in the feature, each option is offered
as a separate action, with the target file named in the action title
(e.g. *"Define missing step → CalculatorSteps.cs"*).

There is always also a *"→ new file"* option that creates a fresh
`<FeatureName>StepDefinitions.cs`. Its title shows where the file will be
created, relative to the project (e.g. *"Define missing step → new file
StepDefinitions/PriceCalculationStepDefinitions.cs"*). The folder is:

1. the project's `StepDefinitions/` folder, if it exists;
2. otherwise the folder of the best-matching existing file, if there is one;
3. otherwise the folder that already holds the most step definition files;
4. otherwise a `StepDefinitions/` folder next to the feature file, if it
   exists, or the feature file's own folder.

If a file with that name already exists, a number is added (`…StepDefinitions2.cs`).
The namespace follows the folder, starting from the project's default namespace (its
`RootNamespace`, which can differ from the project name). The new file uses a file-scoped namespace
(`namespace MyProject.StepDefinitions;`) when the `.editorconfig` that applies to it sets
`csharp_style_namespace_declarations = file_scoped` (a severity suffix such as
`file_scoped:suggestion` is fine), and a block-scoped namespace otherwise.

## Copying the step definition to the clipboard

If you'd rather paste the generated code yourself, each group of options
ends with a copy action that puts the generated method on the clipboard
instead of changing any file:

* **"Copy missing step definition to clipboard"**, when one step is undefined
* **"Copy step definition to clipboard: \<step text\>"**, for the step under
  the cursor
* **"Copy all missing step definitions to clipboard"**, for every undefined
  step in the file

Only the method is copied: its attribute, signature and body, indented to sit
inside a class, with a blank line between methods when there is more than one.
No class, namespace or `using` lines are included, and no file is created or
changed. Paste it into whichever step definition class you choose.

## Sync vs. async skeleton style

The generated method's sync/async style — and whether it uses a regular
expression or a Cucumber Expression attribute — comes from the project's
configured
[`trace.stepDefinitionSkeletonStyle`](https://docs.reqnroll.net/latest/installation/configuration.html#trace)
setting in `reqnroll.json` (`CucumberExpressionAttribute` by default; see
also the
[step-matching styles reference](https://docs.reqnroll.net/latest/automation/step-definitions.html#step-matching-styles-rules)
for what each value produces). The LSP does not infer style from the
sync/async convention already used by sibling bindings in the target
class or file — it always follows this one project-wide setting.

```{admonition} Order of the offered options
:class: note

In every IDE the default option (appending to an existing step definition
file, when there is one) is listed first and the copy-to-clipboard options
last. In Visual Studio any other options between them are listed
alphabetically by title.
```

:::{tab-set}

```{tab-item} Visual Studio
:sync: vs

![](defining-steps/defining-steps-vs.gif)
```

```{tab-item} VS Code
:sync: vscode

![](defining-steps/defining-steps-vscode.gif)
```

```{tab-item} Rider
:sync: rider

![](defining-steps/defining-steps-rider.gif)
```

:::


See also [New Project / Item Templates](../new-project-templates.md) for
scaffolding a brand-new `.feature` file or step definitions class (as
opposed to a single missing step).
