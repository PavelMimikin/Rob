using System;
using System.Collections.Generic;

namespace Game.Battle.EntityModel.Player
{
	public class HitsCacheModel
	{
		public const long MaskActualDuration = 300L;

		public readonly Queue<ValueTuple<long, long>> Ticks;

		public long LastMask { get; set; }

		public long LastTick { get; set; }
	}
}
