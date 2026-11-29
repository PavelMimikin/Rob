using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BreakableCollider;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterValidation;
using Models.Models.MeleeAttack;
using Models.Models.WorldInterruptModel;

namespace Models.Systems;

public class StartColliderBreakingSystem : System<(BreakColliderModel breakColliderModel, CharacterValidationModel validationModel, MeleeAttackModel meleeAttackModel, CharacterInterruptModel interruptModel)>
{
	private readonly ReadOnly.Dictionary<int, BreakableColliderModel> _breakableColliderModels;

	private readonly IWorldInterruptModel _worldInterruptModel;

	public StartColliderBreakingSystem(ReadOnly.Dictionary<int, BreakableColliderModel> breakableColliderModels, IWorldInterruptModel worldInterruptModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
