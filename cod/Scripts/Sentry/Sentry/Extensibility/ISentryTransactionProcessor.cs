using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface ISentryTransactionProcessor
	{
		SentryTransaction Process(SentryTransaction transaction);
	}
}
