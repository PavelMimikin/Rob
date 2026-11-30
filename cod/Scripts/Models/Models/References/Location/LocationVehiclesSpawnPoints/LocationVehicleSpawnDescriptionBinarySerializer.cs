using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	public static class LocationVehicleSpawnDescriptionBinarySerializer
	{
		public static void WriteLocationVehicleSpawnDescription(this IBinaryWriteStream stream0, LocationVehicleSpawnDescription value)
		{
		}

		public static bool TryReadLocationVehicleSpawnDescription(this IBinaryReadStream stream0, ReadOnlyEnum<VehicleSpawnPointDescription> VehicleSpawnPointDescriptionEnum, out LocationVehicleSpawnDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
