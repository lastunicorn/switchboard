namespace DustInTheWind.Switchboard.Tests.PluginDependency;

/// <summary>
/// A class of a plug-in's own dependency, which the application does not have. A plug-in derives from it, so that the
/// plug-in's file fails to load without it.
/// </summary>
public class Greeter
{
	/// <summary>
	/// The greeting, telling that it comes from the dependency.
	/// </summary>
	public string Greeting => "Hello from a dependency";
}