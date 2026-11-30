using System;

namespace Utils.FrameStatistic
{
	[Serializable]
	public class FpsMetric : FloatBufferMetric
	{
		public FpsMetric()
			: base(null, null, 0f)
		{
		}

		protected override void OnCollectData(float dt)
		{
		}
	}
}
