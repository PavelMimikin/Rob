using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public class SentryCheckIn : ISentryJsonSerializable
{
	public SentryId Id { get; }

	public string MonitorSlug { get; }

	public CheckInStatus Status { get; }

	public TimeSpan? Duration { get; set; }

	public string? Release { get; set; }

	public string? Environment { get; set; }

	internal SentryId? TraceId { get; set; }

	internal SentryMonitorOptions? MonitorOptions { get; set; }

	public SentryCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	private static string ToSnakeCase(CheckInStatus status)
	{
		return null;
	}
}
