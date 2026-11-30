using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsScene;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;

namespace Models.Systems
{
	public class PhysicsSceneTickContactsUpdateSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly IBroadPhaseCallback _broadPhaseCallback;

		private readonly INarrowPhaseCallback _narrowPhaseCallback;

		public PhysicsSceneTickContactsUpdateSystem(PhysicsSceneModel physicsSceneModel, IBroadPhaseCallback broadPhaseCallback, INarrowPhaseCallback narrowPhaseCallback)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
