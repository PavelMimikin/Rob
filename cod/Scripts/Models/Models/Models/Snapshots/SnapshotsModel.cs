using System;
using System.Collections.Generic;

namespace Models.Models.Snapshots
{
	public class SnapshotsModel<T>
	{
		private readonly int _limit;

		private readonly Dictionary<long, int> _tickToArray;

		private readonly long[] _snapshotsTickIndex;

		private readonly T[] _snapshotsData;

		private int _arrayIndex;

		public SnapshotsModel(int limit, Func<T> build)
		{
		}

		public T Add(long tickIndex)
		{
			return default(T);
		}

		private void SetArrayIndexToNext()
		{
		}

		public bool TryGet(long tickIndex, out T data)
		{
			data = default(T);
			return false;
		}
	}
}
