using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.EventModel;

namespace Models.Systems;

public class AimCooldownSystem : System<(IEventModel groundedEvent, AimStateModel aimStateModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public AimCooldownSystem()
		: base(0)
	{
	}
}
