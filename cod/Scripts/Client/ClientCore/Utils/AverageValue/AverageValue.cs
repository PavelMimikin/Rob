using System.Collections.Generic;
using Framework.Core.Now;

namespace ClientCore.Utils.AverageValue
{
	public class AverageValue : IAverageValue
	{
		private readonly INow _now;

		private readonly long _period;

		private long _sum;

		private readonly Queue<long> _tsQueue;

		private readonly Queue<long> _valuesQueue;

		private long Now
		{
			get
			{
				return 0L;
			}
		}

		public AverageValue(INow now, long period)
		{
		}

		public void Add(long value)
		{
		}

		public bool TryGetAverage(out float average)
		{
			average = default(float);
			return false;
		}

		public bool TryGetAverage(out float average, out int count)
		{
			average = default(float);
			count = default(int);
			return false;
		}

		public float GetDeviation(float average)
		{
			return 0f;
		}

		public void Clear()
		{
		}

		private void RemoveOldValue()
		{
		}
	}
}
