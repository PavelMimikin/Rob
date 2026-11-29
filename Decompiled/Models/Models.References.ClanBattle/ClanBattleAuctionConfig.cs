using System;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleAuctionConfig
{
	public Func<TierDescription> SectorTierAvailableForBetIfNoSectorOwnedFunc { get; }

	public TierDescription SectorTierAvailableForBetIfNoSectorOwned => null;

	public ExpiringResourceDescription ClanBattleBetExpiringResource { get; }

	public ExpiringResourceDescription ChangeStartOffsetIndexExpiringResource { get; }

	public ClanBattleAuctionPeriodConfig SectorsAuctionPeriodConfig { get; }

	public ClanBattleAuctionPeriodConfig ObjectsAuctionPeriodConfig { get; }

	public int ClanBattlePeriodIndexMax { get; }

	public int ClanBattleStartOffsetsCountMax { get; }

	public long BetPhaseEndMaxAdditionalTime { get; }

	public long AppointmentEndMinAdditionalTime { get; }

	public long AppointmentEndMaxAdditionalTime { get; }

	public ClanBattleAuctionConfig(int clanBattlePeriodIndexMax, int clanBattleStartOffsetsCountMax, long betPhaseEndMaxAdditionalTime, long appointmentEndMinAdditionalTime, long appointmentEndMaxAdditionalTime, Func<TierDescription> sectorTierAvailableForBetIfNoSectorOwnedFunc, ExpiringResourceDescription clanBattleBetExpiringResource, ExpiringResourceDescription changeStartOffsetIndexExpiringResource, ClanBattleAuctionPeriodConfig sectorsAuctionPeriodConfig, ClanBattleAuctionPeriodConfig objectsAuctionPeriodConfig)
	{
	}
}
