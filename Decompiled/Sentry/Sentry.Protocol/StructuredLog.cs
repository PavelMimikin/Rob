using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

internal sealed class StructuredLog : ISentryJsonSerializable
{
	private readonly SentryLog[] _items;

	public int Length => 0;

	public ReadOnlySpan<SentryLog> Items => default;

	public StructuredLog(SentryLog[] logs)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
