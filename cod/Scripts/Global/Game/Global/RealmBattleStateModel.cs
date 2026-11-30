using Models.Data;
using Models.Models.BattleModeRoomState;
using Models.Models.RegionUserBattleRoom;
using Models.References;
using Models.References.Realm;

namespace Game.Global
{
	public class RealmBattleStateModel
	{
		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly RegionUserClientData _regionUserData;

		private SettlementDescription _lastSettlement;

		private SectorDescription _lastSector;

		public UserBattleStateDescription BattleState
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

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public PlotSlotDescription PlotSlotDescription
		{
			get
			{
				return null;
			}
		}

		public IBattleModeRoomState SettlementRoomState
		{
			get
			{
				return null;
			}
		}

		public IBattleModeRoomState ShooterRoomState
		{
			get
			{
				return null;
			}
		}

		public IBattleModeRoomState ClanBattleRoomState
		{
			get
			{
				return null;
			}
		}

		public IBattleModeRoomState HubRoomState
		{
			get
			{
				return null;
			}
		}

		public IBattleModeRoomState SectorCenterRoomState
		{
			get
			{
				return null;
			}
		}

		public bool IsInSettlement
		{
			get
			{
				return false;
			}
		}

		public bool IsInRealm
		{
			get
			{
				return false;
			}
		}

		public bool IsInClanBattle
		{
			get
			{
				return false;
			}
		}

		public bool IsInSectorCenter
		{
			get
			{
				return false;
			}
		}

		public UserTargetBattleDescription TargetBattle
		{
			get
			{
				return null;
			}
		}

		public bool IsSearchingRobbery
		{
			get
			{
				return false;
			}
		}

		public bool IsSearchingClanBattle
		{
			get
			{
				return false;
			}
		}

		public bool IsSearchingHub
		{
			get
			{
				return false;
			}
		}

		public bool IsSearchingSectorCenter
		{
			get
			{
				return false;
			}
		}

		public RealmBattleStateModel(RegionUserBattleRoomModel battleRoomModel, RegionUserClientData regionUserData)
		{
		}

		public void KeepSettlementRoom()
		{
		}
	}
}
