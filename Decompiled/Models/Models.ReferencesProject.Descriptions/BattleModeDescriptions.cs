using Framework.Replication.Enum;
using Models.References;

namespace Models.ReferencesProject.Descriptions;

public static class BattleModeDescriptions
{
	private static readonly Enum<BattleModeDescription> _enum;

	public static ReadOnlyEnum<BattleModeDescription> Enum => null;

	public static BattleModeDescription Settlement { get; }

	public static BattleModeDescription Shooter { get; }

	public static BattleModeDescription ClanBattle { get; }

	public static BattleModeDescription Prison { get; }

	public static BattleModeDescription Hub { get; }

	public static BattleModeDescription SectorCenter { get; }

	private static BattleModeDescription New(string id, bool canTakeItemInHands, bool canDealDamage, long cargoRemoveDelay, int cargoMaxCount)
	{
		return null;
	}
}
