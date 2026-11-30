using System;
using Unity.Profiling;

namespace Utils.FrameStatistic
{
	[Serializable]
	public class GcAllocationInFrameCountMetric : ProfilerMetricBase
	{
		public GcAllocationInFrameCountMetric()
			: base(null, default(ProfilerCategory), null, 0f, null)
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
