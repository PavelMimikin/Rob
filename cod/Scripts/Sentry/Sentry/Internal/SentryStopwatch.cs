using System;

namespace Sentry.Internal
{
	internal struct SentryStopwatch
	{
		private static readonly double StopwatchTicksPerTimeSpanTick;

		private static readonly double StopwatchTicksPerNs;

		private long _startTimestamp;

		private DateTimeOffset _startDateTimeOffset;

		public DateTimeOffset StartDateTimeOffset
		{
			get
			{
				return default(DateTimeOffset);
			}
		}

		public DateTimeOffset CurrentDateTimeOffset
		{
			get
			{
				return default(DateTimeOffset);
			}
		}

		public TimeSpan Elapsed
		{
			get
			{
				return default(TimeSpan);
			}
		}

		public ulong ElapsedNanoseconds
		{
			get
			{
				return 0uL;
			}
		}

		public static SentryStopwatch StartNew()
		{
			return default(SentryStopwatch);
		}

		private long Diff()
		{
			return 0L;
		}
	}
}
