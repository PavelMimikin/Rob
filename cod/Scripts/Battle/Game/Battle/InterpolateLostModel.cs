using System;
using System.Collections.Generic;

namespace Game.Battle
{
	internal class InterpolateLostModel
	{
		private readonly Queue<ValueTuple<long, long>> _queue;

		private const int MaxCount = 200;

		public float Val { get; private set; }

		public void Add(long send, long lost)
		{
		}
	}
}
