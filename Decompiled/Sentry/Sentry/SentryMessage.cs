using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class SentryMessage : ISentryJsonSerializable
{
	public string? Message { get; set; }

	public IEnumerable<object>? Params { get; set; }

	public string? Formatted { get; set; }

	public static implicit operator SentryMessage(string? message)
	{
		return null;
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryMessage FromJson(JsonElement json)
	{
		return null;
	}
}
