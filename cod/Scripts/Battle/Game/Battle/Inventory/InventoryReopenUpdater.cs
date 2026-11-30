using Core.Updater;

namespace Game.Battle.Inventory
{
	public class InventoryReopenUpdater : IUpdater
	{
		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public InventoryReopenUpdater(InventoryDialogModel inventoryDialogModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
