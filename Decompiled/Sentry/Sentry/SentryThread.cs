using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class SentryThread : ISentryJsonSerializable
{
	public int? Id { get; set; }

	public string? Name { get; set; }

	public bool? Crashed { get; set; }

	public bool? Current { get; set; }

	public bool? Main { get; set; }

	public SentryStackTrace? Stacktrace { get; set; }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryThread FromJson(JsonElement json)
	{
		return null;
	}
}
