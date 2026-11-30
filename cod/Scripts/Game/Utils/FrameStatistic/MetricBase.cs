using System;
using UnityEngine;

namespace Utils.FrameStatistic
{
	[Serializable]
	public abstract class MetricBase
	{
		[SerializeField]
		private string _label;

		[Range(0.1f, 120f)]
		[SerializeField]
		protected float _sampleDuration;

		[SerializeField]
		private MetricAggregation _aggregations;

		private float _timer;

		private string _cachedString;

		public string Label
		{
			get
			{
				return null;
			}
		}

		public MetricAggregation Aggregations
		{
			get
			{
				return MetricAggregation.None;
			}
		}

		protected MetricBase(string name)
		{
		}

		public virtual void Initialize()
		{
		}

		public virtual void Cleanup()
		{
		}

		public void Tick(float dt)
		{
		}

		public void Calculate()
		{
		}

		public abstract string GetValueFormatted(MetricAggregation type);

		protected abstract void OnCollectData(float dt);

		protected abstract void OnCalculate();

		public abstract void OnReset();
	}
}
