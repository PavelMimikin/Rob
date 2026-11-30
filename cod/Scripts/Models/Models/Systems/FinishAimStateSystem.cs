using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "aiming", "aimStateModel" })]
	public class FinishAimStateSystem : System<ValueTuple<AimingModel, AimStateModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public FinishAimStateSystem()
			: base(0)
		{
		}
	}
}
