using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.InteractRaycast;
using Models.References.CargoOpenWorkbench;
using Network.Connection;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchSlotWithCargoUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private ITargetSubsystem _targetSubsystem;

		private ITargetObject _targetObject;

		private ITargetProvider _targetProvider;

		private CargoSlotView _cargoSlot;

		public CargoOpenWorkbenchSlotWithCargoUpdater Init(int slotEntityId, int slotInventoryEntityId, CargoOpenWorkbenchSlotModel slot, BattleModel battle, GlobalLocalizationKeys localizationKeys, CargoView view, CargoSlotView cargoSlot, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, GlobalModel global, IRoomConnection battleRoomConnection, ITargetSubsystem targetSubsystem, InputActions inputActions, CargoWorkbenchTypeDescription workbenchType, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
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
