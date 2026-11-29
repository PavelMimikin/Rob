using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

internal sealed class DebugMeta : ISentryJsonSerializable
{
	public List<DebugImage>? Images { get; set; }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static DebugMeta FromJson(JsonElement json)
	{
		return null;
	}
}
