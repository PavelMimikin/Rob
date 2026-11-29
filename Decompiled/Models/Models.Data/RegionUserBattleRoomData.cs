using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.BattlePartyMode;
using Models.References.Location;
using Models.References.Realm;

namespace Models.Data;

public class RegionUserBattleRoomData : CompositeData
{
	public IPrimitiveData<UserBattleStateDescription> BattleState { get; }

	public IPrimitiveData<string> Room { get; }

	public IPrimitiveData<BattleModeDescription> BattleMode { get; }

	public IPrimitiveData<BattlePartyModeDescription> BattlePartyMode { get; }

	public IPrimitiveData<LocationDescription> Location { get; }

	public IPrimitiveData<SectorDescription> Sector { get; }

	public IPrimitiveData<SettlementDescription> Settlement { get; }

	public IPrimitiveData<BattleUserTypeDescription> BattleUserType { get; }

	public IPrimitiveData<bool> IsSearchingRobbery { get; }

	public IPrimitiveData<bool> IsSearchingClanBattle { get; }

	public IPrimitiveData<bool> IsSearchingBattleRoomForObserver { get; }

	public IPrimitiveData<bool> IsSearchingPrison { get; }

	public IPrimitiveData<bool> IsSearchingHub { get; }

	public IPrimitiveData<bool> IsSearchingSectorCenter { get; }

	public IPrimitiveData<long> JoinClanBattleCooldownEndTs { get; }
}
