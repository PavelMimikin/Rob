using Framework.Core.Now;

namespace ClientCore.Utils.SmoothValue
{
	public class SmoothValue : ISmoothValue
	{
		private readonly INow _now;

		private readonly float _valueChangeSpeed;

		private long _currentValue;

		private long _targetValue;

		private long _ts;

		public long Value
		{
			get
			{
				return 0L;
			}
		}

		public SmoothValue(INow now, long startValue, float valueChangeSpeed)
		{
		}

		public void Update(long targetValue)
		{
		}

		public void Update()
		{
		}

		private void InnerUpdate()
		{
		}

		public void Reset()
		{
		}

		public void Reset(long startValue)
		{
		}
	}
}
