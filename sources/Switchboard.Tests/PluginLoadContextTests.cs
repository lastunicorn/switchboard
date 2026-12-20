using System.Reflection;
using DustInTheWind.Switchboard.Tests.Contract;

namespace DustInTheWind.Switchboard.Tests;

/// <summary>
/// Tests of how <see cref="PluginLoadContext"/> shares the application's assemblies with the plug-ins.
/// </summary>
public sealed class PluginLoadContextTests
{
	[Fact]
	public void GivesTheApplicationsAssemblyWhateverVersionIsAskedFor()
	{
		AssemblyName newerVersion = new($"{typeof(ITestPlugin).Assembly.GetName().Name}, Version=99.0.0.0");

		Assembly? assembly = PluginLoadContext.LoadFromApplication(newerVersion);

		Assert.Same(typeof(ITestPlugin).Assembly, assembly);
	}

	[Fact]
	public void GivesNullForAnAssemblyTheApplicationDoesNotHave()
	{
		AssemblyName missingAssembly = new("DustInTheWind.Switchboard.Tests.Missing");

		Assembly? assembly = PluginLoadContext.LoadFromApplication(missingAssembly);

		Assert.Null(assembly);
	}
}