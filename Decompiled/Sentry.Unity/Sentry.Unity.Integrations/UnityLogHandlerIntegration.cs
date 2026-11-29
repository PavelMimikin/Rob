using System;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations;

internal sealed class UnityLogHandlerIntegration : ISdkIntegration, ILogHandler
{
	private IHub? _hub;

	private SentryUnityOptions _options;

	private ILogHandler _unityLogHandler;

	public void Register(IHub hub, SentryOptions sentryOptions)
	{
	}

	public void LogException(Exception exception, Object context)
	{
	}

	internal void ProcessException(Exception exception, Object? context)
	{
	}

	public void LogFormat(LogType logType, Object? context, string format, params object[] args)
	{
	}
}
