using Models.References;

namespace Models.Utils.Extensions
{
	public static class UserTargetBattleExtension
	{
		public static bool IsAvailableOnDeath(UserTargetBattleDescription targetBattle, BattleModeDescription battleMode, bool isPlayerHasPlot, bool isPlayerSelfSettlement)
		{
			return false;
		}

		public static bool IsAvailableOnDisconnectOrExit(UserTargetBattleDescription targetBattle, bool isPlayerHasPlot)
		{
			return false;
		}
	}
}
