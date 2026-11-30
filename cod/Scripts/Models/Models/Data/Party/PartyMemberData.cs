using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;

namespace Models.Data.Party
{
	public class PartyMemberData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLeader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PartyReadyCheckStatusDescription> _003CReadyCheckStatus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattleModeDescription> _003CBattleMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<LocationDescription> _003CLocation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsParticipatingInPartyEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CPlotSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CPlotSettlement_003Ek__BackingField;

		public IPrimitiveData<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Nickname
		{
			[CompilerGenerated]
			get
			{
				return _003CNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLeader
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLeader_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus
		{
			[CompilerGenerated]
			get
			{
				return _003CReadyCheckStatus_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BattleModeDescription> BattleMode
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleMode_003Ek__BackingField;
			}
		}

		public IPrimitiveData<LocationDescription> Location
		{
			[CompilerGenerated]
			get
			{
				return _003CLocation_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> Sector
		{
			[CompilerGenerated]
			get
			{
				return _003CSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SettlementDescription> Settlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsParticipatingInPartyEnter
		{
			[CompilerGenerated]
			get
			{
				return _003CIsParticipatingInPartyEnter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> PlotSector
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SettlementDescription> PlotSettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSettlement_003Ek__BackingField;
			}
		}
	}
}
