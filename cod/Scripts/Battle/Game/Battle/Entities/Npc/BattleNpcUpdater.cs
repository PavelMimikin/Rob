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
	public class BattleNpcUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		private IStoppedUpdater _vigilantUpdater;

		public BattleNpcUpdater Init(BattleModel battleModel, PhysicsSceneModel physicsSceneModel, NpcView view, BattleNpcModel npcModel, GlobalModel globalModel, InputActions inputActions, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
