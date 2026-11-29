using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.MeleeAttack;

namespace Models.Systems;

public class StartMeleeAttackSystem : System<(IEventModel meleeAttackEvent, MeleeAttackModel meleeAttackModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public StartMeleeAttackSystem()
		: base(0)
	{
	}
}
