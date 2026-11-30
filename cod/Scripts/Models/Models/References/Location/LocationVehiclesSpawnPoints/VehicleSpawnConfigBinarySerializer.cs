using Framework.Core.BinaryStream;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	public static class VehicleSpawnConfigBinarySerializer
	{
		public static void WriteVehicleSpawnConfig(this IBinaryWriteStream stream0, VehicleSpawnConfig value)
		{
		}

		public static bool TryReadVehicleSpawnConfig(this IBinaryReadStream stream0, out VehicleSpawnConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
