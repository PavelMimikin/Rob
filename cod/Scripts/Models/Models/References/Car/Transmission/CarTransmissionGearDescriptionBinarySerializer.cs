using Framework.Core.BinaryStream;

namespace Models.References.Car.Transmission
{
	public static class CarTransmissionGearDescriptionBinarySerializer
	{
		public static void WriteCarTransmissionGearDescription(this IBinaryWriteStream stream0, CarTransmissionGearDescription value)
		{
		}

		public static bool TryReadCarTransmissionGearDescription(this IBinaryReadStream stream0, out CarTransmissionGearDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
