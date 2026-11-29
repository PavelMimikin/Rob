using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.BattleConnection;
using Models.Models.BattleModeRoomState;
using Models.References;
using Models.References.BattlePartyMode;
using Models.References.Location;
using Models.References.Realm;

namespace Models.Models.RegionUserBattleRoom;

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

	public BattleConnectionModel BattleConnectionModel { get; }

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

	public string Room => null;

	public BattleModeDescription BattleMode => null;

	public BattlePartyModeDescription BattlePartyMode => null;

	public LocationDescription Location => null;

	public SectorDescription Sector => null;

	public SettlementDescription Settlement => null;

	public BattleUserTypeDescription BattleUserType => null;

	public bool IsSearchingBattle => false;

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

	public IBattleModeRoomState SettlementRoomState { get; }

	public IBattleModeRoomState ShooterRoomState { get; }

	public IBattleModeRoomState ClanBattleRoomState { get; }

	public IBattleModeRoomState PrisonRoomState { get; }

	public IBattleModeRoomState HubRoomState { get; }

	public IBattleModeRoomState SectorCenterRoomState { get; }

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
