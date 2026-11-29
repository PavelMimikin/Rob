using Models.References;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.ReferencesProject.Descriptions.ClanBattle;

public static class ClanBattleAuctionConfigs
{
	public static ClanBattleAuctionConfig Default { get; }

	private static ClanBattleAuctionConfig New(int clanBattlePeriodIndexMax, long betPhaseEndMaxAdditionalTime, long appointmentEndMinAdditionalTime, long appointmentEndMaxAdditionalTime, TierDescription sectorTierAvailableForBetIfNoSectorOwned, ExpiringResourceDescription clanBattleBetExpiringResource, ExpiringResourceDescription changeStartOffsetIndexExpiringResource, ClanBattleAuctionPeriodConfig sectorsAuctionPeriodConfig, ClanBattleAuctionPeriodConfig objectsAuctionPeriodConfig)
	{
		return null;
	}
}
