using System;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BreakableCollider;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterValidation;
using Models.Models.MeleeAttack;
using Models.Models.WorldInterruptModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "breakColliderModel", "validationModel", "meleeAttackModel", "interruptModel" })]
	public class StartColliderBreakingSystem : System<ValueTuple<BreakColliderModel, CharacterValidationModel, MeleeAttackModel, CharacterInterruptModel>>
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
}
