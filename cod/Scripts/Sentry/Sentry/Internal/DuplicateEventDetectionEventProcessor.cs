using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class DuplicateEventDetectionEventProcessor : ISentryEventProcessor
	{
		private readonly SentryOptions _options;

		[Nullable(new byte[] { 1, 1, 2 })]
		private readonly ConditionalWeakTable<object, object> _capturedObjects;

		public DuplicateEventDetectionEventProcessor(SentryOptions options)
		{
		}

		public SentryEvent Process(SentryEvent @event)
		{
			return null;
		}

		private bool IsDuplicate(Exception ex, SentryId eventId, bool debugLog)
		{
			return false;
		}
	}
}
