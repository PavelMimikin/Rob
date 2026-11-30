using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Models.Models.HitBoxes;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeCollisionPointUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDataInterpolationModel _interpolationModel;

		private GrenadeCollisionPointModel _collisionPoint;

		private PhysicsSceneModel _physicsSceneModel;

		private HitBoxesModel _hitBoxesModel;

		private PhysicsBodiesModel _physicsBodiesModel;

		private RaycastModel _raycastModel;

		private const float _collisionPointEps = 0.1f;

		private const float _collisionPointSqrEps = 0.010000001f;

		public GrenadeCollisionPointUpdater Init(GrenadeDataInterpolationModel interpolationModel, GrenadeCollisionPointModel collisionPoint, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, PhysicsBodiesModel physicsBodiesModel, RaycastModel raycastModel)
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
