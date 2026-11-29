using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Vehicle.Seat;

namespace Models.ReferencesProject.Vehicle;

public static class VehicleSeatsDescriptions
{
	private static readonly Enum<VehicleSeatsDescription> _enum;

	public static ReadOnlyEnum<VehicleSeatsDescription> Enum => null;

	public static VehicleSeatsDescription PoliceCar_1 { get; }

	public static VehicleSeatsDescription PoliceLonghornOutrider_1 { get; }

	public static VehicleSeatsDescription FukurouSpark_1 { get; }

	public static VehicleSeatsDescription FukurouTensa_1 { get; }

	public static VehicleSeatsDescription LonghornVan_1 { get; }

	public static VehicleSeatsDescription LonghornVan_2 { get; }

	public static VehicleSeatsDescription LonghornVan_3 { get; }

	public static VehicleSeatsDescription LonghornVan_4 { get; }

	public static VehicleSeatsDescription LonghornTitan_1 { get; }

	public static VehicleSeatsDescription LonghornTitan_2 { get; }

	public static VehicleSeatsDescription LonghornWild_1 { get; }

	public static VehicleSeatsDescription LonghornWild_2 { get; }

	public static VehicleSeatsDescription LonghornWild_3 { get; }

	public static VehicleSeatsDescription PoliceLonghornWild_1 { get; }

	public static VehicleSeatsDescription RoyalE_1 { get; }

	public static VehicleSeatsDescription RoyalJ_1 { get; }

	public static VehicleSeatsDescription BulettiSoltempra_1 { get; }

	public static VehicleSeatsDescription RomanovR8_1 { get; }

	public static VehicleSeatsDescription New(string id, VehicleSeatTypeDescription seatsType, Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> seats)
	{
		return null;
	}
}
