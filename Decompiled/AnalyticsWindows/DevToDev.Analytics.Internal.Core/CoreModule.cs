using DevToDev.Analytics.Platform;

namespace DevToDev.Analytics.Internal.Core;

internal static class CoreModule
{
	private static IPlatformAnalytics analytics;

	private static IPlatformUserCard userCard;

	public static IPlatformAnalytics AnalyticsProxy => null;

	public static IPlatformUserCard UserCardProxy => null;
}
