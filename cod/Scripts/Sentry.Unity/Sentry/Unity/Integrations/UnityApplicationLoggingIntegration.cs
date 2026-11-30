using System.Runtime.CompilerServices;
using Sentry.Infrastructure;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class UnityApplicationLoggingIntegration : ISdkIntegration
	{
		private readonly IApplication _application;

		private readonly ISystemClock _clock;

		private ErrorTimeDebounce _errorTimeDebounce;

		private LogTimeDebounce _logTimeDebounce;

		private WarningTimeDebounce _warningTimeDebounce;

		private IHub _hub;

		private SentryUnityOptions _options;

		[NullableContext(2)]
		internal UnityApplicationLoggingIntegration(IApplication application = null, ISystemClock clock = null)
		{
		}

		public void Register(IHub hub, SentryOptions sentryOptions)
		{
		}

		internal void OnLogMessageReceived(string message, string stacktrace, LogType logType)
		{
		}

		private bool IsGettingDebounced(LogType logType)
		{
			return false;
		}

		private void ProcessError(string message, string stacktrace, LogType logType)
		{
		}

		private void ProcessBreadcrumbs(string message, LogType logType)
		{
		}

		private void ProcessStructuredLog(string message, LogType logType)
		{
		}

		private void OnQuitting()
		{
		}

		private static BreadcrumbLevel ToBreadcrumbLevel(LogType logType)
		{
			return BreadcrumbLevel.Info;
		}

		private static SentryLogLevel ToLogLevel(LogType logType)
		{
			return (SentryLogLevel)0;
		}
	}
}
