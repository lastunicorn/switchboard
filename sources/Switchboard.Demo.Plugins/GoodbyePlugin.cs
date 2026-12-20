using DustInTheWind.Switchboard.Demo.Contract;

namespace DustInTheWind.Switchboard.Demo.Plugins;

/// <summary>
/// A dummy plug-in that says goodbye.
/// </summary>
[Plugin("goodbye")]
public sealed class GoodbyePlugin : IDemoPlugin
{
	/// <inheritdoc/>
	public void Run()
	{
		Console.WriteLine("Goodbye from the goodbye plug-in!");
	}
}