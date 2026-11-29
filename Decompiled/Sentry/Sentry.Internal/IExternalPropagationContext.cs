namespace Sentry.Internal;

internal interface IExternalPropagationContext
{
	DynamicSamplingContext? DynamicSamplingContext { get; }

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
