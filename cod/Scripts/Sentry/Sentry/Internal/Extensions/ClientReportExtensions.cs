using System.Runtime.CompilerServices;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Extensions
{
	internal static class ClientReportExtensions
	{
		[NullableContext(1)]
		public static void RecordDiscardedEvents(this IClientReportRecorder recorder, DiscardReason reason, Envelope envelope)
		{
		}
	}
}
