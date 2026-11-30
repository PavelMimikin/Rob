using System;
using System.Runtime.CompilerServices;
using Sentry.Infrastructure;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DefaultSentryStructuredLogger : SentryStructuredLogger, IDisposable
	{
		private readonly IHub _hub;

		private readonly SentryOptions _options;

		private readonly ISystemClock _clock;

		private readonly BatchProcessor<SentryLog> _batchProcessor;

		internal DefaultSentryStructuredLogger(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval)
		{
		}

		protected override void CaptureLog(SentryLogLevel level, string template, [Nullable(new byte[] { 2, 1 })] object[] parameters, [Nullable(new byte[] { 2, 1 })] Action<SentryLog> configureLog)
		{
		}

		protected internal override void CaptureLog(SentryLog log)
		{
		}

		protected internal override void Flush()
		{
		}

		public void Dispose()
		{
		}
	}
}
