using System;

namespace Utils.CustomLoggers;

public interface ILogger
{
	void Log(string message, params (string key, object value)[] data);

	void Log(string message, LogEnrichment logEnrichment);

	void LogWarning(string message, params (string key, object value)[] data);

	void LogWarning(string message, LogEnrichment logEnrichment);

	void LogError(string message, params (string key, object value)[] data);

	void LogError(string message, LogEnrichment logEnrichment);

	Exception LogError<TException>(TException exception, LogEnrichment logEnrichment = default(LogEnrichment)) where TException : Exception;
}
