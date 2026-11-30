using Framework.Core.BinaryStream;

namespace Models.References.Helicopter.Settings
{
	public static class HelicopterConfigBinarySerializer
	{
		public static void WriteHelicopterConfig(this IBinaryWriteStream stream0, HelicopterConfig value)
		{
		}

		public static bool TryReadHelicopterConfig(this IBinaryReadStream stream0, out HelicopterConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
