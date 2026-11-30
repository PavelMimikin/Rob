using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class UnsampledTransaction : NoOpTransaction
	{
		private readonly ConcurrentBagLite<ISpan> _spans;

		private readonly IHub _hub;

		private readonly ITransactionContext _context;

		[Nullable(2)]
		private readonly SentryOptions _options;

		private InterlockedBoolean _isFinished;

		[Nullable(2)]
		[field: Nullable(2)]
		internal DynamicSamplingContext DynamicSamplingContext
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public override bool IsFinished
		{
			get
			{
				return false;
			}
		}

		public override IReadOnlyCollection<ISpan> Spans
		{
			get
			{
				return null;
			}
		}

		public override SpanId SpanId
		{
			get
			{
				return default(SpanId);
			}
		}

		public override SentryId TraceId
		{
			get
			{
				return default(SentryId);
			}
		}

		public override bool? IsSampled
		{
			get
			{
				return null;
			}
		}

		public double? SampleRate { get; set; }

		public double? SampleRand { get; set; }

		public DiscardReason? DiscardReason { get; set; }

		public override string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override string Operation
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UnsampledTransaction(IHub hub, ITransactionContext context)
		{
		}

		public override void Finish()
		{
		}

		public override void Finish(SpanStatus status)
		{
		}

		public override void Finish(Exception exception, SpanStatus status)
		{
		}

		public override void Finish(Exception exception)
		{
		}

		public override SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		public override ISpan StartChild(string operation)
		{
			return null;
		}

		public ISpan StartChild(string operation, SpanId spanId)
		{
			return null;
		}

		private void ReleaseSpans()
		{
		}
	}
}
