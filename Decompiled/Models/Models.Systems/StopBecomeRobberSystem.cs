using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BecomeRobber;
using Models.Models.EventModel;

namespace Models.Systems;

public class StopBecomeRobberSystem : System<(BecomeRobberModel becomeRobberModel, IEventModel selectNotEmptyQuickSlotEvent)>
{
	protected override void Tick(ITick tick)
	{
	}

	public StopBecomeRobberSystem()
		: base(0)
	{
	}
}
