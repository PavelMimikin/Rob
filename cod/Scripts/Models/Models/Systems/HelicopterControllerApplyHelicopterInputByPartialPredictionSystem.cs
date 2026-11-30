using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Physics.PhysicsBodies;

namespace Models.Systems
{
	public class HelicopterControllerApplyHelicopterInputByPartialPredictionSystem : System<PhysicsBodyId>
	{
		protected override void Tick(ITick tick)
		{
		}

		public HelicopterControllerApplyHelicopterInputByPartialPredictionSystem()
			: base(0)
		{
		}
	}
}
