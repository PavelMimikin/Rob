using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel.Player
{
	public class ReceivedDamageModel
	{
		[TupleElementNames(new string[] { "tick", "DamageType", "source" })]
		public readonly Queue<ValueTuple<long, DamageType, DamageSource>> Ticks;

		public long LastUsedTick { get; set; }
	}
}
