using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BecomeRobber;
using Models.Models.EventModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "becomeRobberModel", "selectNotEmptyQuickSlotEvent" })]
	public class StopBecomeRobberSystem : System<ValueTuple<BecomeRobberModel, IEventModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StopBecomeRobberSystem()
			: base(0)
		{
		}
	}
}
