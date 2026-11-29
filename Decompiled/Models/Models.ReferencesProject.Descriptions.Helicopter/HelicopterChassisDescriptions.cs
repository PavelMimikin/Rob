using Framework.Replication.Enum;
using Models.References.Helicopter;

namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterChassisDescriptions
{
	private static readonly Enum<HelicopterChassisDescription> _enum;

	public static ReadOnlyEnum<HelicopterChassisDescription> Enum => null;

	public static HelicopterChassisDescription RomanovR22_1 { get; }

	public static HelicopterChassisDescription RomanovR8_1 { get; }

	private static HelicopterChassisDescription New(string id, float frictionAcceleration)
	{
		return null;
	}
}
