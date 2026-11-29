using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

internal sealed class TraceMetric : ISentryJsonSerializable
{
	private readonly SentryMetric[] _items;

	public int Length => 0;

	public ReadOnlySpan<SentryMetric> Items => default;

	public TraceMetric(SentryMetric[] metrics)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
