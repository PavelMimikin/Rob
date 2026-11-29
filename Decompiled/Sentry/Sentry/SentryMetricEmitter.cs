using System;
using System.Collections.Generic;
using Sentry.Infrastructure;

namespace Sentry;

public abstract class SentryMetricEmitter
{
	internal const string ObsoleteStringUnitForwardCompatibility = "Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.";

	public void EmitCounter<T>(string name, T value) where T : struct
	{
	}

	public void EmitCounter<T>(string name, T value, Scope? scope) where T : struct
	{
	}

	public void EmitCounter<T>(string name, T value, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope = null) where T : struct
	{
	}

	public void EmitCounter<T>(string name, T value, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope = null) where T : struct
	{
	}

	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock)
	{
		return null;
	}

	internal static SentryMetricEmitter Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval)
	{
		return null;
	}

	private protected SentryMetricEmitter()
	{
	}

	private protected abstract void CaptureMetric<T>(SentryMetricType type, string name, T value, string? unit, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope) where T : struct;

	private protected abstract void CaptureMetric<T>(SentryMetricType type, string name, T value, string? unit, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope) where T : struct;

	private protected abstract void CaptureMetric<T>(SentryMetric<T> metric) where T : struct;

	protected internal abstract void Flush();

	public void EmitDistribution<T>(string name, T value) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution<T>(string name, T value, string? unit) where T : struct
	{
	}

	public void EmitDistribution<T>(string name, T value, MeasurementUnit unit) where T : struct
	{
	}

	public void EmitDistribution<T>(string name, T value, Scope? scope) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution<T>(string name, T value, string? unit, Scope? scope) where T : struct
	{
	}

	public void EmitDistribution<T>(string name, T value, MeasurementUnit unit, Scope? scope) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution<T>(string name, T value, string? unit, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope = null) where T : struct
	{
	}

	public void EmitDistribution<T>(string name, T value, MeasurementUnit unit, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope = null) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitDistribution<T>(string name, T value, string? unit, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope = null) where T : struct
	{
	}

	public void EmitDistribution<T>(string name, T value, MeasurementUnit unit, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope = null) where T : struct
	{
	}

	public void EmitGauge<T>(string name, T value) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge<T>(string name, T value, string? unit) where T : struct
	{
	}

	public void EmitGauge<T>(string name, T value, MeasurementUnit unit) where T : struct
	{
	}

	public void EmitGauge<T>(string name, T value, Scope? scope) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge<T>(string name, T value, string? unit, Scope? scope) where T : struct
	{
	}

	public void EmitGauge<T>(string name, T value, MeasurementUnit unit, Scope? scope) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge<T>(string name, T value, string? unit, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope = null) where T : struct
	{
	}

	public void EmitGauge<T>(string name, T value, MeasurementUnit unit, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope = null) where T : struct
	{
	}

	[Obsolete("Custom units may be supported in the future. The String-based overloads are for forward compatibility. The MeasurementUnit-based overloads are currently preferred.")]
	public void EmitGauge<T>(string name, T value, string? unit, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope = null) where T : struct
	{
	}

	public void EmitGauge<T>(string name, T value, MeasurementUnit unit, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope = null) where T : struct
	{
	}
}
