using System;
using System.Runtime.CompilerServices;
using Sentry.Integrations;
using UnityEngine;

namespace Sentry.Unity.Integrations
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class UnityLogHandlerIntegration : ISdkIntegration, ILogHandler
	{
		[Nullable(2)]
		private IHub _hub;

		private SentryUnityOptions _options;

		private ILogHandler _unityLogHandler;

		public void Register(IHub hub, SentryOptions sentryOptions)
		{
		}

		public void LogException(Exception exception, Object context)
		{
		}

		internal void ProcessException(Exception exception, [Nullable(2)] Object context)
		{
		}

		public void LogFormat(LogType logType, [Nullable(2)] Object context, string format, params object[] args)
		{
		}
	}
}
