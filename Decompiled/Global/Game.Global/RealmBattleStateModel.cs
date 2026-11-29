using Models.Data;
using Models.Models.BattleModeRoomState;
using Models.Models.RegionUserBattleRoom;
using Models.References;
using Models.References.Realm;

namespace Game.Global;

public class RealmBattleStateModel
{
	private readonly RegionUserBattleRoomModel _battleRoomModel;

	private readonly RegionUserClientData _regionUserData;

	private SettlementDescription _lastSettlement;

	private SectorDescription _lastSector;

	public UserBattleStateDescription BattleState => null;

	public SettlementDescription Settlement => null;

	public SectorDescription Sector => null;

	public PlotSlotDescription PlotSlotDescription => null;

	public IBattleModeRoomState SettlementRoomState => null;

	public IBattleModeRoomState ShooterRoomState => null;

	public IBattleModeRoomState ClanBattleRoomState => null;

	public IBattleModeRoomState HubRoomState => null;

	public IBattleModeRoomState SectorCenterRoomState => null;

	public bool IsInSettlement => false;

	public bool IsInRealm => false;

	public bool IsInClanBattle => false;

	public bool IsInSectorCenter => false;

	public UserTargetBattleDescription TargetBattle => null;

	public bool IsSearchingRobbery => false;

	public bool IsSearchingClanBattle => false;

	public bool IsSearchingHub => false;

	public bool IsSearchingSectorCenter => false;

	public RealmBattleStateModel(RegionUserBattleRoomModel battleRoomModel, RegionUserClientData regionUserData)
	{
	}

	public void KeepSettlementRoom()
	{
	}
}
