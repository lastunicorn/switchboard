using DustInTheWind.Switchboard.Tests.Contract;

namespace DustInTheWind.Switchboard.Tests.Plugins;

/// <summary>
/// Not a plug-in: the loader takes the public classes only.
/// </summary>
internal sealed class InternalPlugin : ITestPlugin
{
	/// <inheritdoc/>
	public string Greet()
	{
		return "Hello from an internal class";
	}
}