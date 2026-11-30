using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class SentryPropagationContext
	{
		[CompilerGenerated]
		private readonly SentryId _003CTraceId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SpanId _003CSpanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SpanId? _003CParentSpanId_003Ek__BackingField;

		public SentryId TraceId
		{
			[CompilerGenerated]
			get
			{
				return _003CTraceId_003Ek__BackingField;
			}
		}

		public SpanId SpanId
		{
			[CompilerGenerated]
			get
			{
				return _003CSpanId_003Ek__BackingField;
			}
		}

		public SpanId? ParentSpanId
		{
			[CompilerGenerated]
			get
			{
				return _003CParentSpanId_003Ek__BackingField;
			}
		}

		public DynamicSamplingContext DynamicSamplingContext { get; private set; }

		[NullableContext(1)]
		public DynamicSamplingContext GetOrCreateDynamicSamplingContext(SentryOptions options, IReplaySession replaySession)
		{
			return null;
		}

		internal SentryPropagationContext(SentryId traceId, SpanId parentSpanId, DynamicSamplingContext dynamicSamplingContext = null)
		{
		}

		public SentryPropagationContext()
		{
		}

		public SentryPropagationContext(SentryPropagationContext other)
		{
		}

		public static SentryPropagationContext CreateFromHeaders(IDiagnosticLogger logger, SentryTraceHeader traceHeader, BaggageHeader baggageHeader, [Nullable(1)] IReplaySession replaySession)
		{
			return null;
		}
	}
}
