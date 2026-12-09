# Upgrading

Each IDE shows a first-run "what's new" experience the first time you open
it after a fresh install or an upgrade to a new version — the extension
distinguishes "first install" from "upgrade" so you're not shown the same
welcome content on every update.

* **Visual Studio** — after an update the dialog lists only what changed
  since the version you had before, not the whole release history.
* **VS Code** — a native [Walkthrough](https://code.visualstudio.com/api/ux-guidelines/walkthroughs)
  is shown.
* **Rider** — the plugin's own change-notes panel ("What's New") is shown.

![The "What's New" panel Visual Studio shows after an upgrade](upgrading/upgrading-vs.png)

## Release notes

The authoritative, always-up-to-date changelog for all three IDEs is the
[`CHANGELOG.md`](https://github.com/reqnroll/Reqnroll.IdeSupport/blob/main/CHANGELOG.md) file in
the repository; every entry names the IDE it applies to and links the issue or pull request
that shipped it. The
[Reqnroll.IdeSupport GitHub Releases page](https://github.com/reqnroll/Reqnroll.IdeSupport/releases)
lists the releases. Each IDE also surfaces a version-appropriate subset natively:

* **Visual Studio** — the "What's New" panel above.
* **VS Code** — the Walkthrough, or the Marketplace listing's "Version
  History" / Changelog tab.
* **Rider** — the plugin's own change-notes panel, or the JetBrains
  Marketplace listing's changelog tab.

If a native panel seems out of date or you want the full history, check
GitHub Releases directly.
