using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;
using Game.Global;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class VehicleBenchKeyboardMouseInputHandler : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public VehicleBenchKeyboardMouseInputHandler Init(GlobalModel globalModel, BattleModel battleModel, CurrentInventoryModel currentInventoryModel, IVehicleBenchSlotModel[] slots, Dictionary<IVehicleBenchSlotModel, IItemMoveContext> itemMoveContexts, InputActions inputActions, VehicleBenchDialogView dialogView, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
