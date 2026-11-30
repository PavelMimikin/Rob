using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.BattlePass
{
	public static class BattlePassFreeRewardDescriptionBinarySerializer
	{
		public static void WriteBattlePassFreeRewardDescription(this IBinaryWriteStream stream0, BattlePassFreeRewardDescription value)
		{
		}

		public static bool TryReadBattlePassFreeRewardDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItemDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out BattlePassFreeRewardDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
