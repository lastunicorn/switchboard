namespace DustInTheWind.Switchboard;

/// <summary>
/// Creates plug-ins of type <typeparamref name="T"/> by their names, matched ignoring case. A plug-in is named by its
/// <see cref="PluginAttribute"/>, or after its class without one. The factory reads no file: it is given the plug-ins'
/// types, which <see cref="PluginLoader"/> finds, or a test gives directly.
/// </summary>
/// <typeparam name="T">The type every plug-in implements, usually an interface.</typeparam>
public sealed class PluginFactory<T>
	where T : class
{
	private readonly Dictionary<string, Type> typesByName = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// Builds the factory for the plug-ins given, checking that each one can be created by its name.
	/// </summary>
	/// <param name="pluginTypes">The plug-ins' types: concrete classes implementing <typeparamref name="T"/>.</param>
	/// <exception cref="ArgumentException">A type is not a concrete class implementing <typeparamref name="T"/>.</exception>
	/// <exception cref="PluginNameConflictException">Two plug-ins have the same name, ignoring case.</exception>
	/// <exception cref="PluginException">
	/// A plug-in's name is empty, or the plug-in has no public parameterless constructor.
	/// </exception>
	public PluginFactory(IEnumerable<Type> pluginTypes)
	{
		ArgumentNullException.ThrowIfNull(pluginTypes);

		foreach (Type pluginType in pluginTypes)
		{
			if (!pluginType.IsConcreteImplementationOf(typeof(T)))
				throw new ArgumentException($"{pluginType.FullName} is not a concrete class implementing {typeof(T).FullName}.", nameof(pluginTypes));

			Add(pluginType);
		}

		Names = typesByName.Keys.Order(StringComparer.OrdinalIgnoreCase).ToList();
	}

	private void Add(Type pluginType)
	{
		string name = pluginType.GetPluginName();

		if (string.IsNullOrWhiteSpace(name))
			throw new PluginException($"The plug-in {pluginType.Describe()} has an empty name.");

		if (pluginType.GetConstructor(Type.EmptyTypes) is null)
			throw new PluginException($"The plug-in {pluginType.Describe()} has no public parameterless constructor.");

		if (typesByName.TryGetValue(name, out Type? existingType))
			throw new PluginNameConflictException(name, existingType, pluginType);

		typesByName.Add(name, pluginType);
	}

	/// <summary>
	/// The names of the plug-ins, in alphabetical order.
	/// </summary>
	public IReadOnlyList<string> Names { get; }

	/// <summary>
	/// Creates a new instance of the plug-in with the name, ignoring case.
	/// </summary>
	/// <returns>The plug-in, or <c>null</c> when no plug-in has the name.</returns>
	public T? Create(string name)
	{
		return typesByName.TryGetValue(name, out Type? pluginType)
			? (T)Activator.CreateInstance(pluginType)!
			: null;
	}
}