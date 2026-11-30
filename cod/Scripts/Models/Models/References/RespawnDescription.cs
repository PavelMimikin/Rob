using Models.Models.CharacterMainMenuExit;
using Models.References.Battle;

namespace Models.References
{
	public static class RespawnDescription
	{
		public static bool CanRespawn(BattleModeDescription battleMode, bool isSettlementPlotOwner, PlayerRoleDescription playerRoleDescription, bool isSuicide, CharacterMainMenuExitModel mainMenuExitModel)
		{
			return false;
		}
	}
}
