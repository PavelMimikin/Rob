using System;
using System.ComponentModel;

namespace Sentry.Extensibility;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class DiagnosticLoggerExtensions
{
	internal static void Log(this SentryOptions options, SentryLevel logLevel, string message, Exception? exception = null, params object?[] args)
	{
	}

	public static void LogDebug<TArg>(this IDiagnosticLogger logger, string message, TArg arg) where TArg : notnull
	{
	}

	internal static void LogDebug<TArg>(this SentryOptions options, string message, TArg arg) where TArg : notnull
	{
	}

	public static void LogDebug<TArg, TArg2>(this IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	internal static void LogDebug<TArg, TArg2>(this SentryOptions options, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	public static void LogDebug<TArg, TArg2, TArg3>(this IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	internal static void LogDebug<TArg, TArg2, TArg3>(this SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	public static void LogDebug(this IDiagnosticLogger logger, string message)
	{
	}

	internal static void LogDebug(this SentryOptions options, string message)
	{
	}

	public static void LogInfo(this IDiagnosticLogger logger, string message)
	{
	}

	internal static void LogInfo(this SentryOptions options, string message)
	{
	}

	public static void LogInfo<TArg>(this IDiagnosticLogger logger, string message, TArg arg) where TArg : notnull
	{
	}

	internal static void LogInfo<TArg>(this SentryOptions options, string message, TArg arg) where TArg : notnull
	{
	}

	public static void LogInfo<TArg, TArg2>(this IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	internal static void LogInfo<TArg, TArg2>(this SentryOptions options, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	public static void LogInfo<TArg, TArg2, TArg3>(this IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	internal static void LogInfo<TArg, TArg2, TArg3>(this SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	public static void LogWarning(this IDiagnosticLogger logger, string message)
	{
	}

	internal static void LogWarning(this SentryOptions options, string message)
	{
	}

	public static void LogWarning(this IDiagnosticLogger logger, Exception exception, string message)
	{
	}

	internal static void LogWarning(this SentryOptions options, Exception exception, string message)
	{
	}

	public static void LogWarning<TArg>(this IDiagnosticLogger logger, string message, TArg arg) where TArg : notnull
	{
	}

	internal static void LogWarning<TArg>(this SentryOptions options, string message, TArg arg) where TArg : notnull
	{
	}

	public static void LogWarning<TArg, TArg2>(this IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	internal static void LogWarning<TArg, TArg2>(this SentryOptions options, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	public static void LogWarning<TArg, TArg2, TArg3>(this IDiagnosticLogger logger, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	internal static void LogWarning<TArg, TArg2, TArg3>(this SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	public static void LogError(this IDiagnosticLogger logger, string message)
	{
	}

	public static void LogError<TArg>(this IDiagnosticLogger logger, string message, TArg arg) where TArg : notnull
	{
	}

	public static void LogError(this IDiagnosticLogger logger, Exception exception, string message)
	{
	}

	internal static void LogError(this SentryOptions options, string message)
	{
	}

	internal static void LogError(this SentryOptions options, Exception exception, string message)
	{
	}

	public static void LogError<TArg>(this IDiagnosticLogger logger, Exception exception, string message, TArg arg) where TArg : notnull
	{
	}

	internal static void LogError<TArg>(this SentryOptions options, Exception exception, string message, TArg arg) where TArg : notnull
	{
	}

	internal static void LogError<TArg>(this SentryOptions options, string message, TArg arg) where TArg : notnull
	{
	}

	public static void LogError<TArg, TArg2>(this IDiagnosticLogger logger, Exception exception, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	internal static void LogError<TArg, TArg2>(this SentryOptions options, Exception exception, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	internal static void LogError<TArg, TArg2>(this SentryOptions options, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	public static void LogError<TArg, TArg2, TArg3>(this IDiagnosticLogger logger, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	internal static void LogError<TArg, TArg2, TArg3>(this SentryOptions options, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	internal static void LogError<TArg, TArg2, TArg3>(this SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	public static void LogError<TArg, TArg2, TArg3, TArg4>(this IDiagnosticLogger logger, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) where TArg : notnull where TArg2 : notnull where TArg3 : notnull where TArg4 : notnull
	{
	}

	internal static void LogError<TArg, TArg2, TArg3, TArg4>(this SentryOptions options, Exception exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) where TArg : notnull where TArg2 : notnull where TArg3 : notnull where TArg4 : notnull
	{
	}

	internal static void LogError<TArg, TArg2, TArg3, TArg4>(this SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) where TArg : notnull where TArg2 : notnull where TArg3 : notnull where TArg4 : notnull
	{
	}

	internal static void LogError<TArg, TArg2, TArg3, TArg4, TArg5>(this SentryOptions options, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5) where TArg : notnull where TArg2 : notnull where TArg3 : notnull where TArg4 : notnull where TArg5 : notnull
	{
	}

	public static void LogFatal(this IDiagnosticLogger logger, string message)
	{
	}

	public static void LogFatal(this IDiagnosticLogger logger, Exception exception, string message)
	{
	}

	internal static void LogFatal(this SentryOptions options, string message)
	{
	}

	internal static void LogFatal(this SentryOptions options, Exception exception, string message)
	{
	}

	internal static void LogIfEnabled(this IDiagnosticLogger logger, SentryLevel level, Exception? exception, string message)
	{
	}

	internal static void LogIfEnabled(this SentryOptions options, SentryLevel level, Exception? exception, string message)
	{
	}

	internal static void LogIfEnabled<TArg>(this IDiagnosticLogger logger, SentryLevel level, Exception? exception, string message, TArg arg) where TArg : notnull
	{
	}

	internal static void LogIfEnabled<TArg>(this SentryOptions options, SentryLevel level, Exception? exception, string message, TArg arg) where TArg : notnull
	{
	}

	internal static void LogIfEnabled<TArg, TArg2>(this IDiagnosticLogger logger, SentryLevel level, Exception? exception, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	internal static void LogIfEnabled<TArg, TArg2>(this SentryOptions options, SentryLevel level, Exception? exception, string message, TArg arg, TArg2 arg2) where TArg : notnull where TArg2 : notnull
	{
	}

	internal static void LogIfEnabled<TArg, TArg2, TArg3>(this IDiagnosticLogger logger, SentryLevel level, Exception? exception, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	internal static void LogIfEnabled<TArg, TArg2, TArg3>(this SentryOptions options, SentryLevel level, Exception? exception, string message, TArg arg, TArg2 arg2, TArg3 arg3) where TArg : notnull where TArg2 : notnull where TArg3 : notnull
	{
	}

	internal static void LogIfEnabled<TArg, TArg2, TArg3, TArg4>(this IDiagnosticLogger logger, SentryLevel level, Exception? exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) where TArg : notnull where TArg2 : notnull where TArg3 : notnull where TArg4 : notnull
	{
	}

	internal static void LogIfEnabled<TArg, TArg2, TArg3, TArg4, TArg5>(this IDiagnosticLogger logger, SentryLevel level, Exception? exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4, TArg5 arg5) where TArg : notnull where TArg2 : notnull where TArg3 : notnull where TArg4 : notnull where TArg5 : notnull
	{
	}

	internal static void LogIfEnabled<TArg, TArg2, TArg3, TArg4>(this SentryOptions options, SentryLevel level, Exception? exception, string message, TArg arg, TArg2 arg2, TArg3 arg3, TArg4 arg4) where TArg : notnull where TArg2 : notnull where TArg3 : notnull where TArg4 : notnull
	{
	}
}
