using System.Runtime.CompilerServices;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	public interface ITraceContext
	{
		SpanId SpanId { get; }

		SpanId? ParentSpanId { get; }

		SentryId TraceId { get; }

		[Nullable(1)]
		string Operation
		{
			[NullableContext(1)]
			get;
		}

		string Origin { get; }

		string Description { get; }

		SpanStatus? Status { get; }

		bool? IsSampled { get; }
	}
}
