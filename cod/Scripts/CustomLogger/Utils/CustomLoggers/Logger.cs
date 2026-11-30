using System;
using System.Runtime.CompilerServices;
using System.Text;
using Sentry;
using UnityEngine;

namespace Utils.CustomLoggers
{
	public class Logger : ILogger
	{
		private const string _breadcrumbsType = "default";

		private readonly string _context;

		private readonly string _breadcrumbsCategory;

		public Logger(string context)
		{
		}

		public void Log(string message, [TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] data)
		{
		}

		public void Log(string message, LogEnrichment logEnrichment)
		{
		}

		public void LogWarning(string message, [TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] data)
		{
		}

		public void LogWarning(string message, LogEnrichment logEnrichment)
		{
		}

		public void LogError(string message, [TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] data)
		{
		}

		public void LogError(string message, LogEnrichment logEnrichment)
		{
		}

		public Exception LogError<TException>(TException exception, LogEnrichment logEnrichment = default(LogEnrichment)) where TException : Exception
		{
			return null;
		}

		private void WriteUnityLog(LogType logType, string message, LogEnrichment logEnrichment)
		{
		}

		private void WriteSentryBreadcrumb(string message, BreadcrumbLevel level, LogEnrichment logEnrichment)
		{
		}

		private void WriteSentryIssue(string message, LogEnrichment logEnrichment)
		{
		}

		private void WriteSentryException(Exception exception, LogEnrichment logEnrichment)
		{
		}

		private static StringBuilder AppendParameters(StringBuilder builder, LogEnrichment logEnrichment)
		{
			return null;
		}

		private void ConfigureScope(Scope scope, LogEnrichment logEnrichment)
		{
		}
	}
}
