using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Inventory;
using Game.Shared.Models;
using Models.Models.CargoInventory;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingKeyboardInputHandler : IUpdater
	{
		private readonly IUpdater _updater;

		public ShelvingKeyboardInputHandler(CargoCollectionDialogView cargoCollectionDialogView, InventoryModels inventoryModels, GlobalUISoundModel uiSoundModel, CargoInventoryModel cargoInventoryModel, InventoryDialogModel inventoryDialogModel, BecomeRobberNotificationModel becomeRobberNotificationModel, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
