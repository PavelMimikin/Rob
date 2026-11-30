using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Health;
using Models.Models.TimeEffectsModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "effectsModel", "stateModel", "healthModel" })]
	public class TimeEffectsSystem : System<ValueTuple<ITimeEffectsModel, IBattleCharacterStateModel, HealthModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public TimeEffectsSystem()
			: base(0)
		{
		}
	}
}
