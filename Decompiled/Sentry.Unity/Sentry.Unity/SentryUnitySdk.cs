using System;
using System.IO;

namespace Sentry.Unity;

internal class SentryUnitySdk
{
	private readonly SentryUnityOptions _options;

	private IDisposable _dotnetSdk;

	private FileStream? LockFile;

	private SentryUnitySdk(SentryUnityOptions options)
	{
	}

	internal static SentryUnitySdk Init(SentryUnityOptions options)
	{
		return null;
	}

	public void Close()
	{
	}

	public SentrySdk.CrashedLastRun CrashedLastRun()
	{
		return SentrySdk.CrashedLastRun.Unknown;
	}

	public SentryId CaptureFeedback(string message, string? email, string? name, bool addScreenshot)
	{
		return default;
	}

	internal static void SetUpWindowsPlayerCaching(SentryUnitySdk unitySdk, SentryUnityOptions options)
	{
	}

	internal static void AddIntegrations(SentryUnityOptions options)
	{
	}

	internal static void ConfigureUnsupportedPlatformFallbacks(SentryUnityOptions options, Nullable platform = null)
	{
	}
}
