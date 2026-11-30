using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Inventory;
using Game.Global.Inventory.Reveal.Models;
using Game.Global.TooltipMini;
using Game.Shared.Models;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Trunk
{
	public class TrunkTouchInputHandler : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly IUpdater _baggageInputUpdater;

		private readonly IUpdater _cargoInputUpdater;

		private readonly TouchTrunkDialogView _trunkDialogView;

		public TrunkTouchInputHandler(int entityId, TrunkModel trunkModel, TouchTrunkDialogView trunkDialogView, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InputActions.BattleActions actions, BattleModel battleModel, IRevealContainerModel revealContainerModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, GlobalUISoundModel uiSoundModel, CargoInventoryModel cargoInventoryModel, BattleScreenContent battleScreenContent, PersonalNotificationModel notificationModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
