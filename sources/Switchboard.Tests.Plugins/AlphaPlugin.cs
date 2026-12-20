using DustInTheWind.Switchboard.Tests.Contract;
using DustInTheWind.Switchboard.Tests.PluginDependency;

namespace DustInTheWind.Switchboard.Tests.Plugins;

/// <summary>
/// A plug-in named by its attribute, which derives from a class of its own dependency.
/// </summary>
[Plugin("alpha")]
public sealed class AlphaPlugin : Greeter, ITestPlugin
{
	/// <inheritdoc/>
	public string Greet()
	{
		return Greeting;
	}
}