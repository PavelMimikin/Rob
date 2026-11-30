using System;
using System.Runtime.CompilerServices;
using Sentry.Infrastructure;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class SentryStructuredLogger
	{
		internal static SentryStructuredLogger Create(IHub hub, SentryOptions options, ISystemClock clock)
		{
			return null;
		}

		internal static SentryStructuredLogger Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval)
		{
			return null;
		}

		protected abstract void CaptureLog(SentryLogLevel level, string template, [Nullable(new byte[] { 2, 1 })] object[] parameters, [Nullable(new byte[] { 2, 1 })] Action<SentryLog> configureLog);

		protected internal abstract void CaptureLog(SentryLog log);

		protected internal abstract void Flush();

		public void LogTrace(string template, params object[] parameters)
		{
		}

		public void LogTrace(Action<SentryLog> configureLog, string template, params object[] parameters)
		{
		}

		public void LogDebug(string template, params object[] parameters)
		{
		}

		public void LogDebug(Action<SentryLog> configureLog, string template, params object[] parameters)
		{
		}

		public void LogInfo(string template, params object[] parameters)
		{
		}

		public void LogInfo(Action<SentryLog> configureLog, string template, params object[] parameters)
		{
		}

		public void LogWarning(string template, params object[] parameters)
		{
		}

		public void LogWarning(Action<SentryLog> configureLog, string template, params object[] parameters)
		{
		}

		public void LogError(string template, params object[] parameters)
		{
		}

		public void LogError(Action<SentryLog> configureLog, string template, params object[] parameters)
		{
		}

		public void LogFatal(string template, params object[] parameters)
		{
		}

		public void LogFatal(Action<SentryLog> configureLog, string template, params object[] parameters)
		{
		}
	}
}
