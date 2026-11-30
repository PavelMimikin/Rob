using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Realm
{
	public static class TierWithParamsBinarySerializer
	{
		public static void WriteTierWithParams(this IBinaryWriteStream stream0, TierWithParams value)
		{
		}

		public static bool TryReadTierWithParams(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out TierWithParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
