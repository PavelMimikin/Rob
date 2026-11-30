using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Sprint;

namespace Models.Systems
{
	public class StopSprintTransitionSystem : System<SprintModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StopSprintTransitionSystem()
			: base(0)
		{
		}
	}
}
