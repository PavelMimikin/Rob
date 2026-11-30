using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	public class PhysicsSceneTickContactsSolveSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public PhysicsSceneTickContactsSolveSystem(PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
