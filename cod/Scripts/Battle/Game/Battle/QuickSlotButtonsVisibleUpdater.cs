using Core.Updater;
using Game.Battle.Ui;
using Game.Global.Inventory;
using Utils.UiState;

namespace Game.Battle
{
	public class QuickSlotButtonsVisibleUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly StateGroup _primaryActionGroup;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private SelectedItemIconType _oldState;

		public QuickSlotButtonsVisibleUpdater(IBattleEntitiesModel battleEntitiesModel, TouchUiView touchUiView, InventoryItemViewDescriptions inventoryItemViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private SelectedItemIconType GetState()
		{
			return SelectedItemIconType.Empty;
		}
	}
}
