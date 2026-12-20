# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`Switchboard` is a .NET library that helps you create plug-ins in C#. `PluginLoader` loads the plug-in types from a directory, and `PluginFactory<T>` creates a plug-in by its name. It is published on nuget.org as `Switchboard`; the assembly names and namespaces start with `DustInTheWind.`.

The solution `Switchboard.slnx` has these projects under `sources/`:

- `Switchboard`: the library, the only project the publish workflow packs. Targets `net8.0`.
- `Switchboard.Setup.Microsoft`: `AddPlugins<T>`, which registers the plug-ins in the Microsoft dependency injection container. Targets `net8.0`.
- `Switchboard.Demo`: a console app that loads the plug-ins of `Switchboard.Demo.Plugins`, which implement the interface in `Switchboard.Demo.Contract`. Targets `net10.0`.
- `Switchboard.Tests`: the tests (xunit v3). `Switchboard.Tests.Plugins`, `Switchboard.Tests.Contract` and `Switchboard.Tests.PluginDependency` are the plug-ins they load, their interface and a dependency of theirs.

## Commands

```bash
dotnet build Switchboard.slnx -c Release
dotnet test Switchboard.slnx -c Release --no-build
dotnet run --project sources/Switchboard.Demo -- goodbye
```

## Documentation

- [doc/code-conventions.md](doc/code-conventions.md): the C# conventions, imported at the end of this file.
- [doc/deploying-plugins.md](doc/deploying-plugins.md): copying the plug-ins into `plugins/` at build and publish, as the demo does.
- [doc/why-switchboard.md](doc/why-switchboard.md): where the name comes from.

## Changelog

Every change gets an entry under `## Unreleased` at the top of `CHANGELOG.md`, in the same commit as the change. An entry is a list item that starts with its tag:

- `[new]`: a new feature
- `[change]`: changed behavior
- `[bugfix]`: a bug fix
- `[delete]`: a removed feature
- `[none]`: a change outside the code (build, CI, docs)

For example: `- [bugfix] Loading a missing file returns NotFound instead of throwing.` A long entry continues on the next lines, indented with 2 spaces.

Don't rename the `Unreleased` section or edit `releasenotes.txt`: the `dotnet-lib-release` skill does both at release time.

@doc/code-conventions.md
