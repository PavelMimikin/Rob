using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry
{
	public interface ITransactionTracer : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
	{
		[Nullable(1)]
		new string Name
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		new bool? IsParentSampled { get; set; }

		[Nullable(1)]
		IReadOnlyCollection<ISpan> Spans
		{
			[NullableContext(1)]
			get;
		}

		[NullableContext(2)]
		ISpan GetLastActiveSpan();
	}
}
