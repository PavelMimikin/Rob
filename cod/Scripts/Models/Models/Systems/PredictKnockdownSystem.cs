using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Knockdown;

namespace Models.Systems
{
	public class PredictKnockdownSystem : System<KnockdownModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public PredictKnockdownSystem()
			: base(0)
		{
		}
	}
}
