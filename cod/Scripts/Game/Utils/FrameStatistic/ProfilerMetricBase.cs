using System;
using Unity.Profiling;

namespace Utils.FrameStatistic
{
	[Serializable]
	public abstract class ProfilerMetricBase : FloatBufferMetric
	{
		private ProfilerRecorder _recorder;

		private readonly ProfilerCategory _category;

		private readonly string _statName;

		protected ProfilerMetricBase(string name, ProfilerCategory category, string statName, float multiplier = 1f, string units = " ms")
			: base(null, null, 0f)
		{
		}

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		protected override void OnCollectData(float dt)
		{
		}

		public override void OnReset()
		{
		}
	}
}
