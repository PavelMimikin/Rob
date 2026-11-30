using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Inventory
{
	public static class AmmoDescriptionBinarySerializer
	{
		public static void WriteAmmoDescription(this IBinaryWriteStream stream0, AmmoDescription value)
		{
		}

		public static bool TryReadAmmoDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemSellPriceModifier> InventoryItemSellPriceModifierEnum, out AmmoDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
