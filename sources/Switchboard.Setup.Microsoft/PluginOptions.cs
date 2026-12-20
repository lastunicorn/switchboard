namespace DustInTheWind.Switchboard.Setup.Microsoft;

/// <summary>
/// Where <see cref="ServiceCollectionExtensions.AddPlugins{T}"/> looks for the plug-ins.
/// </summary>
public sealed class PluginOptions
{
	/// <summary>
	/// The directory holding the plug-in files: absolute, or relative to the application's directory
	/// (<see cref="AppContext.BaseDirectory"/>), not to the working directory. By default, <c>plugins</c>.
	/// </summary>
	public string Directory { get; set; } = "plugins";
}