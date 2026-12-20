using DustInTheWind.Switchboard.Tests.Contract;

namespace DustInTheWind.Switchboard.Tests.Plugins;

/// <summary>
/// A plug-in without an attribute, so named after its class.
/// </summary>
public sealed class BetaPlugin : ITestPlugin
{
	/// <inheritdoc/>
	public string Greet()
	{
		return "Hello from Beta";
	}
}