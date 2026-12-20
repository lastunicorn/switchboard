using DustInTheWind.Switchboard.Tests.Contract;

namespace DustInTheWind.Switchboard.Tests;

/// <summary>
/// Tests of <see cref="PluginFactory{T}"/>, given the plug-ins' types directly.
/// </summary>
public sealed class PluginFactoryTests
{
	[Fact]
	public void CreatesThePluginByItsNameIgnoringCase()
	{
		PluginFactory<ITestPlugin> pluginFactory = new([typeof(NamedPlugin), typeof(UnnamedPlugin)]);

		ITestPlugin? plugin = pluginFactory.Create("NAMED");

		Assert.IsType<NamedPlugin>(plugin);
	}

	[Fact]
	public void CreatesANewInstanceAtEachCall()
	{
		PluginFactory<ITestPlugin> pluginFactory = new([typeof(NamedPlugin)]);

		ITestPlugin? first = pluginFactory.Create("named");
		ITestPlugin? second = pluginFactory.Create("named");

		Assert.NotNull(first);
		Assert.NotSame(first, second);
	}

	[Fact]
	public void ReturnsNullForAnUnknownName()
	{
		PluginFactory<ITestPlugin> pluginFactory = new([typeof(NamedPlugin)]);

		ITestPlugin? plugin = pluginFactory.Create("unknown");

		Assert.Null(plugin);
	}

	[Fact]
	public void ListsTheNamesInAlphabeticalOrderIgnoringCase()
	{
		PluginFactory<ITestPlugin> pluginFactory = new([typeof(UnnamedPlugin), typeof(OtherPlugin), typeof(NamedPlugin)]);

		string[] expected = ["named", "other", "UnnamedPlugin"];
		Assert.Equal(expected, pluginFactory.Names);
	}

	[Fact]
	public void NamesAPluginWithoutAttributeAfterItsClass()
	{
		PluginFactory<ITestPlugin> pluginFactory = new([typeof(UnnamedPlugin)]);

		ITestPlugin? plugin = pluginFactory.Create("UnnamedPlugin");

		Assert.IsType<UnnamedPlugin>(plugin);
	}

	[Fact]
	public void DoesNotPassANameOnToADerivedClass()
	{
		PluginFactory<ITestPlugin> pluginFactory = new([typeof(NamedPlugin), typeof(DerivedPlugin)]);

		string[] expected = ["DerivedPlugin", "named"];
		Assert.Equal(expected, pluginFactory.Names);
	}

	[Fact]
	public void ThrowsForTwoPluginsWithTheSameNameIgnoringCase()
	{
		PluginNameConflictException exception = Assert.Throws<PluginNameConflictException>(() =>
			new PluginFactory<ITestPlugin>([typeof(NamedPlugin), typeof(NamedInCapitalsPlugin)]));

		Assert.Equal("NAMED", exception.Name);
		Assert.Equal(typeof(NamedPlugin), exception.FirstType);
		Assert.Equal(typeof(NamedInCapitalsPlugin), exception.SecondType);
	}

	[Fact]
	public void ThrowsForAPluginWithAnEmptyName()
	{
		PluginException exception = Assert.Throws<PluginException>(() =>
			new PluginFactory<ITestPlugin>([typeof(EmptyNamedPlugin)]));

		Assert.Contains(nameof(EmptyNamedPlugin), exception.Message);
	}

	[Fact]
	public void ThrowsForAPluginWithoutPublicParameterlessConstructor()
	{
		PluginException exception = Assert.Throws<PluginException>(() =>
			new PluginFactory<ITestPlugin>([typeof(ParameterizedPlugin)]));

		Assert.Contains(nameof(ParameterizedPlugin), exception.Message);
	}

	[Theory]
	[InlineData(typeof(AbstractPlugin))]
	[InlineData(typeof(NotAPlugin))]
	public void ThrowsForATypeThatIsNotAConcreteImplementation(Type type)
	{
		Assert.Throws<ArgumentException>(() => new PluginFactory<ITestPlugin>([type]));
	}

	[Plugin("named")]
	private class NamedPlugin : ITestPlugin
	{
		public string Greet()
		{
			return "Hello from NamedPlugin";
		}
	}

	private sealed class UnnamedPlugin : ITestPlugin
	{
		public string Greet()
		{
			return "Hello from UnnamedPlugin";
		}
	}

	[Plugin("other")]
	private sealed class OtherPlugin : ITestPlugin
	{
		public string Greet()
		{
			return "Hello from OtherPlugin";
		}
	}

	private sealed class DerivedPlugin : NamedPlugin;

	[Plugin("NAMED")]
	private sealed class NamedInCapitalsPlugin : ITestPlugin
	{
		public string Greet()
		{
			return "Hello from NamedInCapitalsPlugin";
		}
	}

	[Plugin(" ")]
	private sealed class EmptyNamedPlugin : ITestPlugin
	{
		public string Greet()
		{
			return "Hello from EmptyNamedPlugin";
		}
	}

	private sealed class ParameterizedPlugin(string greeting) : ITestPlugin
	{
		public string Greet()
		{
			return greeting;
		}
	}

	private abstract class AbstractPlugin : ITestPlugin
	{
		public abstract string Greet();
	}

	private sealed class NotAPlugin;
}