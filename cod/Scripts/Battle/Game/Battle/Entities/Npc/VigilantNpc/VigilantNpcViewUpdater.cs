using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global;
using Models.Models.PhysicsScene;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	public class VigilantNpcViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public VigilantNpcViewUpdater Init(BattleNpcModel battleNpc, GlobalModel globalModel, BattleModel battleModel, PhysicsSceneModel physicsSceneModel, NpcView npcView, VigilantNpcView vigilantView, BattleScreenContent screenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
