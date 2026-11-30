using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Slot;
using Models.Models.PocketsModel;
using UI;

namespace Game.Battle.Inventory
{
	public class InventorySlotBlockedUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private SlotBlockedView _blockedView;

		private SlotLockedView _lockedView;

		private DraggableItemView _draggableItemView;

		private PointerButtonView _pointerButtonView;

		private IItemMoveContext _itemMoveContext;

		private IPocketsModel _pocketsModel;

		private BlockedSlotsModel _blockedSlotsModel;

		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private BlockedSlotsModel _buyBlockedSlotsModel;

		private BlockedSlotsModel _lockedTraderItemByLocationTier;

		private BlockedSlotsModel _lockedTraderItemByVendorTree;

		private bool? _isInteractable;

		private bool? _isDraggable;

		private bool? _showBlocked;

		private bool? _isLocked;

		private bool? _isBeltEquipped;

		private SlotLockedView.LockType _lockType;

		public InventorySlotBlockedUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext, SlotBlockedView blockedView, SlotLockedView lockedView, DraggableItemView draggableItemView, PointerButtonView pointerButtonView)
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
