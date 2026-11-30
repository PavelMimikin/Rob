using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.MeleeAttack;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "meleeAttackEvent", "meleeAttackModel" })]
	public class StartMeleeAttackSystem : System<ValueTuple<IEventModel, MeleeAttackModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public StartMeleeAttackSystem()
			: base(0)
		{
		}
	}
}
