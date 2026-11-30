using System;
using System.Runtime.CompilerServices;

namespace Utils.CustomLoggers
{
	public interface ILogger
	{
		void Log(string message, [TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] data);

		void Log(string message, LogEnrichment logEnrichment);

		void LogWarning(string message, [TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] data);

		void LogWarning(string message, LogEnrichment logEnrichment);

		void LogError(string message, [TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] data);

		void LogError(string message, LogEnrichment logEnrichment);

		Exception LogError<TException>(TException exception, LogEnrichment logEnrichment = default(LogEnrichment)) where TException : Exception;
	}
}
