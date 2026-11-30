using System;
using System.Collections.Generic;

namespace Utils.FrameStatistic
{
	[Serializable]
	public abstract class FloatBufferMetric : MetricBase
	{
		protected struct Sample
		{
			public float Value;

			public float Timestamp;
		}

		protected readonly List<Sample> _buffer;

		private readonly List<float> _scratchBuffer;

		private string _unit;

		private float _multiplier;

		private bool _reverseSort;

		private float _valCur;

		private float _valAvg;

		private float _valMin;

		private float _valMax;

		private float _valP50;

		private float _valP99;

		private float _valP99_9;

		private int _valCount;

		protected FloatBufferMetric(string name, string unit, float mult = 1f, bool reverseSort = false)
			: base(null)
		{
		}

		protected void AddSample(float value)
		{
		}

		public override void OnReset()
		{
		}

		protected override void OnCalculate()
		{
		}

		public override string GetValueFormatted(MetricAggregation aggregation)
		{
			return null;
		}

		private float GetPercentileSorted(List<float> sorted, float p)
		{
			return 0f;
		}
	}
}
