using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

internal sealed class ProfileInfo : ISentryJsonSerializable
{
	private readonly SentryContexts _contexts;

	public SentryId EventId { get; private set; }

	public DebugMeta DebugMeta { get; set; }

	public SentryContexts Contexts
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SampleProfile Profile { get; set; }

	public DateTimeOffset StartTimestamp { get; set; }

	public string? Environment { get; set; }

	public string? Platform { get; set; }

	public string? Release { get; set; }

	public SentryTransaction? Transaction { get; set; }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
