using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;
using UI;

namespace Game.Battle.Inventory
{
	public class InventorySlotNewNotificationUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private IItemMoveContext _itemMoveContext;

		private NewAvailableItemsModel _newAvailableItemsModel;

		private IInventorySlotModel _slotModel;

		private InventorySelectedModel _inventorySelectedModel;

		private NewContentIndicatorView _newContentIndicatorView;

		private PointerButtonView _pointerButtonView;

		private InventoryItemDescription _inventoryItemDescription;

		private bool _hasNewNotification;

		public InventorySlotNewNotificationUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext, IInventorySlotModel slotModel, NewContentIndicatorView newContentIndicatorView, PointerButtonView pointerButtonView)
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
