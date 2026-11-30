using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class DelegateEventProcessor : ISentryEventProcessor
	{
		private readonly Func<SentryEvent, SentryEvent> _func;

		public DelegateEventProcessor(Func<SentryEvent, SentryEvent> func)
		{
		}

		public SentryEvent Process(SentryEvent @event)
		{
			return null;
		}
	}
}
