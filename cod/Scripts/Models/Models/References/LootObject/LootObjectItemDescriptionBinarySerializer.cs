using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Achievement;
using Models.References.GrandHeist;
using Models.References.Inventory;
using Models.References.LootObject.Generated;

namespace Models.References.LootObject
{
	public static class LootObjectItemDescriptionBinarySerializer
	{
		public static void WriteLootObjectItemDescription(this IBinaryWriteStream stream0, LootObjectItemDescription value)
		{
		}

		public static bool TryReadLootObjectItemDescription(this IBinaryReadStream stream0, ReadOnlyEnum<AchievementDescription> AchievementDescriptionEnum, ReadOnlyEnum<GrandHeistDescription> GrandHeistDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<LootObjectCollidersDescription> LootObjectCollidersDescriptionEnum, out LootObjectItemDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
