using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace DustInTheWind.Switchboard;

/// <summary>
/// Finds plug-ins in the .dll files of a directory. Each file holding plug-ins is loaded in a load context of its own,
/// with its dependencies, while the assemblies the application has, the plug-ins' interface among them, are shared.
/// </summary>
public static class PluginLoader
{
	private static readonly EnumerationOptions DllSearchOptions = new()
	{
		MatchType = MatchType.Simple,
		MatchCasing = MatchCasing.CaseInsensitive,
		RecurseSubdirectories = false
	};

	/// <summary>
	/// Finds the plug-ins of type <typeparamref name="T"/>: the public, concrete classes implementing it, in the .dll
	/// files directly in the directory, not in its subdirectories.
	/// </summary>
	/// <remarks>
	/// A file is loaded only if its assembly references <typeparamref name="T"/>'s, which a plug-in does when it
	/// implements <typeparamref name="T"/> itself. The other files are skipped unloaded: those that are not .NET
	/// assemblies, the plug-ins' dependencies, and copies of the application's own assemblies.
	/// </remarks>
	/// <param name="directory">
	/// The directory: absolute, or relative to the application's directory (<see cref="AppContext.BaseDirectory"/>),
	/// not to the working directory.
	/// </param>
	/// <returns>The plug-ins' types, by their files' names, then in the order their assembly lists them.</returns>
	/// <exception cref="PluginException">The directory does not exist, or a file holding plug-ins fails to load.</exception>
	public static IReadOnlyList<Type> Load<T>(string directory)
		where T : class
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(directory);

		string fullDirectory = Path.GetFullPath(directory, AppContext.BaseDirectory);
		if (!Directory.Exists(fullDirectory))
			throw new PluginException($"The plug-ins directory does not exist: {fullDirectory}");

		string interfaceAssemblyName = typeof(T).Assembly.GetName().Name!;
		List<Type> pluginTypes = [];

		IEnumerable<string> filePaths = Directory.EnumerateFiles(fullDirectory, "*.dll", DllSearchOptions)
			.Order(StringComparer.Ordinal);

		foreach (string filePath in filePaths)
			pluginTypes.AddRange(FindPluginTypes<T>(filePath, interfaceAssemblyName));

		return pluginTypes;
	}

	private static List<Type> FindPluginTypes<T>(string filePath, string interfaceAssemblyName)
	{
		try
		{
			if (!MayHoldPlugins(filePath, interfaceAssemblyName))
				return [];

			PluginLoadContext loadContext = new(filePath);
			Assembly assembly = loadContext.LoadFromAssemblyPath(filePath);

			return assembly.GetExportedTypes()
				.Where(x => x.IsConcreteImplementationOf(typeof(T)))
				.ToList();
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or BadImageFormatException or TypeLoadException)
		{
			throw new PluginException($"The plug-ins file failed to load: {filePath}", exception);
		}
	}

	// Reads the file's metadata without loading it.
	private static bool MayHoldPlugins(string filePath, string interfaceAssemblyName)
	{
		using FileStream stream = File.OpenRead(filePath);
		using PEReader peReader = new(stream);

		if (!IsAssembly(peReader))
			return false;

		MetadataReader metadataReader = peReader.GetMetadataReader();

		bool referencesInterface = metadataReader.AssemblyReferences
			.Select(x => metadataReader.GetString(metadataReader.GetAssemblyReference(x).Name))
			.Contains(interfaceAssemblyName, StringComparer.OrdinalIgnoreCase);

		if (!referencesInterface)
			return false;

		AssemblyName assemblyName = metadataReader.GetAssemblyDefinition().GetAssemblyName();
		return PluginLoadContext.LoadFromApplication(assemblyName) is null;
	}

	private static bool IsAssembly(PEReader peReader)
	{
		try
		{
			return peReader.HasMetadata && peReader.GetMetadataReader().IsAssembly;
		}
		catch (BadImageFormatException)
		{
			return false;
		}
	}
}