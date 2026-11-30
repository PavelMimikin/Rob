using Core.Updater;
using Game.Battle.Inventory;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogDecreaseSelectedChipModelUpdater : IUpdater
	{
		private readonly RouletteDialogModel _dialogModel;

		private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel;

		public RouletteDialogDecreaseSelectedChipModelUpdater(RouletteDialogModel dialogModel, GroupsInventoryItemsModel groupsInventoryItemsModel)
		{
		}

		public void Update()
		{
		}

		private bool IsSelectedChipEmptyOrInInventory()
		{
			return false;
		}
	}
}
