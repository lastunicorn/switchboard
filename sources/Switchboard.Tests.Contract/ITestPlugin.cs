namespace DustInTheWind.Switchboard.Tests.Contract;

/// <summary>
/// The interface the plug-ins of the tests implement. The tests and the plug-ins share it, as an application shares the
/// interface of its plug-ins with them.
/// </summary>
public interface ITestPlugin
{
	/// <summary>
	/// A text telling where the plug-in's code comes from.
	/// </summary>
	string Greet();
}