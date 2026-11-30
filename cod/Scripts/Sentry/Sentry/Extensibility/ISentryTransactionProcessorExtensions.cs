using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	internal static class ISentryTransactionProcessorExtensions
	{
		[NullableContext(1)]
		internal static SentryTransaction DoProcessTransaction(this ISentryTransactionProcessor processor, SentryTransaction transaction, SentryHint hint)
		{
			return null;
		}
	}
}
