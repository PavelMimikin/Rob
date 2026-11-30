using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Inventory;
using Game.Shared.Models;

namespace Game.Battle.Builder
{
	public class BuilderDropAreaInputUpdater : UpdaterPoolItem, IUpdater
	{
		private BuilderSlotsModel _builderSlotsModel;

		private BuilderDialogView _uiView;

		private InventoryIntention _inventoryIntention;

		private PersonalNotificationModel _personalNotificationModel;

		private NotificationError _notificationError;

		private InventoryDragAndDropModel _dragAndDropModel;

		private ItemMoveModel _itemMoveModel;

		private BlockedSlotsModel _blockedSlotsModel;

		public BuilderDropAreaInputUpdater Init(BuilderSlotsModel builderSlotsModel, BuilderDialogView uiView, InventoryModels inventoryModels, InventoryIntention inventoryIntention, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, BlockedSlotsModel blockedSlotsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateSlot(BuilderSlotView view, BuilderSlotModel slotModel)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
