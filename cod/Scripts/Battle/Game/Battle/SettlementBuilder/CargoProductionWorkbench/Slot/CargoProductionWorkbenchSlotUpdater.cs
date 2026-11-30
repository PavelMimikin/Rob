using Core;
using Core.Updater;
using Game.Battle.EntityModel.Cargo;
using Game.Global;
using Game.Targets;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbenchResultCargoSlot;
using Models.References.Cargo;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench.Slot
{
	internal class CargoProductionWorkbenchSlotUpdater : IUpdater
	{
		private readonly CargoProductionWorkbenchResultCargoSlotModel _slot;

		private readonly BattleScreenContent _content;

		private readonly BattleModel _battle;

		private readonly CargoSlotView _cargoSlotView;

		private readonly GlobalModel _global;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly CargoProductionWorkbenchModel _cargoProductionWorkbenchModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		private CargoDescription _cargo;

		private CargoViewDescription _cargoViewDescription;

		private bool _isInitialized;

		public CargoProductionWorkbenchSlotUpdater(CargoProductionWorkbenchResultCargoSlotModel slot, GlobalModel global, BattleModel battle, CargoSlotView cargoSlotView, BattleScreenContent content, ITargetSubsystem targetSubsystem, CargoProductionWorkbenchModel cargoProductionWorkbenchModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateCargoProduction()
		{
		}
	}
}
