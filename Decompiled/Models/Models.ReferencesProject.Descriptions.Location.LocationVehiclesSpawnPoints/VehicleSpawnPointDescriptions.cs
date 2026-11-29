using Framework.Replication.Enum;
using Models.References.Location.LocationVehiclesSpawnPoints;

namespace Models.ReferencesProject.Descriptions.Location.LocationVehiclesSpawnPoints;

public static class VehicleSpawnPointDescriptions
{
	private static readonly Enum<VehicleSpawnPointDescription> _enum;

	public static ReadOnlyEnum<VehicleSpawnPointDescription> Enum => null;

	public static VehicleSpawnPointDescription ParkingMeter1 { get; }

	public static VehicleSpawnPointDescription ParkingMeter2 { get; }

	private static VehicleSpawnPointDescription New(string id)
	{
		return null;
	}
}
