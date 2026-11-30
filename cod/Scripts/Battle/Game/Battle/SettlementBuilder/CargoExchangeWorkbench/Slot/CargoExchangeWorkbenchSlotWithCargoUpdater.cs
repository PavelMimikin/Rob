using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Cargo;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.InteractRaycast;

namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench.Slot
{
	public class CargoExchangeWorkbenchSlotWithCargoUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private ITargetSubsystem _targetSubsystem;

		private ITargetObject _targetObject;

		private ITargetProvider _targetProvider;

		private CargoSlotView _cargoSlot;

		public CargoExchangeWorkbenchSlotWithCargoUpdater Init(int cargoExchangeWorkbenchEntityId, int slotEntityId, CargoExchangeWorkbenchSlotModel slotModel, BattleModel battleModel, CargoView view, CargoSlotView cargoSlot, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, GlobalModel globalModel, ITargetSubsystem targetSubsystem, InputActions inputActions, InteractRaycastModel interactRaycastModel, INow now, UpdaterPool updaterPool, IRegisterDisposable disposable)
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
