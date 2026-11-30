using System;
using System.Collections.Generic;

namespace Game.Battle.AnimationRandomizer
{
	public class WeightedIndexes
	{
		private readonly IReadOnlyList<WeightedIndex> _weightedIndexes;

		private readonly int _weightTotal;

		public WeightedIndexes(IReadOnlyList<WeightedIndex> weightedIndexes)
		{
		}

		public int GetIndex(Random random)
		{
			return 0;
		}
	}
}
