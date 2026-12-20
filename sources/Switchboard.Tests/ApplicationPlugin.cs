using DustInTheWind.Switchboard.Tests.Contract;

namespace DustInTheWind.Switchboard.Tests;

/// <summary>
/// A plug-in of the application itself, the tests' assembly. A copy of that assembly left among the plug-in files would
/// show it, if the loader loaded the copy.
/// </summary>
public sealed class ApplicationPlugin : ITestPlugin
{
	/// <inheritdoc/>
	public string Greet()
	{
		return "Hello from the application";
	}
}