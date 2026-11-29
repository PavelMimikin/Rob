using System;

namespace Game.Global.Analytics;

public static class GameAnalyticsConfig
{
	public static TimeSpan SendDelay { get; }

	public static float SessionProbability => 0f;

	public static int MaxBatchRecordsCount => 0;
}
