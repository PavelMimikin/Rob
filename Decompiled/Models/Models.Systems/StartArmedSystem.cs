using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.Armed;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.ProlongedInteraction;

namespace Models.Systems;

public class StartArmedSystem : System<(ArmedModel armedModel, IEventModel shotEvent, FireModel fireModel, AimingModel aimingModel, AimStateModel aimStateModel, ProlongedInteractionModel prolongedInteractionModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public StartArmedSystem()
		: base(0)
	{
	}
}
