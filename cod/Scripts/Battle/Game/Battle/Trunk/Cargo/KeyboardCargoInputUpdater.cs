using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Inventory;
using Game.Shared.Models;
using Models.Models.CargoInventory;

namespace Game.Battle.Trunk.Cargo
{
	public class KeyboardCargoInputUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public KeyboardCargoInputUpdater Init(CargoInventoryModel cargoInventoryModel, CargoInventoryTabView cargoInventoryView, GlobalUISoundModel uiSoundModel, InventoryDialogModel inventoryDialogModel, BecomeRobberNotificationModel becomeRobberNotificationModel, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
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
