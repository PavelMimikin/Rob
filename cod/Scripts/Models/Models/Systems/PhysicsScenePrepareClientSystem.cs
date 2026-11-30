using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	public class PhysicsScenePrepareClientSystem : System<PhysicsBodyId>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public PhysicsScenePrepareClientSystem(PhysicsSceneModel physicsSceneModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
