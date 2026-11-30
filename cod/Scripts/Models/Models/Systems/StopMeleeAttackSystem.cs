using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.MeleeAttack;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "meleeAttackModel", "validationModel" })]
	public class StopMeleeAttackSystem : System<ValueTuple<MeleeAttackModel, CharacterValidationModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StopMeleeAttackSystem()
			: base(0)
		{
		}
	}
}
