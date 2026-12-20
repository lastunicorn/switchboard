using System.Reflection;
using System.Runtime.Loader;

namespace DustInTheWind.Switchboard;

/// <summary>
/// The load context of one plug-in file. The assemblies the application has are taken from the application, so that
/// the plug-ins implement the very interface it asks for, and are named by the very <see cref="PluginAttribute"/> it
/// reads. The others are the plug-in's own dependencies, found through its .deps.json file, or beside it without one.
/// </summary>
/// <param name="pluginPath">The full path of the plug-in file.</param>
internal sealed class PluginLoadContext(string pluginPath) : AssemblyLoadContext(Path.GetFileName(pluginPath))
{
	private readonly AssemblyDependencyResolver dependencyResolver = new(pluginPath);

	/// <inheritdoc/>
	protected override Assembly? Load(AssemblyName assemblyName)
	{
		Assembly? applicationAssembly = LoadFromApplication(assemblyName);
		if (applicationAssembly is not null)
			return applicationAssembly;

		string? assemblyPath = dependencyResolver.ResolveAssemblyToPath(assemblyName);
		return assemblyPath is null
			? null
			: LoadFromAssemblyPath(assemblyPath);
	}

	/// <summary>
	/// The application's own version of the assembly, from the default load context, loaded there if it was not yet.
	/// The version asked for is ignored: a plug-in built against a newer version gets the application's, rather than a
	/// copy of its own that would make its types foreign to the application. Asking the runtime holds however the
	/// application is published, which a list of its files would not.
	/// </summary>
	/// <returns>The assembly, or <c>null</c> when the application does not have it.</returns>
	public static Assembly? LoadFromApplication(AssemblyName assemblyName)
	{
		try
		{
			return Default.LoadFromAssemblyName(new AssemblyName(assemblyName.Name!));
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	/// <inheritdoc/>
	protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
	{
		string? libraryPath = dependencyResolver.ResolveUnmanagedDllToPath(unmanagedDllName);
		return libraryPath is null
			? IntPtr.Zero
			: LoadUnmanagedDllFromPath(libraryPath);
	}
}