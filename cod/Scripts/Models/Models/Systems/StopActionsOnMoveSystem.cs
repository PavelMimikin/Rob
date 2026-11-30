using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterInterrupt;
using Models.Models.WorldTickData;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "characterInterruptModel" })]
	public class StopActionsOnMoveSystem : System<ValueTuple<int, CharacterInterruptModel>>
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
}
