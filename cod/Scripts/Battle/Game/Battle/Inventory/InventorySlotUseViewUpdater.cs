using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Slot;

namespace Game.Battle.Inventory
{
	public class InventorySlotUseViewUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _dragModel;

		private SlotDropInfoView _slotDropInfoView;

		private UseItemDragAndDropModel _useItemDragAndDropModel;

		private bool _visible;

		private IItemMoveContext _currentHover;

		public InventorySlotUseViewUpdater Init(InventoryDragAndDropModel dragModel, SlotDropInfoView slotDropInfoView, UseItemDragAndDropModel useItemDragAndDropModel)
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
