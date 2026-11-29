using References.Attributes;

namespace Models.References.Location.LocationVehiclesSpawnPoints;

[BinarySerializable]
public class VehicleSpawnConfig
{
	public long SpawnDelay { get; }

	public VehicleSpawnConfig(long spawnDelay)
	{
	}
}
