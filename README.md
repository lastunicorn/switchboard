# Switchboard

[![GitHub Repo](https://img.shields.io/badge/github-repo-blue?logo=github)](https://github.com/lastunicorn/switchboard) [![GitHub Build](https://img.shields.io/github/actions/workflow/status/lastunicorn/switchboard/build-master.yml?logo=github)](https://github.com/lastunicorn/switchboard/actions/workflows/build-master.yml) [![NuGet Version](https://img.shields.io/nuget/v/DustInTheWind.Switchboard?logo=nuget)](https://www.nuget.org/packages/DustInTheWind.Switchboard) [![NuGet Downloads](https://img.shields.io/nuget/dt/DustInTheWind.Switchboard?logo=nuget)](https://www.nuget.org/packages/DustInTheWind.Switchboard)

`Switchboard` is a .NET library that helps you create plug-ins in C#.

{Optional: one sentence about the external system or context the library integrates with, with a link.}

## Installation

Package Manager:

```powershell
Install-Package DustInTheWind.Switchboard
```

.NET CLI:

```bash
dotnet add package DustInTheWind.Switchboard
```

## Runtime Requirements

- Library target framework: `.NET 8.0` (`net8.0`)

## Features

- **{Feature 1}** - {brief description}
- **{Feature 2}** - {brief description}

## Quick Start

{One or more sub-sections showing the most common usage scenario, step by step.}

```csharp
// Minimal working example
```

## Demo Project

The repository includes a sample CLI project in `sources/Switchboard.Demo` that demonstrates:

- loading the plug-ins of `sources/Switchboard.Demo.Plugins`, which its build copies into `plugins/` beside the executable, as [Deploying plug-ins with the build](doc/deploying-plugins.md) describes
- listing their names, and running the one named on the command line (`hello` by default):

```bash
dotnet run --project sources/Switchboard.Demo -- goodbye
```

You can use this project as a reference implementation.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
