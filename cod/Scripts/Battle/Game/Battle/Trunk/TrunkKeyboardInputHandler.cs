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
	public class TrunkKeyboardInputHandler : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly IUpdater _baggageInputUpdater;

		private readonly IUpdater _cargoInputUpdater;

		private readonly KeyboardMouseTrunkDialogView _trunkDialogView;

		public TrunkKeyboardInputHandler(int entityId, TrunkModel trunkModel, KeyboardMouseTrunkDialogView trunkDialogView, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, InputActions.BattleActions actions, BusySlotsModel busySlotsModel, IRevealContainerModel revealContainerModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, GlobalUISoundModel uiSoundModel, CargoInventoryModel cargoInventoryModel, BattleScreenContent battleScreenContent, PersonalNotificationModel notificationModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
