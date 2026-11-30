using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Common;
using Game.Global.ModalDialog;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class ItemSplitUpdater : UpdaterPoolItem, IUpdater
	{
		private ModalDialogModel _modalDialogModel;

		private InputActions _inputActions;

		private ItemSplitModel _itemSplitModel;

		private ItemMoveModel _itemMoveModel;

		private InventorySelectedModel _inventorySelectedModel;

		private ItemSplitSliderDialogRules _itemSplitSliderDialogRules;

		private ItemSplitModel.SplitIntention _intention;

		private InventoryItemDescription _currentItemDescription;

		private int _itemCount;

		public ItemSplitUpdater Init(ModalDialogModel modalDialogModel, InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private int GetMaxModelCount()
		{
			return 0;
		}

		void IUpdater.Update()
		{
		}
	}
}
