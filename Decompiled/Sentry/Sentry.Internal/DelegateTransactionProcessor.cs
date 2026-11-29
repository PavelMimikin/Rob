using System;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal class DelegateTransactionProcessor : ISentryTransactionProcessor
{
	private readonly Func<SentryTransaction, SentryTransaction?> _func;

	public DelegateTransactionProcessor(Func<SentryTransaction, SentryTransaction?> func)
	{
	}

	public SentryTransaction Process(SentryTransaction transaction)
	{
		return null;
	}
}
