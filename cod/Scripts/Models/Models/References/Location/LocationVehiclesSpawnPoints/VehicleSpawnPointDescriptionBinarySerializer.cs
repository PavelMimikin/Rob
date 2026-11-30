using Framework.Core.BinaryStream;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	public static class VehicleSpawnPointDescriptionBinarySerializer
	{
		public static void WriteVehicleSpawnPointDescription(this IBinaryWriteStream stream0, VehicleSpawnPointDescription value)
		{
		}

		public static bool TryReadVehicleSpawnPointDescription(this IBinaryReadStream stream0, out VehicleSpawnPointDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
