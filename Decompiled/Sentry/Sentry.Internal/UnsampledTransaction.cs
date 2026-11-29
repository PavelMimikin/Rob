using System;
using System.Collections.Generic;

namespace Sentry.Internal;

internal sealed class UnsampledTransaction : NoOpTransaction
{
	private readonly ConcurrentBagLite<ISpan> _spans;

	private readonly IHub _hub;

	private readonly ITransactionContext _context;

	private readonly SentryOptions? _options;

	private InterlockedBoolean _isFinished;

	internal DynamicSamplingContext? DynamicSamplingContext { get; set; }

	public override bool IsFinished => false;

	public override IReadOnlyCollection<ISpan> Spans => null;

	public override SpanId SpanId => default;

	public override SentryId TraceId => default;

	public override bool? IsSampled => null;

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
