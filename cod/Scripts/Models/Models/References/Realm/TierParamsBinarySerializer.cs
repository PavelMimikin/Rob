using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Realm
{
	public static class TierParamsBinarySerializer
	{
		public static void WriteTierParams(this IBinaryWriteStream stream0, TierParams value)
		{
		}

		public static bool TryReadTierParams(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum, out TierParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
