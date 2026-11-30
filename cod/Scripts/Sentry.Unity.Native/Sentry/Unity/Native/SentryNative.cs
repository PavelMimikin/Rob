using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity.Native
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class SentryNative
	{
		private static readonly Dictionary<string, bool> PerDirectoryCrashInfo;

		private static bool ShouldReinstallBackend;

		[Nullable(2)]
		private static IDiagnosticLogger Logger;

		[Nullable(2)]
		private static Action OnQuitting;

		public static void Configure(SentryUnityOptions options)
		{
		}

		internal static void Configure(SentryUnityOptions options, RuntimePlatform platform)
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void ReinstallBackend()
		{
		}
	}
}
