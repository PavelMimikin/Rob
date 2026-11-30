using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Network.Connection;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerEntityViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public ContainerEntityViewUpdater Init(ContainerEntityModel entityModel, LocationContainerEntityView locationContainer, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, InputActions inputActions, IRoomConnection roomConnection, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
