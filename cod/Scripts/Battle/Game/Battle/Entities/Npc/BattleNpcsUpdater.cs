using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.PhysicsScene;
using Network.Connection;

namespace Game.Battle.Entities.Npc
{
	public class BattleNpcsUpdater : UpdaterPoolItem, IStoppedUpdater, IUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public BattleNpcsUpdater Init(BattleModel battleModel, IEnumerable<BattleNpcModel> battleNpcsModel, PhysicsSceneModel physicsSceneModel, InputActions inputActions, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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

		void IUpdater.Update()
		{
		}
	}
}
