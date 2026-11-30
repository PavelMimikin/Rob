using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Infrastructure;

namespace Sentry.Internal
{
	internal sealed class DefaultSentryMetricEmitter : SentryMetricEmitter, IDisposable
	{
		[Nullable(1)]
		private readonly IHub _hub;

		[Nullable(1)]
		private readonly SentryOptions _options;

		[Nullable(1)]
		private readonly ISystemClock _clock;

		[Nullable(1)]
		private readonly BatchProcessor<SentryMetric> _batchProcessor;

		[NullableContext(1)]
		internal DefaultSentryMetricEmitter(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval)
		{
		}

		protected override void CaptureMetric<T>(SentryMetricType type, [Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope)
		{
		}

		protected override void CaptureMetric<T>(SentryMetricType type, [Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope)
		{
		}

		protected override void CaptureMetric<T>([Nullable(new byte[] { 1, 0 })] SentryMetric<T> metric)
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
