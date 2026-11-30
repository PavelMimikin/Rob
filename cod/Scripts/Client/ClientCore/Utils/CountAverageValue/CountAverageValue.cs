using System.Collections.Generic;

namespace ClientCore.Utils.CountAverageValue
{
	public class CountAverageValue : ICountAverageValue
	{
		private readonly int _count;

		private readonly Queue<long> _valuesQueue;

		private long _average;

		private long _sum;

		public long Average
		{
			get
			{
				return 0L;
			}
		}

		public CountAverageValue(int count)
		{
		}

		public void Add(long value)
		{
		}

		public void Clear()
		{
		}
	}
}
