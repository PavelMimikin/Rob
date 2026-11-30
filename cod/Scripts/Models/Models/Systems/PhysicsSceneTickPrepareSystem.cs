using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	public class PhysicsSceneTickPrepareSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		public PhysicsSceneTickPrepareSystem(PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
