using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.CargoProductionWorkbench;
using Models.Models.InteractRaycast;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	internal class CargoProductionWorkbenchViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CargoProductionWorkbenchViewUpdater(CargoProductionWorkbenchModel model, GlobalModel globalModel, BattleModel battleModel, CargoProductionWorkbenchView view, CargoProductionWorkbenchViewDescription viewDescription, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
