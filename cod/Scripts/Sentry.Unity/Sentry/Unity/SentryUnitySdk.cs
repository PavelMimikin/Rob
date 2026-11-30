using System;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SentryUnitySdk
	{
		private readonly SentryUnityOptions _options;

		private IDisposable _dotnetSdk;

		[Nullable(2)]
		private FileStream LockFile;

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

		[NullableContext(2)]
		public SentryId CaptureFeedback([Nullable(1)] string message, string email, string name, bool addScreenshot)
		{
			return default(SentryId);
		}

		internal static void SetUpWindowsPlayerCaching(SentryUnitySdk unitySdk, SentryUnityOptions options)
		{
		}

		internal static void AddIntegrations(SentryUnityOptions options)
		{
		}

		internal static void ConfigureUnsupportedPlatformFallbacks(SentryUnityOptions options, RuntimePlatform? platform = null)
		{
		}
	}
}
