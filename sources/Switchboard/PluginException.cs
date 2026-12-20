namespace DustInTheWind.Switchboard;

/// <summary>
/// The plug-ins could not be loaded: their directory is missing, a file holding plug-ins failed to load, or a plug-in
/// cannot be created by its name.
/// </summary>
/// <param name="message">What went wrong, naming the directory, the file or the plug-in.</param>
/// <param name="innerException">The exception that caused it, if any.</param>
public class PluginException(string message, Exception? innerException = null) : Exception(message, innerException);