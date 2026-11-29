using System;

namespace Game.Global.Analytics;

public static class PerformanceMonitoringConfig
{
	public static TimeSpan UserNetworkWindow { get; }

	public static TimeSpan RegionUserNetworkWindow { get; }

	public static TimeSpan BattleNetworkWindow { get; }

	public static TimeSpan NetworkSampleInterval { get; }

	public static TimeSpan AggregateWindowSeconds { get; }

	public static float SessionProbability => 0f;

	public static int FramesCountSendEvent => 0;

	public static int MaxBatchRecordsCount => 0;
}
