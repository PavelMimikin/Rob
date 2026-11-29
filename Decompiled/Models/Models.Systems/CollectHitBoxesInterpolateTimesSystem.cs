using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.PrimitiveModel;
using Models.Models.WorldTickData;

namespace Models.Systems;

public class CollectHitBoxesInterpolateTimesSystem : System<(IEventModel shotEvent, FireModel fireModel, IPrimitiveModel<long> indexRollback)>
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
