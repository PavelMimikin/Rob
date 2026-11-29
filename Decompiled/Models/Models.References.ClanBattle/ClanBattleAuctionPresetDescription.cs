using Models.ReferencesProject.Descriptions.ClanBattle;

namespace Models.References.ClanBattle;

public class ClanBattleAuctionPresetDescription
{
	public ClanBattleAuctionPeriodConfig SectorsAuctionPeriodConfig { get; }

	public ClanBattleAuctionPeriodConfig ObjectsAuctionPeriodConfig { get; }

	public ClanBattleTiersPhaseTimesPreset TiersPhaseTimesPreset { get; }

	public static ClanBattleAuctionPresetDescription Develop { get; }

	public static ClanBattleAuctionPresetDescription Performance { get; }

	public static ClanBattleAuctionPresetDescription Night { get; }

	public static ClanBattleAuctionPresetDescription Playtest { get; }

	public static ClanBattleAuctionPresetDescription Production { get; }

	private ClanBattleAuctionPresetDescription(ClanBattleAuctionPeriodConfig sectorsAuctionPeriodConfig, ClanBattleAuctionPeriodConfig objectsAuctionPeriodConfig, ClanBattleTiersPhaseTimesPreset tiersPhaseTimesPreset)
	{
	}
}
