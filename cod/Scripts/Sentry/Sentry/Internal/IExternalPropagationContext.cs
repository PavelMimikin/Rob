using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface IExternalPropagationContext
	{
		[Nullable(2)]
		DynamicSamplingContext DynamicSamplingContext
		{
			[NullableContext(2)]
			get;
		}

		SentryId? TraceId { get; }

		SpanId? SpanId { get; }

		SpanId? ParentSpanId { get; }

		bool IsSampled { get; }

		double? SampleRate { get; }

		double? SampleRand { get; }

		BaggageHeader GetBaggageHeader();

		DynamicSamplingContext GetDynamicSamplingContext(SentryOptions options, IReplaySession replaySession);

		IExternalPropagationContext Snapshot();
	}
}
