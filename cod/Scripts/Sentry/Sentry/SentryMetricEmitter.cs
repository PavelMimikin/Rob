using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Infrastructure;

namespace Sentry
{
	public abstract class SentryMetricEmitter
	{
		[Nullable(1)]
		internal const string ObsoleteStringUnitForwardCompatibility = "Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.";

		public void EmitCounter<T>([Nullable(1)] string name, T value) where T : struct
		{
		}

		public void EmitCounter<T>([Nullable(1)] string name, T value, [Nullable(2)] Scope scope) where T : struct
		{
		}

		public void EmitCounter<T>([Nullable(1)] string name, T value, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		public void EmitCounter<T>([Nullable(1)] string name, T value, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		[NullableContext(1)]
		internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock)
		{
			return null;
		}

		[NullableContext(1)]
		internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval)
		{
			return null;
		}

		protected abstract void CaptureMetric<T>(SentryMetricType type, [Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope) where T : struct;

		protected abstract void CaptureMetric<T>(SentryMetricType type, [Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope) where T : struct;

		protected abstract void CaptureMetric<T>([Nullable(new byte[] { 1, 0 })] SentryMetric<T> metric) where T : struct;

		protected internal abstract void Flush();

		public void EmitDistribution<T>([Nullable(1)] string name, T value) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitDistribution<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit) where T : struct
		{
		}

		public void EmitDistribution<T>([Nullable(1)] string name, T value, MeasurementUnit unit) where T : struct
		{
		}

		public void EmitDistribution<T>([Nullable(1)] string name, T value, [Nullable(2)] Scope scope) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitDistribution<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(2)] Scope scope) where T : struct
		{
		}

		public void EmitDistribution<T>([Nullable(1)] string name, T value, MeasurementUnit unit, [Nullable(2)] Scope scope) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitDistribution<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		public void EmitDistribution<T>([Nullable(1)] string name, T value, MeasurementUnit unit, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitDistribution<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		public void EmitDistribution<T>([Nullable(1)] string name, T value, MeasurementUnit unit, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		public void EmitGauge<T>([Nullable(1)] string name, T value) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitGauge<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit) where T : struct
		{
		}

		public void EmitGauge<T>([Nullable(1)] string name, T value, MeasurementUnit unit) where T : struct
		{
		}

		public void EmitGauge<T>([Nullable(1)] string name, T value, [Nullable(2)] Scope scope) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitGauge<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(2)] Scope scope) where T : struct
		{
		}

		public void EmitGauge<T>([Nullable(1)] string name, T value, MeasurementUnit unit, [Nullable(2)] Scope scope) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitGauge<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		public void EmitGauge<T>([Nullable(1)] string name, T value, MeasurementUnit unit, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
		public void EmitGauge<T>([Nullable(1)] string name, T value, [Nullable(2)] string unit, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}

		public void EmitGauge<T>([Nullable(1)] string name, T value, MeasurementUnit unit, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope = null) where T : struct
		{
		}
	}
}
