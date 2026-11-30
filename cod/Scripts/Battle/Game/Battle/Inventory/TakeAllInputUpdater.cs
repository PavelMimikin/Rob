using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.Player;
using Game.Global.Inventory.Reveal.Models;
using Game.Shared.Models;
using Models.Models.InventoryModel;
using Models.References.Realm;
using UnityEngine.InputSystem;

namespace Game.Battle.Inventory
{
	public class TakeAllInputUpdater : UpdaterPoolItem, IUpdater
	{
		private int _entityId;

		private IInventoryModel _inventoryModel;

		private InputAction _takeAll;

		private ItemMoveModel _itemMoveModel;

		private PersonalNotificationModel _personalNotificationModel;

		private NotificationError _notificationError;

		private InventoryDragAndDropModel _inventoryDragAndDropModel;

		private PlayerClientModel _playerClientModel;

		private IRevealContainerModel _revealContainerModel;

		private SectorDescription _sector;

		private readonly List<ExternalItemMoveContext> _takeItems;

		public TakeAllInputUpdater Init(int entityId, IInventoryModel inventoryModel, InputAction takeAll, ItemMoveModel itemMoveModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, InventoryDragAndDropModel inventoryDragAndDropModel, PlayerClientModel playerClientModel, IRevealContainerModel revealContainerModel, SectorDescription sector)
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
