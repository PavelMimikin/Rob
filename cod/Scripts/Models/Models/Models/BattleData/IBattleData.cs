using Models.Data;
using Models.Data.Clan;
using Models.Data.Role;
using Models.Data.SettingsOverride;
using Models.Data.Settlement;

namespace Models.Models.BattleData
{
	public interface IBattleData
	{
		WorldData WorldData { get; }

		CopsRoleData CopsRoleData { get; }

		CitizensRoleData CitizensRoleData { get; }

		RobbersRoleData RobbersRoleData { get; }

		WorldSettingsOverrideData WorldSettingsOverrideData { get; }

		ShooterData ShooterData { get; }

		SettlementData SettlementData { get; }

		ClanBattleData ClanBattleData { get; }

		ClanBattleTeamPositionsData ClanBattleAttackTeamPositionsData { get; }

		ClanBattleTeamPositionsData ClanBattleDefendTeamPositionsData { get; }
	}
}
