using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Infrastructure
{
	[NullableContext(1)]
	[Nullable(0)]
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

		public void Log(SentryLevel logLevel, string message, [Nullable(2)] Exception exception = null, [Nullable(new byte[] { 1, 2 })] params object[] args)
		{
		}

		protected abstract void LogMessage(string message);

		private static string ScrubNewlines(string s)
		{
			return null;
		}
	}
}
