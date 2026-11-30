using Core.Updater;
using Game.Battle.Inventory;
using Game.Shared.Models;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotsModel;

namespace Game.Battle.Trunk
{
	public class TrunkViewTabInputUpdater : IUpdater
	{
		private readonly int _entityId;

		private readonly TrunkDialogView _trunkDialogView;

		private readonly InventoryDialogTabsModel _inventoryModelsInventoryTabsModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IUpdater _updater;

		private readonly TrunkModel _trunkModel;

		private TrunkDialogView.TrunkTab _lastTab;

		public TrunkViewTabInputUpdater(int entityId, TrunkModel trunkModel, TrunkDialogView trunkDialogView, IInventoryModel inventoryModel, InventoryDialogTabsModel inventoryModelsInventoryTabsModel, CargoInventoryModel cargoInventoryModel, GlobalUISoundModel uiSoundModel)
		{
		}

		private void OnTabClicked(TrunkDialogView.TrunkTab trunkTab)
		{
		}

		public void Update()
		{
		}

		private void UpdateTabView()
		{
		}

		private TrunkDialogView.TrunkTab GetImportantTab(IInventorySlotsModel inventorySlots, CargoInventoryModel cargoInventoryModel)
		{
			return TrunkDialogView.TrunkTab.Baggage;
		}

		private void UpdateTabActive()
		{
		}

		private void OnBaggageTabClicked()
		{
		}

		private void OnCargoTabClicked()
		{
		}

		private void SetCurrentTab(TrunkDialogView.TrunkTab tab)
		{
		}
	}
}
