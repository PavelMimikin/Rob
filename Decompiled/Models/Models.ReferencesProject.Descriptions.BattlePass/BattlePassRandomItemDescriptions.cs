using Framework.Replication.Enum;
using Models.References.BattlePass;

namespace Models.ReferencesProject.Descriptions.BattlePass;

public static class BattlePassRandomItemDescriptions
{
	private static readonly Enum<BattlePassRandomItemDescription> _enum;

	public static ReadOnlyEnum<BattlePassRandomItemDescription> Enum => null;

	public static BattlePassRandomItemDescription RoomKey { get; }

	public static BattlePassRandomItemDescription Phone { get; }

	public static BattlePassRandomItemDescription InfiniteReward1 { get; }

	public static BattlePassRandomItemDescription SafeKey { get; }

	private static BattlePassRandomItemDescription New(string id)
	{
		return null;
	}
}
