using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Shared.Models;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradesHolderDialogDragAndDropUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDragAndDropModel _dragAndDropModel;

		private ItemMoveModel _itemMoveModel;

		private PlayerClientModel _playerClientModel;

		private NotificationError _notificationError;

		private PersonalNotificationModel _personalNotificationModel;

		private Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> _itemMoveContexts;

		public CarUpgradesHolderDialogDragAndDropUpdater Init(InventoryModels inventoryModels, PlayerClientModel playerClientModel, NotificationError notificationError, PersonalNotificationModel personalNotificationModel, Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> itemMoveContexts)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateSlot(CarUpgradeDialogSlotView slot, CarUpgradeMoveContext moveContext)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
