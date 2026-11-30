using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface ISentryEventProcessor
	{
		SentryEvent Process(SentryEvent @event);
	}
}
