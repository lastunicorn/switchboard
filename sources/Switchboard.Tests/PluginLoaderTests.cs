using System.Runtime.Loader;
using DustInTheWind.Switchboard.Tests.Contract;

namespace DustInTheWind.Switchboard.Tests;

/// <summary>
/// Tests of <see cref="PluginLoader"/>, on the plug-ins of the fixture project, which the build copies into
/// <c>plugins/</c> beside the tests. A test that needs other files builds them in a directory of its own.
/// </summary>
public sealed class PluginLoaderTests : IDisposable
{
	private const string PluginsFileName = "DustInTheWind.Switchboard.Tests.Plugins.dll";
	private const string PluginDependencyFileName = "DustInTheWind.Switchboard.Tests.PluginDependency.dll";

	private static readonly string FixturePluginsDirectory = Path.Combine(AppContext.BaseDirectory, "plugins");

	private readonly string directory = Directory.CreateTempSubdirectory("switchboard-tests-").FullName;

	[Fact]
	public void FindsThePublicConcreteImplementationsOfTheInterface()
	{
		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(FixturePluginsDirectory);

		string[] expected = ["AlphaPlugin", "BetaPlugin"];
		Assert.Equal(expected, pluginTypes.Select(x => x.Name).Order());
	}

	[Fact]
	public void LoadsEachFileInALoadContextOfItsOwn()
	{
		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(FixturePluginsDirectory);

		AssemblyLoadContext? loadContext = AssemblyLoadContext.GetLoadContext(pluginTypes[0].Assembly);
		Assert.NotNull(loadContext);
		Assert.NotSame(AssemblyLoadContext.Default, loadContext);
	}

	[Fact]
	public void LoadsTheDependenciesOfAPlugin()
	{
		PluginFactory<ITestPlugin> pluginFactory = new(PluginLoader.Load<ITestPlugin>(FixturePluginsDirectory));

		ITestPlugin? plugin = pluginFactory.Create("alpha");

		Assert.NotNull(plugin);
		Assert.Equal("Hello from a dependency", plugin.Greet());
	}

	[Fact]
	public void ReadsARelativeDirectoryFromTheApplicationsDirectory()
	{
		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>("plugins");

		Assert.Equal(2, pluginTypes.Count);
	}

	[Fact]
	public void ThrowsForAMissingDirectory()
	{
		string missingDirectory = Path.Combine(directory, "missing");

		PluginException exception = Assert.Throws<PluginException>(() => PluginLoader.Load<ITestPlugin>(missingDirectory));

		Assert.Contains(missingDirectory, exception.Message);
	}

	[Fact]
	public void SkipsAFileThatIsNotADotNetAssembly()
	{
		CopyFixturePlugins(directory);
		File.WriteAllText(Path.Combine(directory, "native.dll"), "Not a .NET assembly");

		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(directory);

		Assert.Equal(2, pluginTypes.Count);
	}

	private static void CopyFixturePlugins(string destinationDirectory, params string[] excludedFileNames)
	{
		foreach (string filePath in Directory.EnumerateFiles(FixturePluginsDirectory))
		{
			string fileName = Path.GetFileName(filePath);
			if (!excludedFileNames.Contains(fileName))
				File.Copy(filePath, Path.Combine(destinationDirectory, fileName));
		}
	}

	[Fact]
	public void SkipsAnAssemblyThatDoesNotReferenceTheInterfacesAssembly()
	{
		File.Copy(Path.Combine(FixturePluginsDirectory, PluginDependencyFileName), Path.Combine(directory, PluginDependencyFileName));

		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(directory);

		Assert.Empty(pluginTypes);
		Assert.DoesNotContain(AssemblyLoadContext.All, x => x.Name == PluginDependencyFileName);
	}

	[Fact]
	public void SkipsACopyOfAnAssemblyOfTheApplication()
	{
		CopyApplicationAssembly(typeof(ApplicationPlugin));
		CopyApplicationAssembly(typeof(ITestPlugin));

		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(directory);

		Assert.Empty(pluginTypes);
	}

	private void CopyApplicationAssembly(Type type)
	{
		string filePath = type.Assembly.Location;
		File.Copy(filePath, Path.Combine(directory, Path.GetFileName(filePath)));
	}

	[Fact]
	public void TakesTheApplicationsAssembliesRatherThanTheCopiesBesideAPlugin()
	{
		// Without its .deps.json, a plug-in's dependencies are looked for beside it, where the copy of the interface's
		// assembly is: a plug-in loading it would implement an interface foreign to the application, and be missed.
		CopyFixturePlugins(directory, "DustInTheWind.Switchboard.Tests.Plugins.deps.json");
		CopyApplicationAssembly(typeof(ITestPlugin));

		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(directory);

		Assert.Equal(2, pluginTypes.Count);
	}

	[Fact]
	public void SkipsTheSubdirectories()
	{
		string subdirectory = Directory.CreateDirectory(Path.Combine(directory, "sub")).FullName;
		CopyFixturePlugins(subdirectory);

		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(directory);

		Assert.Empty(pluginTypes);
	}

	[Fact]
	public void ThrowsForAPluginFileWhoseDependencyIsMissing()
	{
		CopyFixturePlugins(directory, PluginDependencyFileName);

		PluginException exception = Assert.Throws<PluginException>(() => PluginLoader.Load<ITestPlugin>(directory));

		Assert.Contains(PluginsFileName, exception.Message);
	}

	[Fact]
	public void FindsTheSamePluginInTwoFilesSoThatTheFactoryRefusesThem()
	{
		CopyFixturePlugins(directory);
		File.Copy(Path.Combine(directory, PluginsFileName), Path.Combine(directory, "Copy.dll"));
		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<ITestPlugin>(directory);

		PluginNameConflictException exception = Assert.Throws<PluginNameConflictException>(() =>
			new PluginFactory<ITestPlugin>(pluginTypes));

		Assert.Equal("alpha", exception.Name);
	}

	/// <summary>
	/// Deletes the test's directory. Where the system locks the files of loaded assemblies, as Windows does, it stays.
	/// </summary>
	public void Dispose()
	{
		try
		{
			Directory.Delete(directory, true);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
		}
	}
}