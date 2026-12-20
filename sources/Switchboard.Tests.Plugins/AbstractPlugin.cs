using DustInTheWind.Switchboard.Tests.Contract;

namespace DustInTheWind.Switchboard.Tests.Plugins;

/// <summary>
/// Not a plug-in: it cannot be created.
/// </summary>
public abstract class AbstractPlugin : ITestPlugin
{
	/// <inheritdoc/>
	public abstract string Greet();
}