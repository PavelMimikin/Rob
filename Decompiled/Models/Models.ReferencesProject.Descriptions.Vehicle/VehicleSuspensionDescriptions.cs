using Framework.Replication.Enum;
using Models.References.Vehicle;

namespace Models.ReferencesProject.Descriptions.Vehicle;

public static class VehicleSuspensionDescriptions
{
	private static readonly Enum<VehicleSuspensionDescription> _enum;

	public static ReadOnlyEnum<VehicleSuspensionDescription> Enum => null;

	public static VehicleSuspensionDescription PoliceCar_1 { get; }

	public static VehicleSuspensionDescription FukurouSpark_1 { get; }

	public static VehicleSuspensionDescription FukurouSpark_2 { get; }

	public static VehicleSuspensionDescription FukurouTensa_1 { get; }

	public static VehicleSuspensionDescription LonghornTitan_1 { get; }

	public static VehicleSuspensionDescription PoliceLonghornOutrider_1 { get; }

	public static VehicleSuspensionDescription LonghornTitan_2 { get; }

	public static VehicleSuspensionDescription LonghornWild_1 { get; }

	public static VehicleSuspensionDescription LonghornWild_2 { get; }

	public static VehicleSuspensionDescription LonghornWild_3 { get; }

	public static VehicleSuspensionDescription LonghornVan_1 { get; }

	public static VehicleSuspensionDescription RoyalE_1 { get; }

	public static VehicleSuspensionDescription RoyalE_2 { get; }

	public static VehicleSuspensionDescription RoyalJ_1 { get; }

	public static VehicleSuspensionDescription BulettiSoltempra_1 { get; }

	public static VehicleSuspensionDescription RomanovR22_1 { get; }

	public static VehicleSuspensionDescription RomanovR8_1 { get; }

	private static VehicleSuspensionDescription New(string id, float suspensionRestLength, float wheelRadius, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float suspensionUpperLimit, float suspensionLowerLimit)
	{
		return null;
	}
}
