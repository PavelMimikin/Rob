namespace UnityEngine.AdaptivePerformance
{
	internal class BottleneckUtil
	{
		public static PerformanceBottleneck DetermineBottleneck(PerformanceBottleneck prevBottleneck, float averageCpuFrameTime, float averageGpuFrametime, float averageOverallFrametime, float targetFrameTime)
		{
			return PerformanceBottleneck.Unknown;
		}

		private static bool HittingFrameRateLimit(float actualFrameTime, float thresholdFactor, float targetFrameTime)
		{
			return false;
		}
	}
}
