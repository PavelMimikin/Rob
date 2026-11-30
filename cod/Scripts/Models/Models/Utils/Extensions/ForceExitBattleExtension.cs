using System.Collections.Generic;
using Models.Models.CharacterDeath;
using Models.References;
using Models.References.Battle;

namespace Models.Utils.Extensions
{
	public static class ForceExitBattleExtension
	{
		public static IReadOnlyList<UserTargetBattleDescription> GetTargetBattles(PlayerRoleDescription role, CharacterDeathModel deathModel)
		{
			return null;
		}

		public static bool IsValidTargetBattle(UserTargetBattleDescription targetBattle, IReadOnlyList<UserTargetBattleDescription> targetBattles, BattleModeDescription battleMode, bool isPlayerHasPlot, bool isPlayerSelfSettlement)
		{
			return false;
		}

		private static bool HasAvailableTargetBattle(IReadOnlyList<UserTargetBattleDescription> targetBattles, BattleModeDescription battleMode, bool isPlayerHasPlot, bool isPlayerSelfSettlement)
		{
			return false;
		}
	}
}
