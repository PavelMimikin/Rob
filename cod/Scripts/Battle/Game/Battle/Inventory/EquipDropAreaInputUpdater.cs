using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.EntityModel.Player;
using Game.Battle.ShopSplit;
using Game.Shared.Models;

namespace Game.Battle.Inventory
{
	public class EquipDropAreaInputUpdater : IUpdater
	{
		private readonly EquipsUiView _equipsUiView;

		private readonly InventoryDragAndDropModel _dragAndDropModel;

		private readonly UseItemsRule _useItemsRule;

		private readonly PlayerEntityModel _playerEntityModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly NotificationError _notificationError;

		private readonly ItemMoveModel _itemMoveModel;

		private readonly ShopSplitModel _shopSplitModel;

		public EquipDropAreaInputUpdater(EquipsUiView equipsUiView, InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError)
		{
		}

		public void Update()
		{
		}

		private bool CanMoveOrSwap(EquipItemMoveContext equipContext, out NotificationError.Type errorType)
		{
			errorType = default(NotificationError.Type);
			return false;
		}
	}
}
