# Switchboard

[![GitHub Repo](https://img.shields.io/badge/github-repo-blue?logo=github)](https://github.com/lastunicorn/switchboard) [![GitHub Build](https://img.shields.io/github/actions/workflow/status/lastunicorn/switchboard/build-master.yml?logo=github)](https://github.com/lastunicorn/switchboard/actions/workflows/build-master.yml) [![NuGet Version](https://img.shields.io/nuget/v/DustInTheWind.Switchboard?logo=nuget)](https://www.nuget.org/packages/DustInTheWind.Switchboard) [![NuGet Downloads](https://img.shields.io/nuget/dt/DustInTheWind.Switchboard?logo=nuget)](https://www.nuget.org/packages/DustInTheWind.Switchboard)

`Switchboard` is a .NET library that helps you create plug-ins in C#.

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

### a) Create a plug-in

The plug-in interface in a common assembly:

```csharp
using DustInTheWind.Switchboard;

// The contract, in an assembly that the application and the plug-ins share.
public interface IGreeter
{
	void Greet();
}
```

The plug-in built in its own assembly. Copy its output into `plugins/` as [Deploying plug-ins with the build](doc/deploying-plugins.md) describes:

```csharp
using DustInTheWind.Switchboard;

// A plug-in, in an assembly of its own.
[Plugin("hello")]
public class HelloGreeter : IGreeter
{
	public void Greet() => Console.WriteLine("Hello!");
}
```

### b) Load and Execute a plug-in

In the main application:

```csharp
// The application: loads the plug-ins from plugins/, beside its executable, and creates one by its name.
IReadOnlyList<Type> pluginTypes = PluginLoader.Load<IGreeter>("plugins");
PluginFactory<IGreeter> pluginFactory = new(pluginTypes);

IGreeter? greeter = pluginFactory.Create("hello");
greeter?.Greet();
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
