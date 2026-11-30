using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BreakeColliderModel;

namespace Models.Systems
{
	public class FinishColliderBreakingSystem : System<BreakColliderModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public FinishColliderBreakingSystem()
			: base(0)
		{
		}
	}
}
