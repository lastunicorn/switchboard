namespace DustInTheWind.Switchboard;

/// <summary>
/// Two plug-ins of the same type have the same name, ignoring case.
/// </summary>
/// <param name="name">The name both plug-ins have.</param>
/// <param name="firstType">The plug-in found first.</param>
/// <param name="secondType">The plug-in found second.</param>
public sealed class PluginNameConflictException(string name, Type firstType, Type secondType)
	: PluginException($"Two plug-ins are named '{name}': {firstType.Describe()} and {secondType.Describe()}.")
{
	/// <summary>
	/// The name both plug-ins have, as the second one spells it.
	/// </summary>
	public string Name { get; } = name;

	/// <summary>
	/// The plug-in found first.
	/// </summary>
	public Type FirstType { get; } = firstType;

	/// <summary>
	/// The plug-in found second.
	/// </summary>
	public Type SecondType { get; } = secondType;
}