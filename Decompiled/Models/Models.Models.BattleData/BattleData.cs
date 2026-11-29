using Models.Data;
using Models.Data.Clan;
using Models.Data.Role;
using Models.Data.SettingsOverride;
using Models.Data.Settlement;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Location;

namespace Models.Models.BattleData;

public class BattleData : IBattleData
{
	public WorldData WorldData { get; }

	public CopsRoleData CopsRoleData { get; }

	public CitizensRoleData CitizensRoleData { get; }

	public RobbersRoleData RobbersRoleData { get; }

	public WorldSettingsOverrideData WorldSettingsOverrideData { get; }

	public ShooterData ShooterData { get; }

	public SettlementData SettlementData { get; }

	public ClanBattleData ClanBattleData { get; }

	public ClanBattleTeamPositionsData ClanBattleAttackTeamPositionsData { get; }

	public ClanBattleTeamPositionsData ClanBattleDefendTeamPositionsData { get; }

	public BattleData(LocationDescription location, BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationBoundsModel locationBoundsModel)
	{
	}

	public BattleData(LocationDescription location, BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationBoundsModel locationBoundsModel, SettlementData settlementData)
	{
	}
}
