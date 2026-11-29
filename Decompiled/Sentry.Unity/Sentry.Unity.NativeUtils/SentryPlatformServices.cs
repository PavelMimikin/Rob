using System;

namespace Sentry.Unity.NativeUtils;

public static class SentryPlatformServices
{
	private static ISentryUnityInfo? _unityInfo;

	public static ISentryUnityInfo UnityInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static Action<SentryUnityOptions>? PlatformConfiguration { get; set; }

	public static void CollectMainThreadData()
	{
	}
}
