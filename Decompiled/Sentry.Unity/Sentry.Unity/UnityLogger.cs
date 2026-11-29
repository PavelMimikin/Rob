using System;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity;

public class UnityLogger : IDiagnosticLogger
{
	public const string LogTag = "Sentry";

	private readonly SentryOptions _sentryOptions;

	private readonly ILogger _logger;

	public bool IsEnabled(SentryLevel level)
	{
		return false;
	}

	public UnityLogger(SentryUnityOptions sentryUnityOptions)
	{
	}

	internal UnityLogger(SentryOptions sentryOptions, ILogger? logger = null)
	{
	}

	public void Log(SentryLevel logLevel, string? message, Exception? exception = null, params object?[] args)
	{
	}

	internal static LogType GetUnityLogType(SentryLevel logLevel)
	{
		return (LogType)0;
	}

	public override string ToString()
	{
		return null;
	}
}
