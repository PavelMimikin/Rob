using Core.Pool;
using Core.Updater;
using Models.Models.PhysicsScene;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	public class VigilantNpcsColliderUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private BattleNpcModel _battleNpc;

		private PhysicsSceneModel _physicsSceneModel;

		private bool _isAware;

		public VigilantNpcsColliderUpdater Init(BattleNpcModel battleNpc, PhysicsSceneModel physicsSceneModel)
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
