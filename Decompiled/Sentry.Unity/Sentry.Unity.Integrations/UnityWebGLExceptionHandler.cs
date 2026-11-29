using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations;

internal sealed class UnityWebGLExceptionHandler : ISdkIntegration
{
	private readonly IApplication _application;

	private IHub _hub;

	private SentryUnityOptions _options;

	private ErrorTimeDebounce _errorTimeDebounce;

	internal UnityWebGLExceptionHandler(IApplication? application = null)
	{
	}

	public void Register(IHub hub, SentryOptions sentryOptions)
	{
	}

	internal void OnLogMessageReceived(string message, string stacktrace, LogType logType)
	{
	}

	private void OnQuitting()
	{
	}
}
