using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.MeleeAttack;

namespace Models.Systems;

public class StopMeleeAttackSystem : System<(MeleeAttackModel meleeAttackModel, CharacterValidationModel validationModel)>
{
	protected override void Tick(ITick tick)
	{
	}

	public StopMeleeAttackSystem()
		: base(0)
	{
	}
}
