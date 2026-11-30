using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.Player;
using Game.Battle.ShopSplit;
using Game.Shared.Models;

namespace Game.Battle.Inventory
{
	public class PocketDropAreaInputUpdater : IUpdater
	{
		private readonly PlayerEntityModel _playerEntityModel;

		private readonly PocketsUiView _pocketsUiView;

		private readonly InventoryDragAndDropModel _inventoryDragModel;

		private readonly InputActions.BattleActions _battleActions;

		private readonly ItemSplitModel _itemSplitModel;

		private readonly InventorySelectedModel _inventorySelectedModel;

		private readonly ItemMoveModel _itemMoveModel;

		private readonly ShopSplitModel _shopSplitModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly NotificationError _notificationError;

		public PocketDropAreaInputUpdater(InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, PocketsUiView pocketsUiView, InputActions.BattleActions battleActions, PersonalNotificationModel personalNotificationModel, NotificationError notificationError)
		{
		}

		public void Update()
		{
		}
	}
}
