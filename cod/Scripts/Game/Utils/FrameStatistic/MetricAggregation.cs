using System;

namespace Utils.FrameStatistic
{
	[Flags]
	public enum MetricAggregation
	{
		None = 0,
		Current = 1,
		Average = 2,
		Min = 4,
		Max = 8,
		P50 = 0x10,
		P99 = 0x20,
		P99_9 = 0x40,
		Count = 0x80
	}
}
