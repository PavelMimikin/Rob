using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Building.Models;
using Models.Models.PhysicsScene;

namespace Game.Battle.Entities.Building.Updaters
{
	public class CameraZoneTriggerUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private CameraZoneTriggerModel _model;

		private PhysicsSceneModel _physicsSceneModel;

		private IBattleEntitiesModel _battleEntitiesModel;

		public CameraZoneTriggerUpdater Init(CameraZoneTriggerModel model, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		public void Stop()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
