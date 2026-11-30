using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.BattleConnection;
using Models.Models.BattleModeRoomState;
using Models.References;
using Models.References.BattlePartyMode;
using Models.References.Location;
using Models.References.Realm;

namespace Models.Models.RegionUserBattleRoom
{
	public class RegionUserBattleRoomModel
	{
		private readonly IPrimitiveData<UserBattleStateDescription> _battleState;

		private readonly IPrimitiveData<string> _room;

		private readonly IPrimitiveData<BattleModeDescription> _battleMode;

		private readonly IPrimitiveData<BattlePartyModeDescription> _battlePartyMode;

		private readonly IPrimitiveData<LocationDescription> _location;

		private readonly IPrimitiveData<SectorDescription> _sector;

		private readonly IPrimitiveData<SettlementDescription> _settlement;

		private readonly IPrimitiveData<BattleUserTypeDescription> _battleUserType;

		private readonly IPrimitiveData<bool> _isSearchingRobbery;

		private readonly IPrimitiveData<bool> _isSearchingClanBattle;

		private readonly IPrimitiveData<bool> _isSearchingBattleRoomForObserver;

		private readonly IPrimitiveData<bool> _isSearchingPrison;

		private readonly IPrimitiveData<bool> _isSearchingHub;

		private readonly IPrimitiveData<bool> _isSearchingSectorCenter;

		[CompilerGenerated]
		private readonly BattleConnectionModel _003CBattleConnectionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleModeRoomState _003CSettlementRoomState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleModeRoomState _003CShooterRoomState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleModeRoomState _003CClanBattleRoomState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleModeRoomState _003CPrisonRoomState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleModeRoomState _003CHubRoomState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleModeRoomState _003CSectorCenterRoomState_003Ek__BackingField;

		public BattleConnectionModel BattleConnectionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleConnectionModel_003Ek__BackingField;
			}
		}

		public UserBattleStateDescription BattleState
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Room
		{
			get
			{
				return null;
			}
		}

		public BattleModeDescription BattleMode
		{
			get
			{
				return null;
			}
		}

		public BattlePartyModeDescription BattlePartyMode
		{
			get
			{
				return null;
			}
		}

		public LocationDescription Location
		{
			get
			{
				return null;
			}
		}

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public SettlementDescription Settlement
		{
			get
			{
				return null;
			}
		}

		public BattleUserTypeDescription BattleUserType
		{
			get
			{
				return null;
			}
		}

		public bool IsSearchingBattle
		{
			get
			{
				return false;
			}
		}

		public bool IsSearchingRobbery
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsSearchingClanBattle
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsSearchingBattleRoomForObserver
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsSearchingPrison
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsSearchingHub
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsSearchingSectorCenter
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public IBattleModeRoomState SettlementRoomState
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementRoomState_003Ek__BackingField;
			}
		}

		public IBattleModeRoomState ShooterRoomState
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterRoomState_003Ek__BackingField;
			}
		}

		public IBattleModeRoomState ClanBattleRoomState
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleRoomState_003Ek__BackingField;
			}
		}

		public IBattleModeRoomState PrisonRoomState
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonRoomState_003Ek__BackingField;
			}
		}

		public IBattleModeRoomState HubRoomState
		{
			[CompilerGenerated]
			get
			{
				return _003CHubRoomState_003Ek__BackingField;
			}
		}

		public IBattleModeRoomState SectorCenterRoomState
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorCenterRoomState_003Ek__BackingField;
			}
		}

		public RegionUserBattleRoomModel(RegionUserClientPartData clientPart)
		{
		}

		public void SetRoom(string room, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location, SectorDescription sector, SettlementDescription settlement, BattleUserTypeDescription battleUserType)
		{
		}

		public void UnsetRoom()
		{
		}
	}
}
