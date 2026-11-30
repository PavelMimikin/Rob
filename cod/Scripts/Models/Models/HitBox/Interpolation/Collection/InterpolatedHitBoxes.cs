using System.Collections.Generic;
using Models.HitBox.Data;
using Models.Models.HitBoxes;

namespace Models.HitBox.Interpolation.Collection
{
	public class InterpolatedHitBoxes : IInterpolatedHitBoxes
	{
		private readonly HitBoxesModel _hitBoxesModel;

		private HitBoxesData[] _pool;

		private readonly Dictionary<long, int> _cache;

		public InterpolatedHitBoxes(HitBoxesModel hitBoxesModel, int startCount = 5)
		{
		}

		public bool TryGet(long ts, out HitBoxesData hitBoxesData)
		{
			hitBoxesData = null;
			return false;
		}

		public HitBoxesData Get(long ts)
		{
			return null;
		}

		public void Resize(int requiredCount)
		{
		}

		public void Clear()
		{
		}

		private static void InitializePool(HitBoxesData[] pool, int from, int to, HitBoxesModel hitBoxesModel)
		{
		}
	}
}
