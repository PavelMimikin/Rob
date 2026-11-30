using Game.Battle.EntityModel.Plot;
using Game.Battle.Inventory;

namespace Game.Battle.Entities.Plot
{
	public static class ClientMoneyLaunderingRules
	{
		public static bool IsLaunderingActionExceedsLaunderingCap(IItemMoveContext itemMoveContext, ClientMoneyWorkbenchModel model)
		{
			return false;
		}

		public static bool IsLaunderingActionExceedsLaunderingCap(IItemMoveContext itemMoveContext, int entityId, IBattleEntitiesModel battleEntities)
		{
			return false;
		}

		public static void GetLaunderingModelsByEntityId(int entityId, IBattleEntitiesModel battleEntities, out ClientMoneyWorkbenchModel clientWorkbench)
		{
			clientWorkbench = null;
		}
	}
}
