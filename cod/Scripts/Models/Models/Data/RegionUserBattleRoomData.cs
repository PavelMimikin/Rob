using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.BattlePartyMode;
using Models.References.Location;
using Models.References.Realm;

namespace Models.Data
{
	public class RegionUserBattleRoomData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<UserBattleStateDescription> _003CBattleState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CRoom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattleModeDescription> _003CBattleMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattlePartyModeDescription> _003CBattlePartyMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<LocationDescription> _003CLocation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SettlementDescription> _003CSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattleUserTypeDescription> _003CBattleUserType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSearchingRobbery_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSearchingClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSearchingBattleRoomForObserver_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSearchingPrison_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSearchingHub_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSearchingSectorCenter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CJoinClanBattleCooldownEndTs_003Ek__BackingField;

		public IPrimitiveData<UserBattleStateDescription> BattleState
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Room
		{
			[CompilerGenerated]
			get
			{
				return _003CRoom_003Ek__BackingField;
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

		public IPrimitiveData<BattlePartyModeDescription> BattlePartyMode
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePartyMode_003Ek__BackingField;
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

		public IPrimitiveData<BattleUserTypeDescription> BattleUserType
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleUserType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSearchingRobbery
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSearchingRobbery_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSearchingClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSearchingClanBattle_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSearchingBattleRoomForObserver
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSearchingBattleRoomForObserver_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSearchingPrison
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSearchingPrison_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSearchingHub
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSearchingHub_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSearchingSectorCenter
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSearchingSectorCenter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> JoinClanBattleCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CJoinClanBattleCooldownEndTs_003Ek__BackingField;
			}
		}
	}
}
