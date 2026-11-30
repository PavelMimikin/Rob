using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	internal static class SentryEventHelper
	{
		[NullableContext(2)]
		public static SentryEvent ProcessEvent(SentryEvent evt, [Nullable(1)] IEnumerable<ISentryEventProcessor> processors, SentryHint hint, [Nullable(1)] SentryOptions options, DataCategory dataCategory)
		{
			return null;
		}

		[NullableContext(1)]
		public static SentryEvent DoBeforeSend([Nullable(2)] SentryEvent @event, SentryHint hint, SentryOptions options)
		{
			return null;
		}
	}
}
