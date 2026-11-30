using Models.Models.ClanBattle;
using Models.References.ClanBattle;

namespace Models.Models.ClanBattleMatchmakingRules
{
	public static class ClanBattleTeamRules
	{
		public static int GetLimitForTeam(ClanBattleTeamDescription team, ClanBattleModel clanBattleModel)
		{
			return 0;
		}

		private static int GetCapacityByTeam(ClanBattleTeamDescription team, ClanBattleCompetitorsTeamsSizeDescription sizeDescription)
		{
			return 0;
		}
	}
}
