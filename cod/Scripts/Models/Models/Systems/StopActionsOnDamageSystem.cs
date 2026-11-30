using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterInterrupt;
using Models.Models.EventModel;
using Models.Models.WorldInterruptModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "damagedEvent", "characterInterruptModel" })]
	public class StopActionsOnDamageSystem : System<ValueTuple<IEventModel, CharacterInterruptModel>>
	{
		private readonly IWorldInterruptModel _worldInterruptModel;

		public StopActionsOnDamageSystem(IWorldInterruptModel worldInterruptModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
