using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "hitBoxIdModel", "hitBoxAccessModel", "warpedEvent" })]
	public class PrepareHitBoxIdSystem : System<ValueTuple<HitBoxIdModel, IHitBoxAccessModel, IEventModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public PrepareHitBoxIdSystem()
			: base(0)
		{
		}
	}
}
