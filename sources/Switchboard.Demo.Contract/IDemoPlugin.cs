namespace DustInTheWind.Switchboard.Demo.Contract;

/// <summary>
/// The interface the demo's plug-ins implement. The demo and the plug-ins share it, as an application shares the
/// interface of its plug-ins with them.
/// </summary>
public interface IDemoPlugin
{
	/// <summary>
	/// Does the plug-in's work: writes a message to the console.
	/// </summary>
	void Run();
}