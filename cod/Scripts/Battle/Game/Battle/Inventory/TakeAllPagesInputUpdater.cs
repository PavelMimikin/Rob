using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory.Pages;
using Game.Global.Inventory.Reveal.Models;
using Game.Shared.Models;
using Models.Models.InventoryModel;
using UnityEngine.InputSystem;

namespace Game.Battle.Inventory
{
	public class TakeAllPagesInputUpdater : UpdaterPoolItem, IUpdater
	{
		private ItemInventoryPaginatorModel _paginatorModel;

		private InputAction _takeAll;

		private ItemMoveModel _itemMoveModel;

		private PersonalNotificationModel _personalNotificationModel;

		private NotificationError _notificationError;

		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private PlayerClientModel _playerClientModel;

		private IRevealContainerModel _revealContainerModel;

		private readonly List<ExternalItemMoveContext> _takeItems;

		public TakeAllPagesInputUpdater Init(ItemInventoryPaginatorModel paginatorModel, InputAction takeAll, ItemMoveModel itemMoveModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, InventoryDragAndDropModel inventoryDragAndDropModel, PlayerClientModel playerClientModel, IRevealContainerModel revealContainerModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void FillByPage(IInventoryModel inventoryModel, int entityId)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
