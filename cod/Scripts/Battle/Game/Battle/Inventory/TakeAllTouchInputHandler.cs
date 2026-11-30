using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.Player;
using Game.Battle.Ui;
using Game.Global.Inventory.Reveal.Models;
using Game.Global.TooltipMini;
using Game.Global.UI.Tooltip;
using Game.Shared.Models;
using Models.References.Realm;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class TakeAllTouchInputHandler<TCurrentInventoryModel> : UpdaterPoolItem, IUpdater where TCurrentInventoryModel : CurrentInventoryModel, CurrentInventoryModel.IInventory, CurrentInventoryModel.IExternal
	{
		private readonly List<IUpdater> _updaters;

		public TakeAllTouchInputHandler<TCurrentInventoryModel> Init(InputActions.BattleActions actions, List<IInventoryItemMoveContext> itemMoveContexts, TCurrentInventoryModel currentInventoryModel, InventoryModels inventoryModels, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, ExternalInventoryDialogView dialogView, PlayerClientModel playerClientModel, TooltipModel tooltipModel, TooltipMiniModel tooltipMiniModel, IRevealContainerModel revealContainerModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, SectorDescription sector)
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
