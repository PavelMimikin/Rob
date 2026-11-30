using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Crouch;

namespace Models.Systems
{
	public class StopCrouchTransitionSystem : System<CrouchModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StopCrouchTransitionSystem()
			: base(0)
		{
		}
	}
}
