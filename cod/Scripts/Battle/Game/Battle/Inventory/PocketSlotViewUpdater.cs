using Core.Pool;
using Core.Updater;
using Models.Models.PocketSlotModel;
using Models.Models.PocketsModel;

namespace Game.Battle.Inventory
{
	public class PocketSlotViewUpdater : UpdaterPoolItem, IUpdater
	{
		private IPocketSlotModel _slotModel;

		private IPocketsModel _pocketsModel;

		private InventoryItemView _view;

		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private bool _isInteractable;

		private bool _showBlocked;

		private IItemMoveContext _draggedItem;

		public PocketSlotViewUpdater Init(IPocketSlotModel slotModel, IPocketsModel pocketsModel, InventoryItemView view, InventoryDragAndDropModel inventoryDragAndDropModel)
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
