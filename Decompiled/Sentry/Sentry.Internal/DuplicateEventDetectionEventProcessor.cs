using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal class DuplicateEventDetectionEventProcessor : ISentryEventProcessor
{
	private readonly SentryOptions _options;

	private readonly ConditionalWeakTable<object, object?> _capturedObjects;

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
