using System;
using Sentry.Extensibility;

namespace Sentry.Infrastructure;

public abstract class DiagnosticLogger : IDiagnosticLogger
{
	private readonly SentryLevel _minimalLevel;

	protected DiagnosticLogger(SentryLevel minimalLevel)
	{
	}

	public bool IsEnabled(SentryLevel level)
	{
		return false;
	}

	public void Log(SentryLevel logLevel, string message, Exception? exception = null, params object?[] args)
	{
	}

	protected abstract void LogMessage(string message);

	private static string ScrubNewlines(string s)
	{
		return null;
	}
}
