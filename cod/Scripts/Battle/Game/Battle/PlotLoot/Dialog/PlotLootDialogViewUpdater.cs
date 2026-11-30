using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.PlotLoot.Dialog.View;

namespace Game.Battle.PlotLoot.Dialog
{
	public class PlotLootDialogViewUpdater : UpdaterPoolItem, IUpdater
	{
		private PlotLootDialogModel _model;

		private PlotLootDialogView _view;

		private int _itemsCount;

		private int _cargosCount;

		private int _currentTab;

		private int _currentPageIndex;

		public PlotLootDialogViewUpdater Init(PlotLootDialogModel model, PlotLootDialogView view, InventoryDialogFooterView footer, string ownerClan, string ownerName)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateTab()
		{
		}

		private void UpdateItemsCount()
		{
		}

		private void UpdateCargosCount()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
