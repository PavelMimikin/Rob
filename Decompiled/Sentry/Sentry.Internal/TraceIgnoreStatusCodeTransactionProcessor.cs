using Sentry.Extensibility;

namespace Sentry.Internal;

internal class TraceIgnoreStatusCodeTransactionProcessor : ISentryTransactionProcessor
{
	private readonly SentryOptions _options;

	public TraceIgnoreStatusCodeTransactionProcessor(SentryOptions options)
	{
	}

	public SentryTransaction Process(SentryTransaction transaction)
	{
		return null;
	}
}
