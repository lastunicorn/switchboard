namespace DustInTheWind.Switchboard;

/// <summary>
/// Names a plug-in, so that it can be created by its name. A plug-in without it is named after its class. The name is
/// not inherited: a class derived from a named plug-in is named after its own class, unless it carries one too.
/// </summary>
/// <param name="name">The plug-in's name, unique among the plug-ins of the same type, ignoring case.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PluginAttribute(string name) : Attribute
{
	/// <summary>
	/// The plug-in's name.
	/// </summary>
	public string Name { get; } = name;
}