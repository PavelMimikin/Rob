using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryTraceHeader
	{
		internal const string HttpHeaderName = "sentry-trace";

		internal static readonly SentryTraceHeader Empty;

		[CompilerGenerated]
		private readonly SentryId _003CTraceId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SpanId _003CSpanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool? _003CIsSampled_003Ek__BackingField;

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

		public bool? IsSampled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSampled_003Ek__BackingField;
			}
		}

		public SentryTraceHeader(SentryId traceId, SpanId spanSpanId, bool? isSampled)
		{
		}

		public override string ToString()
		{
			return null;
		}

		public static SentryTraceHeader Parse(string value)
		{
			return null;
		}
	}
}
