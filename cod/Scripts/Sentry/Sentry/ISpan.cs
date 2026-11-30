using System;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry
{
	public interface ISpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
	{
		[Nullable(2)]
		new string Description
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(1)]
		new string Operation
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		new SpanStatus? Status { get; set; }

		[NullableContext(1)]
		ISpan StartChild(string operation);

		void Finish();

		void Finish(SpanStatus status);

		[NullableContext(1)]
		void Finish(Exception exception, SpanStatus status);

		[NullableContext(1)]
		void Finish(Exception exception);
	}
}
