using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Options;
using Models.References;
using Models.References.Clan;
using Models.References.Location;
using Models.References.Realm;
using Models.Utils.Data.Option;

namespace Models.Data.Clan
{
	public class ClanMemberData : OptionCompositeData<RoomDataOption>
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CPrivateId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanRankDescription> _003CRank_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastOnlineTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsOnline_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattleModeDescription> _003CBattleMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<LocationDescription> _003CLocation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CTransactionCoinsNumber_003Ek__BackingField;

		public IPrimitiveData<string> PrivateId
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanRankDescription> Rank
		{
			[CompilerGenerated]
			get
			{
				return _003CRank_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastOnlineTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastOnlineTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsOnline
		{
			[CompilerGenerated]
			get
			{
				return _003CIsOnline_003Ek__BackingField;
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

		public IPrimitiveData<int> TransactionCoinsNumber
		{
			[CompilerGenerated]
			get
			{
				return _003CTransactionCoinsNumber_003Ek__BackingField;
			}
		}

		public ClanMemberData()
		{
		}

		public ClanMemberData(ClanMemberData data, RoomDataOption option)
		{
		}
	}
}
