using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.BattlePass
{
	public static class BattlePassRepeatableRewardDescriptionBinarySerializer
	{
		public static void WriteBattlePassRepeatableRewardDescription(this IBinaryWriteStream stream0, BattlePassRepeatableRewardDescription value)
		{
		}

		public static bool TryReadBattlePassRepeatableRewardDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItemDescriptionEnum, out BattlePassRepeatableRewardDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
