using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Hits;

namespace Models.Systems
{
	public class ApplyHitsModelSystem : System<HitsModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ApplyHitsModelSystem()
			: base(0)
		{
		}
	}
}
