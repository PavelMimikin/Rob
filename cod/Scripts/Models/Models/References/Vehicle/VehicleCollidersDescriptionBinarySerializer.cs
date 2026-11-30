using Framework.Core.BinaryStream;

namespace Models.References.Vehicle
{
	public static class VehicleCollidersDescriptionBinarySerializer
	{
		public static void WriteVehicleCollidersDescription(this IBinaryWriteStream stream0, VehicleCollidersDescription value)
		{
		}

		public static bool TryReadVehicleCollidersDescription(this IBinaryReadStream stream0, out VehicleCollidersDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
