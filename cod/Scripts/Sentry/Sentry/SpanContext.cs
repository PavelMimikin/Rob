using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public class SpanContext : ITraceContext
	{
		[CompilerGenerated]
		private readonly SpanId _003CSpanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SpanId? _003CParentSpanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SentryId _003CTraceId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SpanStatus? _003CStatus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool? _003CIsSampled_003Ek__BackingField;

		private string _origin;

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

		public SentryId TraceId
		{
			[CompilerGenerated]
			get
			{
				return _003CTraceId_003Ek__BackingField;
			}
		}

		[Nullable(1)]
		[field: Nullable(1)]
		public string Operation
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public SpanStatus? Status
		{
			[CompilerGenerated]
			get
			{
				return _003CStatus_003Ek__BackingField;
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

		public Instrumenter Instrumenter { get; internal set; }

		public string Origin
		{
			get
			{
				return null;
			}
			internal set
			{
			}
		}

		[NullableContext(1)]
		public SpanContext(string operation, SpanId? spanId = null, SpanId? parentSpanId = null, SentryId? traceId = null, [Nullable(2)] string description = null, SpanStatus? status = null, bool? isSampled = null)
		{
		}
	}
}
