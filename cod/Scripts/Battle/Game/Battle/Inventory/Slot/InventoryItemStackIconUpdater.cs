using Core.Pool;
using Core.Updater;
using Game.Global.Inventory;
using Game.Global.UI;
using Models.References.Inventory;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemStackIconUpdater : UpdaterPoolItem, IUpdater
	{
		private IItemMoveContext _itemMoveContext;

		private InventoryIconView _view;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private InventoryItemDescription _item;

		private int? _count;

		public InventoryItemStackIconUpdater Init(IItemMoveContext itemMoveContext, InventoryIconView view, InventoryItemViewDescriptions inventoryItemViewDescriptions)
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
