using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

internal class PersistedSessionUpdate : ISentryJsonSerializable
{
	public SessionUpdate Update { get; }

	public DateTimeOffset? PauseTimestamp { get; }

	public bool PendingUnhandled { get; }

	public PersistedSessionUpdate(SessionUpdate update, DateTimeOffset? pauseTimestamp, bool pendingUnhandled = false)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static PersistedSessionUpdate FromJson(JsonElement json)
	{
		return null;
	}
}
