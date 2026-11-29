using System.Collections.Generic;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal static class SentryEventHelper
{
	public static SentryEvent? ProcessEvent(SentryEvent? evt, IEnumerable<ISentryEventProcessor> processors, SentryHint? hint, SentryOptions options, DataCategory dataCategory)
	{
		return null;
	}

	public static SentryEvent DoBeforeSend(SentryEvent? @event, SentryHint hint, SentryOptions options)
	{
		return null;
	}
}
