using Core.Pool;
using Core.Updater;
using Models.Models.PhysicsScene;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	public class VigilantNpcZoneTriggerUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private BattleNpcModel _battleNpc;

		private VigilantNpcZoneTriggerModel _model;

		private PhysicsSceneModel _physicsSceneModel;

		private IBattleEntitiesModel _battleEntitiesModel;

		public VigilantNpcZoneTriggerUpdater Init(BattleNpcModel battleNpc, VigilantNpcZoneTriggerModel model, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel)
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
