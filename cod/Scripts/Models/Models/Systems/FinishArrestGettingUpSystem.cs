using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.ArrestTarget;
using Models.Models.CharacterValidation;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "validationModel", "arrestTargetModel" })]
	public class FinishArrestGettingUpSystem : System<ValueTuple<CharacterValidationModel, ArrestTargetModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public FinishArrestGettingUpSystem()
			: base(0)
		{
		}
	}
}
