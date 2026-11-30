using Framework.Core.BinaryStream;

namespace Models.References.Vehicle
{
	public static class VehicleGroupTypeBinarySerializer
	{
		public static void WriteVehicleGroupType(this IBinaryWriteStream stream, VehicleGroupType value)
		{
		}

		public static bool TryReadVehicleGroupType(this IBinaryReadStream stream, out VehicleGroupType value)
		{
			value = default(VehicleGroupType);
			return false;
		}
	}
}
