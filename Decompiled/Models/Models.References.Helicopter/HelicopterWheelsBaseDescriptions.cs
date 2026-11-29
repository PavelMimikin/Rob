using Framework.Replication.Enum;

namespace Models.References.Helicopter;

public static class HelicopterWheelsBaseDescriptions
{
	private static readonly Enum<HelicopterWheelsBaseDescription> _enum;

	public static ReadOnlyEnum<HelicopterWheelsBaseDescription> Enum => null;

	public static HelicopterWheelsBaseDescription RomanovR8_1 { get; }

	public static HelicopterWheelsBaseDescription New(string id, float offsetFromPivotY, float offsetFromPivotZ, float width, float length)
	{
		return null;
	}
}
