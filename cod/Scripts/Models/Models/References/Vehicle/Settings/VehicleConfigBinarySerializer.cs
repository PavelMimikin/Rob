using Framework.Core.BinaryStream;

namespace Models.References.Vehicle.Settings
{
	public static class VehicleConfigBinarySerializer
	{
		public static void WriteVehicleConfig(this IBinaryWriteStream stream0, VehicleConfig value)
		{
		}

		public static bool TryReadVehicleConfig(this IBinaryReadStream stream0, out VehicleConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
