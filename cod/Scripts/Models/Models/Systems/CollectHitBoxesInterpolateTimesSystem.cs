using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.PrimitiveModel;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "shotEvent", "fireModel", "indexRollback" })]
	public class CollectHitBoxesInterpolateTimesSystem : System<ValueTuple<IEventModel, FireModel, IPrimitiveModel<long>>>
	{
		private readonly WorldTickData _worldTickData;

		private readonly int _snapshotsHistorySize;

		public CollectHitBoxesInterpolateTimesSystem(WorldTickData worldTickData, int snapshotsHistorySize)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
