using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.Fire;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "shotInput", "shotEvent", "fireModel" })]
	public class FireSystem : System<ValueTuple<IEventModel, IEventModel, FireModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private bool CheckShotCooldown(FireModel fireModel, long now)
		{
			return false;
		}

		public FireSystem()
			: base(0)
		{
		}
	}
}
