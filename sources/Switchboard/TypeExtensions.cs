using System.Reflection;

namespace DustInTheWind.Switchboard;

/// <summary>
/// What the factory and the loader read from a type to treat it as a plug-in.
/// </summary>
internal static class TypeExtensions
{
	/// <summary>
	/// Whether the type is a class that can be created as a <paramref name="pluginType"/>: not abstract, and not a
	/// generic type left open.
	/// </summary>
	public static bool IsConcreteImplementationOf(this Type type, Type pluginType)
	{
		return type is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false }
			&& type.IsAssignableTo(pluginType);
	}

	/// <summary>
	/// The plug-in's name: the one its <see cref="PluginAttribute"/> gives, or its class's name without one.
	/// </summary>
	public static string GetPluginName(this Type type)
	{
		PluginAttribute? pluginAttribute = type.GetCustomAttribute<PluginAttribute>();
		return pluginAttribute is null
			? type.Name
			: pluginAttribute.Name;
	}

	/// <summary>
	/// The type's full name, with the file it was loaded from, for error messages.
	/// </summary>
	public static string Describe(this Type type)
	{
		Assembly assembly = type.Assembly;
		string source = string.IsNullOrEmpty(assembly.Location)
			? assembly.GetName().Name ?? string.Empty
			: assembly.Location;

		return $"{type.FullName} ({source})";
	}
}