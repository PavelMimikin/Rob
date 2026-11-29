using System.Numerics;
using Framework.Replication.Enum;
using Models.References.Vehicle.Water;

namespace Models.ReferencesProject.Vehicle;

public static class VehicleDrownPointsDescriptions
{
	private static readonly Enum<VehicleDrownPointsDescription> _enum;

	public static ReadOnlyEnum<VehicleDrownPointsDescription> Enum => null;

	public static VehicleDrownPointsDescription PoliceCar_1 { get; }

	public static VehicleDrownPointsDescription PoliceLonghornOutrider_1 { get; }

	public static VehicleDrownPointsDescription FukurouSpark_1 { get; }

	public static VehicleDrownPointsDescription FukurouTensa_1 { get; }

	public static VehicleDrownPointsDescription LonghornVan_1 { get; }

	public static VehicleDrownPointsDescription LonghornVan_2 { get; }

	public static VehicleDrownPointsDescription LonghornVan_3 { get; }

	public static VehicleDrownPointsDescription LonghornVan_4 { get; }

	public static VehicleDrownPointsDescription LonghornTitan_1 { get; }

	public static VehicleDrownPointsDescription LonghornTitan_2 { get; }

	public static VehicleDrownPointsDescription LonghornWild_1 { get; }

	public static VehicleDrownPointsDescription LonghornWild_2 { get; }

	public static VehicleDrownPointsDescription LonghornWild_3 { get; }

	public static VehicleDrownPointsDescription PoliceLonghornWild_1 { get; }

	public static VehicleDrownPointsDescription RoyalE_1 { get; }

	public static VehicleDrownPointsDescription RoyalJ_1 { get; }

	public static VehicleDrownPointsDescription BulettiSoltempra_1 { get; }

	public static VehicleDrownPointsDescription RomanovR8_1 { get; }

	public static VehicleDrownPointsDescription New(string id, in Vector3 drownPointRelativeToPivot)
	{
		return null;
	}
}
