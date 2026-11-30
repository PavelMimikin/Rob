using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class TraceIgnoreStatusCodeTransactionProcessor : ISentryTransactionProcessor
	{
		private readonly SentryOptions _options;

		public TraceIgnoreStatusCodeTransactionProcessor(SentryOptions options)
		{
		}

		public SentryTransaction Process(SentryTransaction transaction)
		{
			return null;
		}
	}
}
