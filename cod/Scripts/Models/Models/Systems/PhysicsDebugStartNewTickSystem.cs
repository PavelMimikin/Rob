using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsDebug.Models.PhysicsDebugModel;

namespace Models.Systems
{
	public class PhysicsDebugStartNewTickSystem : IUpdateSystem
	{
		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IPhysicsDebugModel _physicsDebugModel;

		public PhysicsDebugStartNewTickSystem(PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
