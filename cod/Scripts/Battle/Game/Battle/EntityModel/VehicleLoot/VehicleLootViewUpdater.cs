using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Targets;

namespace Game.Battle.EntityModel.VehicleLoot
{
	public class VehicleLootViewUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public VehicleLootViewUpdater Init(VehicleLootEntityModel model, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, VehicleLootView view, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
