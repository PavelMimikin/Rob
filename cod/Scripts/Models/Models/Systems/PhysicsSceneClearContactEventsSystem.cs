using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	public class PhysicsSceneClearContactEventsSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public PhysicsSceneClearContactEventsSystem(PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
