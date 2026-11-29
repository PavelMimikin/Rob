using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Extensions;

internal static class ClientReportExtensions
{
	public static void RecordDiscardedEvents(this IClientReportRecorder recorder, DiscardReason reason, Envelope envelope)
	{
	}
}
