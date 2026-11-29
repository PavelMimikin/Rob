using System;

namespace Analytics.Network;

public static class NetworkAnalyticsConfig
{
	public static TimeSpan SendDelay { get; }

	public static float SessionProbability => 0f;

	public static int MaxBatchRecordsCount => 0;
}
