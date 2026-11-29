using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;

namespace Models.Systems;

public class PrepareHitBoxIdSystem : System<(HitBoxIdModel hitBoxIdModel, IHitBoxAccessModel hitBoxAccessModel, IEventModel warpedEvent)>
{
	protected override void Tick(ITick tick)
	{
	}

	public PrepareHitBoxIdSystem()
		: base(0)
	{
	}
}
