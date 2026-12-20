# Deploying plug-ins with the build

An application that uses Switchboard loads its plug-ins from a directory, by default `plugins/`, beside its executable. When the plug-ins are built in the same solution as the application, its build can copy them there. Then the application finds them after `dotnet build`, `dotnet run` and `dotnet publish`, and a plug-in needs no step of its own to be deployed.

This guide sets that up with MSBuild, step by step.

## The example

The names below stand for yours:

| Project              | What it is                                                                             |
| -------------------- | -------------------------------------------------------------------------------------- |
| `MyApp`              | The application: the executable, which loads the plug-ins                              |
| `MyApp.Contract`     | The interface the plug-ins implement, `IMyPlugin`, which the application references    |
| `MyApp.Plugins`      | A project of plug-ins                                                                  |
| `MyApp.Plugins.More` | Another one, to show that the steps hold for several                                   |

After the build, the application's directory looks like this:

```
MyApp/bin/Debug/net10.0/
	MyApp.dll
	MyApp.Contract.dll
	DustInTheWind.Switchboard.dll
	...
	plugins/
		MyApp.Plugins.dll
		MyApp.Plugins.deps.json
		MyApp.Plugins.pdb
		MyApp.Plugins.runtimeconfig.json
		MyApp.Plugins.More.dll
		...
		SomeLibrary.dll              a dependency of a plug-in, which the application does not have
```

The plug-ins are in `plugins/`, with their own dependencies. The assemblies they share with the application, its contract and Switchboard, are not.

## Step 1: make each plug-in project a plug-in

In each plug-in project:

```xml
<PropertyGroup>
	<EnableDynamicLoading>true</EnableDynamicLoading>
</PropertyGroup>
```

This copies the plug-in's NuGet dependencies into its output, which a class library does not do otherwise, and writes a `.runtimeconfig.json` file beside the `.deps.json` file that every project gets. Switchboard reads the `.deps.json` file to find the plug-in's dependencies.

## Step 2: keep the shared assemblies out of the plug-ins' output

A plug-in references the application's contract, to implement its interface, and Switchboard, for the `[Plugin("name")]` attribute. The application has both, and the plug-ins must use the application's copies: an interface loaded twice is two different types. Switchboard takes the application's copy whatever the plug-in ships, but a plug-in that ships none keeps `plugins/` free of files that are never loaded.

So reference them for compiling only. A project reference:

```xml
<ItemGroup>
	<ProjectReference Include="..\MyApp.Contract\MyApp.Contract.csproj" Private="false" ExcludeAssets="runtime" />
</ItemGroup>
```

A package reference, with its version unless the solution manages versions centrally:

```xml
<ItemGroup>
	<PackageReference Include="DustInTheWind.Switchboard" ExcludeAssets="runtime" />
</ItemGroup>
```

`Private="false"` keeps the referenced assembly out of the output. `ExcludeAssets="runtime"` does the same for the assemblies that come with it, and keeps them out of the `.deps.json` file. Any other package the plug-ins share with the application is referenced the same way.

Reference the plug-in's own dependencies as usual, so that they go into its output and are deployed with it.

## Step 3: build the plug-ins first, without referencing them

In the application's project, list the plug-in projects once, and reference them for the build order only:

```xml
<ItemGroup>
	<PluginProject Include="..\MyApp.Plugins\MyApp.Plugins.csproj" />
	<PluginProject Include="..\MyApp.Plugins.More\MyApp.Plugins.More.csproj" />

	<!-- Built first, but not referenced: the plug-ins are loaded from plugins/. -->
	<ProjectReference Include="@(PluginProject)" ReferenceOutputAssembly="false" />
</ItemGroup>
```

With `ReferenceOutputAssembly="false"`, the application does not compile against the plug-ins, and neither they nor their dependencies are copied beside it.

Do not reference them as usual. A plug-in copied beside the executable is one of the application's own assemblies. Switchboard then skips its copy in `plugins/`, so the plug-in is never found, and nothing reports it.

## Step 4: find the plug-ins' output

Still in the application's project, a target asks each plug-in project for the path of its assembly, and collects the files beside it:

```xml
<Target Name="GetPluginFiles">
	<MSBuild Projects="@(PluginProject)" Targets="GetTargetPath">
		<Output TaskParameter="TargetOutputs" ItemName="PluginAssembly" />
	</MSBuild>
	<ItemGroup>
		<PluginFile Include="%(PluginAssembly.RootDir)%(PluginAssembly.Directory)*.*" />
	</ItemGroup>
</Target>
```

Asking the project instead of writing `bin/Debug/...` keeps the right files when the configuration is `Release`, or when a project sets its own output path.

## Step 5: copy them into `plugins/` at each build

```xml
<Target Name="CopyPluginsToOutput" AfterTargets="CopyFilesToOutputDirectory" DependsOnTargets="GetPluginFiles">
	<Copy SourceFiles="@(PluginFile)" DestinationFolder="$(OutDir)plugins" SkipUnchangedFiles="true">
		<Output TaskParameter="DestinationFiles" ItemName="FileWrites" />
	</Copy>
</Target>
```

All the files go directly into `plugins/`, since Switchboard reads no subdirectory. `SkipUnchangedFiles` copies only what changed.

Adding the copied files to `FileWrites` records them as files the build writes. So `dotnet clean` deletes them, and the next build deletes those that a build no longer writes. That matters when a plug-in's assembly is renamed: its old files would stay otherwise, and Switchboard would find each of its plug-ins twice, and stop with a `PluginNameConflictException`.

The target runs right after the project's own files are copied to its output, because MSBuild saves its list of written files before the build ends. A target running after `Build` would add its files too late to be recorded.

## Step 6: copy them into `plugins/` at each publish

```xml
<Target Name="CopyPluginsToPublishDirectory" AfterTargets="Publish" DependsOnTargets="GetPluginFiles">
	<Copy SourceFiles="@(PluginFile)" DestinationFolder="$(PublishDir)plugins" SkipUnchangedFiles="true" />
</Target>
```

`dotnet publish` builds the plug-ins in the configuration it publishes, and this target copies them beside the published executable.

## Step 7: load the plug-ins from `plugins/`

In the application's composition root:

```csharp
services.AddPlugins<IMyPlugin>(options => options.Directory = "plugins");
```

A relative directory is read from the application's directory, not from the working directory, so the application finds its plug-ins wherever it is started from. `plugins` is the default, and any other name works, as long as the copy targets and the option agree.

## Step 8: check

```bash
dotnet build
ls MyApp/bin/Debug/net10.0/plugins
dotnet clean
ls MyApp/bin/Debug/net10.0/plugins
dotnet publish MyApp -c Release -o publish
ls publish/plugins
```

- After the build, `plugins/` holds each plug-in's `.dll`, `.pdb`, `.deps.json` and `.runtimeconfig.json`, and its own dependencies, but not the contract nor Switchboard.
- The application's directory holds none of the plug-ins, nor their dependencies.
- After the clean, `plugins/` is empty.
- After the publish, `publish/plugins/` holds the same files, built in `Release`.

## The application's project, all together

```xml
<Project Sdk="Microsoft.NET.Sdk">

	<PropertyGroup>
		<OutputType>Exe</OutputType>
		<TargetFramework>net10.0</TargetFramework>
	</PropertyGroup>

	<ItemGroup>
		<PackageReference Include="Switchboard.Setup.Microsoft" />
	</ItemGroup>

	<ItemGroup>
		<ProjectReference Include="..\MyApp.Contract\MyApp.Contract.csproj" />
	</ItemGroup>

	<ItemGroup>
		<PluginProject Include="..\MyApp.Plugins\MyApp.Plugins.csproj" />
		<PluginProject Include="..\MyApp.Plugins.More\MyApp.Plugins.More.csproj" />

		<!-- Built first, but not referenced: the plug-ins are loaded from plugins/. -->
		<ProjectReference Include="@(PluginProject)" ReferenceOutputAssembly="false" />
	</ItemGroup>

	<!-- The files of the plug-in projects' output, which go into plugins/ beside the executable. -->
	<Target Name="GetPluginFiles">
		<MSBuild Projects="@(PluginProject)" Targets="GetTargetPath">
			<Output TaskParameter="TargetOutputs" ItemName="PluginAssembly" />
		</MSBuild>
		<ItemGroup>
			<PluginFile Include="%(PluginAssembly.RootDir)%(PluginAssembly.Directory)*.*" />
		</ItemGroup>
	</Target>

	<!-- Recorded as files the build writes, so that dotnet clean deletes them. Recording them after the build would be too late. -->
	<Target Name="CopyPluginsToOutput" AfterTargets="CopyFilesToOutputDirectory" DependsOnTargets="GetPluginFiles">
		<Copy SourceFiles="@(PluginFile)" DestinationFolder="$(OutDir)plugins" SkipUnchangedFiles="true">
			<Output TaskParameter="DestinationFiles" ItemName="FileWrites" />
		</Copy>
	</Target>

	<Target Name="CopyPluginsToPublishDirectory" AfterTargets="Publish" DependsOnTargets="GetPluginFiles">
		<Copy SourceFiles="@(PluginFile)" DestinationFolder="$(PublishDir)plugins" SkipUnchangedFiles="true" />
	</Target>

</Project>
```

And a plug-in project:

```xml
<Project Sdk="Microsoft.NET.Sdk">

	<PropertyGroup>
		<TargetFramework>net10.0</TargetFramework>
		<EnableDynamicLoading>true</EnableDynamicLoading>
	</PropertyGroup>

	<ItemGroup>
		<!-- Shared with the application, so left out of the output. -->
		<PackageReference Include="DustInTheWind.Switchboard" ExcludeAssets="runtime" />
		<ProjectReference Include="..\MyApp.Contract\MyApp.Contract.csproj" Private="false" ExcludeAssets="runtime" />
	</ItemGroup>

	<ItemGroup>
		<!-- The plug-ins' own dependencies, deployed with them. -->
		<PackageReference Include="SomeLibrary" />
	</ItemGroup>

</Project>
```

## Limits

- **The plug-ins share one directory.** Two plug-in projects that depend on the same library copy it to the same file, and the last one copied wins. Keep such a library at one version in every plug-in, or move it to the application, which then shares it with them, as in step 2.
- **A publish adds to its directory, and removes nothing.** Publishing over an older publish keeps the old plug-ins: publish into an empty directory.
- **Plug-ins built elsewhere** need none of these steps: copy their files into `plugins/`, beside the executable. Built as in steps 1 and 2, they bring no copy of the shared assemblies.
