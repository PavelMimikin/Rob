using Framework.Core.BinaryStream;

namespace Models.References.Car
{
	public static class CarBurnoutDescriptionBinarySerializer
	{
		public static void WriteCarBurnoutDescription(this IBinaryWriteStream stream0, CarBurnoutDescription value)
		{
		}

		public static bool TryReadCarBurnoutDescription(this IBinaryReadStream stream0, out CarBurnoutDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
