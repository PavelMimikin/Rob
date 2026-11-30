using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Physics.Utils;

namespace Models.Systems
{
	public class PhysicsDebugCollectSubTickTransformSystem : System<int>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public PhysicsDebugCollectSubTickTransformSystem(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void CollectManifoldsForBody(PhysicsBodyId bodyId, ref ManifoldPoint[] manifolds, out int manifoldsCount)
		{
			manifoldsCount = default(int);
		}
	}
}
