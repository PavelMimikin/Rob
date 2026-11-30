using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.Armed;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.ProlongedInteraction;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "armedModel", "shotEvent", "fireModel", "aimingModel", "aimStateModel", "prolongedInteractionModel" })]
	public class StartArmedSystem : System<ValueTuple<ArmedModel, IEventModel, FireModel, AimingModel, AimStateModel, ProlongedInteractionModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StartArmedSystem()
			: base(0)
		{
		}
	}
}
