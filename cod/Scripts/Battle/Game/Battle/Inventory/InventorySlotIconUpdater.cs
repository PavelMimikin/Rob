using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Slot;
using Game.Global.Inventory;
using Game.Global.UI;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory
{
	public class InventorySlotIconUpdater : UpdaterPoolItem, IUpdater
	{
		private IInventoryItemModel _model;

		private InventoryIconView _view;

		private ISlotIconView _iconView;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private IItemMoveContext _itemMoveContext;

		public InventorySlotIconUpdater Init(IInventoryItemModel model, InventoryIconView view, ISlotIconView iconView, InventoryItemViewDescriptions inventoryItemViewDescriptions, IItemMoveContext itemMoveContext)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
