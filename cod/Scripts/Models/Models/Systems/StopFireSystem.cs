using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.Fire;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "fireModel", "validationModel" })]
	public class StopFireSystem : System<ValueTuple<FireModel, CharacterValidationModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StopFireSystem()
			: base(0)
		{
		}
	}
}
