using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal sealed class DisabledSentryMetricEmitter : SentryMetricEmitter
	{
		[Nullable(1)]
		[CompilerGenerated]
		private static readonly DisabledSentryMetricEmitter _003CInstance_003Ek__BackingField;

		[Nullable(1)]
		internal static DisabledSentryMetricEmitter Instance
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		internal DisabledSentryMetricEmitter()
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
	}
}
