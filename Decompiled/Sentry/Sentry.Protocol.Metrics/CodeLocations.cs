using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol.Metrics;

internal class CodeLocations : ISentryJsonSerializable
{
	public long Timestamp => 0L;

	public CodeLocations(long timestamp, IReadOnlyDictionary<MetricResourceIdentifier, SentryStackFrame> locations)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
