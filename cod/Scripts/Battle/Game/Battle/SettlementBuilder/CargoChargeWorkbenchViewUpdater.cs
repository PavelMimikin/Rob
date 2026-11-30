using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global;
using Game.Targets;
using Models.Models.CargoChargeWorkbench;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public CargoChargeWorkbenchViewUpdater Init(CargoChargeWorkbenchModel model, BattleModel battleModel, GlobalModel globalModel, CargoChargeWorkbenchView view, CargoChargeWorkbenchViewDescription viewDescription, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
