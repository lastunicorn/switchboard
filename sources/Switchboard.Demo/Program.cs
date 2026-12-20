using DustInTheWind.Switchboard.Demo.Contract;

namespace DustInTheWind.Switchboard.Demo;

internal static class Program
{
	internal static int Main(string[] args)
	{
		IReadOnlyList<Type> pluginTypes = PluginLoader.Load<IDemoPlugin>("plugins");
		PluginFactory<IDemoPlugin> pluginFactory = new(pluginTypes);

		Console.WriteLine($"Plug-ins found: {string.Join(", ", pluginFactory.Names)}");

		string name = args.Length > 0
			? args[0]
			: "hello";

		IDemoPlugin? plugin = pluginFactory.Create(name);

		if (plugin is null)
		{
			Console.WriteLine($"No plug-in is named '{name}'.");
			return 1;
		}

		Console.WriteLine($"Running '{name}', loaded from {plugin.GetType().Assembly.Location}");
		plugin.Run();

		return 0;
	}
}