using System;
using System.Runtime.CompilerServices;

namespace Utils.CustomLoggers
{
	public class NullLogger : ILogger
	{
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
	}
}
