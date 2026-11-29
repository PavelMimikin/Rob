using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.Fire;

namespace Models.Systems;

public class FireSystem : System<(IEventModel shotInput, IEventModel shotEvent, FireModel fireModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	private bool CheckShotCooldown(FireModel fireModel, long now)
	{
		return false;
	}

	public FireSystem()
		: base(0)
	{
	}
}
