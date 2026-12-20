using DustInTheWind.Switchboard.Demo.Contract;

namespace DustInTheWind.Switchboard.Demo.Plugins;

/// <summary>
/// A dummy plug-in that says hello.
/// </summary>
[Plugin("hello")]
public sealed class HelloPlugin : IDemoPlugin
{
	/// <inheritdoc/>
	public void Run()
	{
		Console.WriteLine("Hello from the hello plug-in!");
	}
}