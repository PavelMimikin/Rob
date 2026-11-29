using System;
using System.Collections.Generic;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity.Native;

public static class SentryNative
{
	private static readonly Dictionary<string, bool> PerDirectoryCrashInfo;

	private static bool ShouldReinstallBackend;

	private static IDiagnosticLogger? Logger;

	private static Action? OnQuitting;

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
