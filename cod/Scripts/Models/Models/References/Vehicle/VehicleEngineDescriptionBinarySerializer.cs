using Framework.Core.BinaryStream;

namespace Models.References.Vehicle
{
	public static class VehicleEngineDescriptionBinarySerializer
	{
		public static void WriteVehicleEngineDescription(this IBinaryWriteStream stream0, VehicleEngineDescription value)
		{
		}

		public static bool TryReadVehicleEngineDescription(this IBinaryReadStream stream0, out VehicleEngineDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
