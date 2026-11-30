using Models.Models.BattleCharacter;
using Models.References;
using Models.References.Battle;

namespace Models.Utils.Extensions
{
	public static class IndexRollbackExtensions
	{
		public static bool CheckSendRollback(BattleModeDescription battleMode, PlayerRoleDescription role, bool canPerformIdleActions, bool isBecomeRobberActive)
		{
			return false;
		}

		public static bool CheckSendRollback(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel)
		{
			return false;
		}
	}
}
