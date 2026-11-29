using System;
using System.Collections.Generic;
using Sentry.Protocol;

namespace Sentry;

public interface ITransactionTracer : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{
	new string Name { get; set; }

	new bool? IsParentSampled { get; set; }

	IReadOnlyCollection<ISpan> Spans { get; }

	ISpan? GetLastActiveSpan();
}
