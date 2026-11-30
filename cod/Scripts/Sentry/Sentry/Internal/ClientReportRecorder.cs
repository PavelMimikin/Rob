using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Infrastructure;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ClientReportRecorder : IClientReportRecorder
	{
		private readonly SentryOptions _options;

		private readonly ISystemClock _clock;

		private readonly ThreadsafeCounterDictionary<DiscardReasonWithCategory> _discardedEvents;

		internal IReadOnlyDictionary<DiscardReasonWithCategory, int> DiscardedEvents
		{
			get
			{
				return null;
			}
		}

		public ClientReportRecorder(SentryOptions options, [Nullable(2)] ISystemClock clock = null)
		{
		}

		public void RecordDiscardedEvent(DiscardReason reason, DataCategory category, int quantity = 1)
		{
		}

		[NullableContext(2)]
		public ClientReport GenerateClientReport()
		{
			return null;
		}

		public void Load(ClientReport clientReport)
		{
		}
	}
}
