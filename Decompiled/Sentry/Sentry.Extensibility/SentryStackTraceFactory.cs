using System;

namespace Sentry.Extensibility;

public sealed class SentryStackTraceFactory : ISentryStackTraceFactory
{
	private readonly SentryOptions _options;

	public SentryStackTraceFactory(SentryOptions options)
	{
	}

	public SentryStackTrace? Create(Exception? exception = null)
	{
		return null;
	}
}
