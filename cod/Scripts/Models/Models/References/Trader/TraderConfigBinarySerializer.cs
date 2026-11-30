using Framework.Core.BinaryStream;

namespace Models.References.Trader
{
	public static class TraderConfigBinarySerializer
	{
		public static void WriteTraderConfig(this IBinaryWriteStream stream0, TraderConfig value)
		{
		}

		public static bool TryReadTraderConfig(this IBinaryReadStream stream0, out TraderConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
