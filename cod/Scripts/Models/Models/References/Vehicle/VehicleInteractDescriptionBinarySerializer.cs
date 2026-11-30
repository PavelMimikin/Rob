using Framework.Core.BinaryStream;

namespace Models.References.Vehicle
{
	public static class VehicleInteractDescriptionBinarySerializer
	{
		public static void WriteVehicleInteractDescription(this IBinaryWriteStream stream0, VehicleInteractDescription value)
		{
		}

		public static bool TryReadVehicleInteractDescription(this IBinaryReadStream stream0, out VehicleInteractDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
