using Core.Pool;
using Core.Updater;
using Models.Models.PocketSlotModel;

namespace Game.Battle.Inventory
{
	public class PocketSlotModelUpdater : UpdaterPoolItem, IUpdater
	{
		private IPocketSlotModel _slotModel;

		private InventoryModels _inventoryModels;

		private IItemMoveContext _itemMoveContext;

		private InventoryItemView _view;

		private bool _isEmpty;

		public PocketSlotModelUpdater Init(IPocketSlotModel slotModel, InventoryModels inventoryModels, InventoryItemView view, IItemMoveContext itemMoveContext)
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
