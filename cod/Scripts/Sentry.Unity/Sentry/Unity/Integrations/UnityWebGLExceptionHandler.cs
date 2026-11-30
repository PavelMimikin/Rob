using System.Runtime.CompilerServices;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class UnityWebGLExceptionHandler : ISdkIntegration
	{
		private readonly IApplication _application;

		private IHub _hub;

		private SentryUnityOptions _options;

		private ErrorTimeDebounce _errorTimeDebounce;

		[NullableContext(2)]
		internal UnityWebGLExceptionHandler(IApplication application = null)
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
}
