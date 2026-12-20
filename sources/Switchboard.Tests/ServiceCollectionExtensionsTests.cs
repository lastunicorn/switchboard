using DustInTheWind.Switchboard.Setup.Microsoft;
using DustInTheWind.Switchboard.Tests.Contract;
using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.Switchboard.Tests;

/// <summary>
/// Tests of <see cref="ServiceCollectionExtensions.AddPlugins{T}"/>, on the plug-ins of the fixture project, in
/// <c>plugins/</c> beside the tests: the default directory.
/// </summary>
public sealed class ServiceCollectionExtensionsTests
{
	[Fact]
	public void RegistersTheFactoryOfThePluginsAsASingleton()
	{
		ServiceCollection services = new();

		services.AddPlugins<ITestPlugin>();

		ServiceDescriptor serviceDescriptor = Assert.Single(services);
		Assert.Equal(typeof(PluginFactory<ITestPlugin>), serviceDescriptor.ServiceType);
		Assert.Equal(ServiceLifetime.Singleton, serviceDescriptor.Lifetime);
		PluginFactory<ITestPlugin> pluginFactory = Assert.IsType<PluginFactory<ITestPlugin>>(serviceDescriptor.ImplementationInstance);
		string[] expected = ["alpha", "BetaPlugin"];
		Assert.Equal(expected, pluginFactory.Names);
	}

	[Fact]
	public void ReadsTheDirectoryOfTheOptions()
	{
		ServiceCollection services = new();

		PluginException exception = Assert.Throws<PluginException>(() =>
			services.AddPlugins<ITestPlugin>(options => options.Directory = "missing-plugins"));

		Assert.Contains("missing-plugins", exception.Message);
	}

	[Fact]
	public void ThrowsWhenThePluginsOfTheSameTypeAreAddedTwice()
	{
		ServiceCollection services = new();
		services.AddPlugins<ITestPlugin>();

		Assert.Throws<InvalidOperationException>(() => services.AddPlugins<ITestPlugin>());
	}
}