using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	public interface ISentryTransactionProcessorWithHint : ISentryTransactionProcessor
	{
		[NullableContext(1)]
		SentryTransaction Process(SentryTransaction transaction, SentryHint hint);
	}
}
