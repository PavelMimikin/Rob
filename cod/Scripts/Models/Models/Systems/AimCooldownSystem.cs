using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.EventModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "groundedEvent", "aimStateModel" })]
	public class AimCooldownSystem : System<ValueTuple<IEventModel, AimStateModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public AimCooldownSystem()
			: base(0)
		{
		}
	}
}
