using System;

namespace Sentry.Internal;

internal struct SentryStopwatch
{
	private static readonly double StopwatchTicksPerTimeSpanTick;

	private static readonly double StopwatchTicksPerNs;

	private long _startTimestamp;

	private DateTimeOffset _startDateTimeOffset;

	public DateTimeOffset StartDateTimeOffset => default;

	public DateTimeOffset CurrentDateTimeOffset => default;

	public TimeSpan Elapsed => default;

	public ulong ElapsedNanoseconds => 0uL;

	public static SentryStopwatch StartNew()
	{
		return default;
	}

	private long Diff()
	{
		return 0L;
	}
}
