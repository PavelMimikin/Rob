using System;
using UnityEngine;

namespace Utils.CustomLoggers;

public static class CustomLogger
{
	public const string ContextOpen = "[";

	public const string ContextClose = "]";

	[field: ThreadStatic]
	public static bool IsLogging { get; set; }

	[field: ThreadStatic]
	public static string LoggingPrefix { get; set; }

	[field: ThreadStatic]
	public static string LoggingSuffix { get; set; }

	public static ILogger Default { get; }

	public static ILogger Cheat { get; }

	public static ILogger Network { get; }

	public static ILogger Loading { get; }

	public static ILogger EOS { get; }

	public static ILogger Tutorial { get; }

	static CustomLogger()
	{
	}

	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	private static void Init()
	{
	}
}
