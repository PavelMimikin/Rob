using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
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

		internal UnityLogger(SentryOptions sentryOptions, [Nullable(2)] ILogger logger = null)
		{
		}

		[NullableContext(2)]
		public void Log(SentryLevel logLevel, string message, Exception exception = null, [Nullable(new byte[] { 1, 2 })] params object[] args)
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
}
