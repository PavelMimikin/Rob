using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Infrastructure;
using Sentry.Protocol;

namespace Sentry;

[DebuggerDisplay("SentryMetric \\{ Type = {Type}, Name = '{Name}', Value = {Value} \\}")]
public abstract class SentryMetric
{
	public required DateTimeOffset Timestamp { get; set; }

	public required SentryId TraceId { get; set; }

	public required SentryMetricType Type { get; set; }

	public required string Name { get; set; }

	internal abstract object Value { get; }

	public SpanId? SpanId { get; set; }

	public string? Unit { get; set; }

	internal SentryAttributes Attributes { get; }

	[SetsRequiredMembers]
	private protected SentryMetric(DateTimeOffset timestamp, SentryId traceId, SentryMetricType type, string name)
	{
	}

	public abstract bool TryGetValue<TValue>(out TValue value) where TValue : struct;

	public bool TryGetAttribute<TAttribute>(string key, [MaybeNullWhen(false)] out TAttribute value) where TAttribute : notnull
	{
		value = default;
		return false;
	}

	public void SetAttribute<TAttribute>(string key, TAttribute value) where TAttribute : notnull
	{
	}

	internal void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	private protected abstract void WriteMetricValueTo(Utf8JsonWriter writer, IDiagnosticLogger? logger);

	private static SentryMetric<T> CreateCore<T>(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, T value, string? unit, Scope? scope) where T : struct
	{
		return null;
	}

	internal static SentryMetric<T> Create<T>(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, T value, string? unit, IEnumerable<KeyValuePair<string, object>>? attributes, Scope? scope) where T : struct
	{
		return null;
	}

	internal static SentryMetric<T> Create<T>(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, T value, string? unit, ReadOnlySpan<KeyValuePair<string, object>> attributes, Scope? scope) where T : struct
	{
		return null;
	}

	private static bool IsSupported<T>() where T : struct
	{
		return false;
	}

	internal static bool IsSupported(Type valueType)
	{
		return false;
	}
}
internal sealed class SentryMetric<T> : SentryMetric where T : struct
{
	private readonly T _value;

	internal override object Value => null;

	[SetsRequiredMembers]
	internal SentryMetric(DateTimeOffset timestamp, SentryId traceId, SentryMetricType type, string name, T value)
		: base(default, default, SentryMetricType.Counter, null)
	{
	}

	public override bool TryGetValue<TValue>(out TValue value)
	{
		value = default;
		return false;
	}

	private protected override void WriteMetricValueTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
