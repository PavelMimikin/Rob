using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Pages;
using Game.Battle.PlotLoot.Dialog;
using UI;

namespace Game.Battle.Inventory.Cost
{
	public class PagedInventoryCostViewUpdater : UpdaterPoolItem, IUpdater
	{
		private ItemInventoryPaginatorModel _inventoryPagesModel;

		private TextLabel<Money> _totalCostView;

		private PlotLootDialogModel _dialogModel;

		private bool _isVisible;

		public PagedInventoryCostViewUpdater Init(PlotLootDialogModel dialogModel, ItemInventoryPaginatorModel inventoryPagesModel, TextLabel<Money> totalCostView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private int CountCost()
		{
			return 0;
		}

		void IUpdater.Update()
		{
		}
	}
}
