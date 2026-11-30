using Framework.Core.BinaryStream;

namespace Models.References.Car.Settings
{
	public static class CarConfigBinarySerializer
	{
		public static void WriteCarConfig(this IBinaryWriteStream stream0, CarConfig value)
		{
		}

		public static bool TryReadCarConfig(this IBinaryReadStream stream0, out CarConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
