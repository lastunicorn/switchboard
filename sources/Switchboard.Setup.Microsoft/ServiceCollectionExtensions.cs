using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.Switchboard.Setup.Microsoft;

/// <summary>
/// Adds plug-ins to the Microsoft dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
	/// <summary>
	/// Loads the plug-ins of type <typeparamref name="T"/> from their directory, at once, and registers a
	/// <see cref="PluginFactory{T}"/> for them, as a singleton. So a plug-in that fails to load, or two with the same
	/// name, stop the registration, rather than the first piece of code that needs a plug-in.
	/// </summary>
	/// <param name="services">The container's services.</param>
	/// <param name="configure">Sets the options. Without it, <see cref="PluginOptions"/> keeps its defaults.</param>
	/// <typeparam name="T">The type every plug-in implements, usually an interface.</typeparam>
	/// <returns>The services, to chain further calls.</returns>
	/// <exception cref="InvalidOperationException">The plug-ins of <typeparamref name="T"/> are already added.</exception>
	/// <exception cref="PluginNameConflictException">Two plug-ins have the same name, ignoring case.</exception>
	/// <exception cref="PluginException">
	/// The directory does not exist, a file holding plug-ins fails to load, or a plug-in cannot be created by its name.
	/// </exception>
	public static IServiceCollection AddPlugins<T>(this IServiceCollection services, Action<PluginOptions>? configure = null)
		where T : class
	{
		ArgumentNullException.ThrowIfNull(services);

		if (services.Any(x => x.ServiceType == typeof(PluginFactory<T>)))
			throw new InvalidOperationException($"The plug-ins of {typeof(T).FullName} are already added.");

		PluginOptions options = new();
		configure?.Invoke(options);

		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<T>(options.Directory);
		services.AddSingleton(new PluginFactory<T>(pluginTypes));

		return services;
	}
}