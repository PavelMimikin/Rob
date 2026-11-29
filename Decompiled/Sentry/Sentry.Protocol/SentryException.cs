using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

public sealed class SentryException : ISentryJsonSerializable
{
	public string? Type { get; set; }

	public string? Value { get; set; }

	public string? Module { get; set; }

	public int ThreadId { get; set; }

	public SentryStackTrace? Stacktrace { get; set; }

	public Mechanism? Mechanism { get; set; }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryException FromJson(JsonElement json)
	{
		return null;
	}
}
