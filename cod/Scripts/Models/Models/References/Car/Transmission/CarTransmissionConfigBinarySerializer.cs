using Framework.Core.BinaryStream;

namespace Models.References.Car.Transmission
{
	public static class CarTransmissionConfigBinarySerializer
	{
		public static void WriteCarTransmissionConfig(this IBinaryWriteStream stream0, CarTransmissionConfig value)
		{
		}

		public static bool TryReadCarTransmissionConfig(this IBinaryReadStream stream0, out CarTransmissionConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
