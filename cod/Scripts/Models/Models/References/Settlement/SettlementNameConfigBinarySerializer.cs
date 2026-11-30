using Framework.Core.BinaryStream;

namespace Models.References.Settlement
{
	public static class SettlementNameConfigBinarySerializer
	{
		public static void WriteSettlementNameConfig(this IBinaryWriteStream stream0, SettlementNameConfig value)
		{
		}

		public static bool TryReadSettlementNameConfig(this IBinaryReadStream stream0, out SettlementNameConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
