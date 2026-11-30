using Framework.Core.BinaryStream;

namespace Models.References.Vehicle
{
	public static class VehicleSuspensionDescriptionBinarySerializer
	{
		public static void WriteVehicleSuspensionDescription(this IBinaryWriteStream stream0, VehicleSuspensionDescription value)
		{
		}

		public static bool TryReadVehicleSuspensionDescription(this IBinaryReadStream stream0, out VehicleSuspensionDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
