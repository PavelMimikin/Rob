using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	internal static class ISentryEventProcessorExtensions
	{
		[NullableContext(1)]
		internal static SentryEvent DoProcessEvent(this ISentryEventProcessor processor, SentryEvent @event, SentryHint hint)
		{
			return null;
		}
	}
}
