using System;

namespace Utils.CustomLoggers;

public class NullLogger : ILogger
{
	public void Log(string message, params (string key, object value)[] data)
	{
	}

	public void Log(string message, LogEnrichment logEnrichment)
	{
	}

	public void LogWarning(string message, params (string key, object value)[] data)
	{
	}

	public void LogWarning(string message, LogEnrichment logEnrichment)
	{
	}

	public void LogError(string message, params (string key, object value)[] data)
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
