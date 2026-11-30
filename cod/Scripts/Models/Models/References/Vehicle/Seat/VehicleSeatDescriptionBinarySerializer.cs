using Framework.Core.BinaryStream;

namespace Models.References.Vehicle.Seat
{
	public static class VehicleSeatDescriptionBinarySerializer
	{
		public static void WriteVehicleSeatDescription(this IBinaryWriteStream stream0, VehicleSeatDescription value)
		{
		}

		public static bool TryReadVehicleSeatDescription(this IBinaryReadStream stream0, out VehicleSeatDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
