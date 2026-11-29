using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

internal sealed class SentryValues<T> : ISentryJsonSerializable where T : notnull
{
	public IEnumerable<T> Values { get; }

	public SentryValues(IEnumerable<T>? values)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
