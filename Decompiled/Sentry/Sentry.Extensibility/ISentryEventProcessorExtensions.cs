namespace Sentry.Extensibility;

internal static class ISentryEventProcessorExtensions
{
	internal static SentryEvent DoProcessEvent(this ISentryEventProcessor processor, SentryEvent @event, SentryHint hint)
	{
		return null;
	}
}
