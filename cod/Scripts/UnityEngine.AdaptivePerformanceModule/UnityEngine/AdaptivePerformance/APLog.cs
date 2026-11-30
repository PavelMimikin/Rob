using System.Text;

namespace UnityEngine.AdaptivePerformance
{
	internal static class APLog
	{
		public static bool enabled;

		public static readonly StringBuilder s_LogBuilder;

		private static readonly string s_AdaptivePerformancePrefix;

		public static void Debug(string format, params object[] args)
		{
		}

		public static void LogMessage(string format, params object[] args)
		{
		}

		public static bool ShouldLog()
		{
			return false;
		}
	}
}
