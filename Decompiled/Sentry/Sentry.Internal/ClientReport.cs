using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal class ClientReport : ISentryJsonSerializable
{
	public DateTimeOffset Timestamp { get; }

	public IReadOnlyDictionary<DiscardReasonWithCategory, int> DiscardedEvents { get; }

	public ClientReport(DateTimeOffset timestamp, IReadOnlyDictionary<DiscardReasonWithCategory, int> discardedEvents)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static ClientReport FromJson(JsonElement json)
	{
		return null;
	}
}
