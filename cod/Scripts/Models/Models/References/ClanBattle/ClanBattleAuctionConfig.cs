using System;
using System.Runtime.CompilerServices;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class ClanBattleAuctionConfig
	{
		[CompilerGenerated]
		private readonly Func<TierDescription> _003CSectorTierAvailableForBetIfNoSectorOwnedFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CClanBattleBetExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CChangeStartOffsetIndexExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleAuctionPeriodConfig _003CSectorsAuctionPeriodConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleAuctionPeriodConfig _003CObjectsAuctionPeriodConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanBattlePeriodIndexMax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanBattleStartOffsetsCountMax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CBetPhaseEndMaxAdditionalTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAppointmentEndMinAdditionalTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAppointmentEndMaxAdditionalTime_003Ek__BackingField;

		public Func<TierDescription> SectorTierAvailableForBetIfNoSectorOwnedFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorTierAvailableForBetIfNoSectorOwnedFunc_003Ek__BackingField;
			}
		}

		public TierDescription SectorTierAvailableForBetIfNoSectorOwned
		{
			get
			{
				return null;
			}
		}

		public ExpiringResourceDescription ClanBattleBetExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleBetExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription ChangeStartOffsetIndexExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeStartOffsetIndexExpiringResource_003Ek__BackingField;
			}
		}

		public ClanBattleAuctionPeriodConfig SectorsAuctionPeriodConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorsAuctionPeriodConfig_003Ek__BackingField;
			}
		}

		public ClanBattleAuctionPeriodConfig ObjectsAuctionPeriodConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CObjectsAuctionPeriodConfig_003Ek__BackingField;
			}
		}

		public int ClanBattlePeriodIndexMax
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattlePeriodIndexMax_003Ek__BackingField;
			}
		}

		public int ClanBattleStartOffsetsCountMax
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleStartOffsetsCountMax_003Ek__BackingField;
			}
		}

		public long BetPhaseEndMaxAdditionalTime
		{
			[CompilerGenerated]
			get
			{
				return _003CBetPhaseEndMaxAdditionalTime_003Ek__BackingField;
			}
		}

		public long AppointmentEndMinAdditionalTime
		{
			[CompilerGenerated]
			get
			{
				return _003CAppointmentEndMinAdditionalTime_003Ek__BackingField;
			}
		}

		public long AppointmentEndMaxAdditionalTime
		{
			[CompilerGenerated]
			get
			{
				return _003CAppointmentEndMaxAdditionalTime_003Ek__BackingField;
			}
		}

		public ClanBattleAuctionConfig(int clanBattlePeriodIndexMax, int clanBattleStartOffsetsCountMax, long betPhaseEndMaxAdditionalTime, long appointmentEndMinAdditionalTime, long appointmentEndMaxAdditionalTime, Func<TierDescription> sectorTierAvailableForBetIfNoSectorOwnedFunc, ExpiringResourceDescription clanBattleBetExpiringResource, ExpiringResourceDescription changeStartOffsetIndexExpiringResource, ClanBattleAuctionPeriodConfig sectorsAuctionPeriodConfig, ClanBattleAuctionPeriodConfig objectsAuctionPeriodConfig)
		{
		}
	}
}
