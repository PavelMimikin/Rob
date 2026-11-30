using Framework.Core.BinaryStream;

namespace Models.References.Car.Transmission
{
	public static class CarTransmissionDescriptionBinarySerializer
	{
		public static void WriteCarTransmissionDescription(this IBinaryWriteStream stream0, CarTransmissionDescription value)
		{
		}

		public static bool TryReadCarTransmissionDescription(this IBinaryReadStream stream0, out CarTransmissionDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
