using Game.Battle.EntityModel.Player;
using Models.References;

namespace Game.Battle.VendorTree
{
	public static class VendorTreeUnlockRules
	{
		public static bool IsUnlockAvailable(PlayerEntityModel player, BattleModeDescription battleMode)
		{
			return false;
		}

		public static bool IsLockedByRaid(IBattleEntitiesModel battleEntitiesModel, long now)
		{
			return false;
		}
	}
}
