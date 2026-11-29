using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterInterrupt;
using Models.Models.WorldTickData;

namespace Models.Systems;

public class StopActionsOnMoveSystem : System<(int id, CharacterInterruptModel characterInterruptModel)>
{
	private readonly WorldTickData _worldTickData;

	public StopActionsOnMoveSystem(WorldTickData worldTickData)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
