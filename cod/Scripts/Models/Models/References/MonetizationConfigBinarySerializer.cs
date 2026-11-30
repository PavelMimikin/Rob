using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class MonetizationConfigBinarySerializer
	{
		public static void WriteMonetizationConfig(this IBinaryWriteStream stream0, MonetizationConfig value)
		{
		}

		public static bool TryReadMonetizationConfig(this IBinaryReadStream stream0, out MonetizationConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
