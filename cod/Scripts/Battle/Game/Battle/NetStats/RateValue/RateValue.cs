using System.Collections.Generic;
using Framework.Core.Now;

namespace Game.Battle.NetStats.RateValue
{
	public class RateValue : IRateValue
	{
		private readonly INow _now;

		private readonly long _period;

		private long _totalCount;

		private long _periodSum;

		private readonly Queue<long> _tsQueue;

		private readonly Queue<long> _countsQueue;

		public long TotalCount
		{
			get
			{
				return 0L;
			}
		}

		public float PeriodRate
		{
			get
			{
				return 0f;
			}
		}

		private long Now
		{
			get
			{
				return 0L;
			}
		}

		public RateValue(INow now, long period)
		{
		}

		public void Add(long count)
		{
		}

		private void RemoveOldValue()
		{
		}
	}
}
