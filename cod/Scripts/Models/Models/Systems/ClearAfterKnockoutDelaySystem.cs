using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockout;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "stateModel", "knockoutModel" })]
	public class ClearAfterKnockoutDelaySystem : System<ValueTuple<IBattleCharacterStateModel, KnockoutModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ClearAfterKnockoutDelaySystem()
			: base(0)
		{
		}
	}
}
