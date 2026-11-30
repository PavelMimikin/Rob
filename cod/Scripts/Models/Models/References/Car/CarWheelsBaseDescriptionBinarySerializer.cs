using Framework.Core.BinaryStream;

namespace Models.References.Car
{
	public static class CarWheelsBaseDescriptionBinarySerializer
	{
		public static void WriteCarWheelsBaseDescription(this IBinaryWriteStream stream0, CarWheelsBaseDescription value)
		{
		}

		public static bool TryReadCarWheelsBaseDescription(this IBinaryReadStream stream0, out CarWheelsBaseDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
