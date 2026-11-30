using System.Runtime.CompilerServices;
using Sentry.Unity.Integrations;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class SentryUnityOptionsExtensions
	{
		[NullableContext(2)]
		public static bool ShouldInitializeSdk(this SentryUnityOptions options)
		{
			return false;
		}

		[NullableContext(2)]
		internal static bool ShouldInitializeSdk(this SentryUnityOptions options, IApplication application = null)
		{
			return false;
		}

		internal static bool IsValid(this SentryUnityOptions options)
		{
			return false;
		}

		internal static bool IsNativeSupportEnabled(this SentryUnityOptions options, RuntimePlatform? platform = null)
		{
			return false;
		}

		internal static void SetupUnityLogging(this SentryUnityOptions options)
		{
		}

		public static void DisableUnityLoggingIntegration(this SentryUnityOptions options)
		{
		}

		public static void DisableUnhandledExceptionCapture(this SentryUnityOptions options)
		{
		}

		public static void DisableAnrIntegration(this SentryUnityOptions options)
		{
		}

		public static void DisableBadGatewayExceptionFilter(this SentryUnityOptions options)
		{
		}

		public static void DisableWebExceptionFilter(this SentryUnityOptions options)
		{
		}

		public static void DisableSocketExceptionFilter(this SentryUnityOptions options)
		{
		}
	}
}
