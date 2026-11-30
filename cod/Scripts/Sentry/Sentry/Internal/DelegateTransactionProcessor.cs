using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	internal class DelegateTransactionProcessor : ISentryTransactionProcessor
	{
		[Nullable(new byte[] { 1, 1, 2 })]
		private readonly Func<SentryTransaction, SentryTransaction> _func;

		public DelegateTransactionProcessor([Nullable(new byte[] { 1, 1, 2 })] Func<SentryTransaction, SentryTransaction> func)
		{
		}

		[NullableContext(1)]
		public SentryTransaction Process(SentryTransaction transaction)
		{
			return null;
		}
	}
}
