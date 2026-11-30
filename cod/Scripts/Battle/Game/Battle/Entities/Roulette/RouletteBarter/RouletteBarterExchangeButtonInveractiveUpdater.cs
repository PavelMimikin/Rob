using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Battle.Inventory;
using Game.Global;
using Models.Models.InventoryModel;
using UI;

namespace Game.Battle.Entities.Roulette.RouletteBarter
{
	public class RouletteBarterExchangeButtonInveractiveUpdater : UpdaterPoolItem, IUpdater
	{
		private RouletteBarterModel _barterModel;

		private TabData<RouletteInventoryDialogView.RouletteTab> _currentTab;

		private IInventoryModel _playerInventory;

		private ChangedSlotsInventoryModel _changedSlotsInventoryModel;

		private CompositeButtonView _buttonView;

		private RouletteInventoryDialogView.RouletteTab _wasTab;

		private int _recipeIndex;

		public RouletteBarterExchangeButtonInveractiveUpdater Init(RouletteBarterModel barterModel, TabData<RouletteInventoryDialogView.RouletteTab> currentTab, IInventoryModel playerInventory, ChangedSlotsInventoryModel changedSlotsInventoryModel, CompositeButtonView buttonView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsExchangeActive()
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
