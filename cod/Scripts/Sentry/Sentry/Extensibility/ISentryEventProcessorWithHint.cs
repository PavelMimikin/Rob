using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	public interface ISentryEventProcessorWithHint : ISentryEventProcessor
	{
		[NullableContext(1)]
		SentryEvent Process(SentryEvent @event, SentryHint hint);
	}
}
