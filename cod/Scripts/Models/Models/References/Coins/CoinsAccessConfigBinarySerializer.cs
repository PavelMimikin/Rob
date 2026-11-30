using Framework.Core.BinaryStream;

namespace Models.References.Coins
{
	public static class CoinsAccessConfigBinarySerializer
	{
		public static void WriteCoinsAccessConfig(this IBinaryWriteStream stream0, CoinsAccessConfig value)
		{
		}

		public static bool TryReadCoinsAccessConfig(this IBinaryReadStream stream0, out CoinsAccessConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
