using DevToDev.Analytics.Platform;

namespace DevToDev.Analytics.Internal.Core
{
	internal static class CoreModule
	{
		private static IPlatformAnalytics analytics;

		private static IPlatformUserCard userCard;

		public static IPlatformAnalytics AnalyticsProxy
		{
			get
			{
				return null;
			}
		}

		public static IPlatformUserCard UserCardProxy
		{
			get
			{
				return null;
			}
		}
	}
}
