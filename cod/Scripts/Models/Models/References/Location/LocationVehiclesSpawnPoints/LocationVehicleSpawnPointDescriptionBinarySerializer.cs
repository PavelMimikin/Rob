using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	public static class LocationVehicleSpawnPointDescriptionBinarySerializer
	{
		public static void WriteLocationVehicleSpawnPointDescription(this IBinaryWriteStream stream0, LocationVehicleSpawnPointDescription value)
		{
		}

		public static bool TryReadLocationVehicleSpawnPointDescription(this IBinaryReadStream stream0, ReadOnlyEnum<VehicleSpawnPointDescription> VehicleSpawnPointDescriptionEnum, out LocationVehicleSpawnPointDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
