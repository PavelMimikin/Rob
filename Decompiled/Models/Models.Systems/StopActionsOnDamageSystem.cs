using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterInterrupt;
using Models.Models.EventModel;
using Models.Models.WorldInterruptModel;

namespace Models.Systems;

public class StopActionsOnDamageSystem : System<(IEventModel damagedEvent, CharacterInterruptModel characterInterruptModel)>
{
	private readonly IWorldInterruptModel _worldInterruptModel;

	public StopActionsOnDamageSystem(IWorldInterruptModel worldInterruptModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
