using Framework.Core.BinaryStream;

namespace Models.References.Settlement
{
	public static class OwnedSettlementConfigBinarySerializer
	{
		public static void WriteOwnedSettlementConfig(this IBinaryWriteStream stream0, OwnedSettlementConfig value)
		{
		}

		public static bool TryReadOwnedSettlementConfig(this IBinaryReadStream stream0, out OwnedSettlementConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
