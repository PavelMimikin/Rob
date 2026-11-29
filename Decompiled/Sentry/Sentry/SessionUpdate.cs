using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public class SessionUpdate : ISentrySession, ISentryJsonSerializable
{
	public SentryId Id { get; }

	public string? DistinctId { get; }

	public DateTimeOffset StartTimestamp { get; }

	public string Release { get; }

	public string? Environment { get; }

	public string? IpAddress { get; }

	public string? UserAgent { get; }

	public int ErrorCount { get; }

	public bool IsInitial { get; }

	public DateTimeOffset Timestamp { get; }

	public int SequenceNumber { get; }

	public TimeSpan Duration => default;

	public SessionEndStatus? EndStatus { get; }

	public SessionUpdate(SentryId id, string? distinctId, DateTimeOffset startTimestamp, string release, string? environment, string? ipAddress, string? userAgent, int errorCount, bool isInitial, DateTimeOffset timestamp, int sequenceNumber, SessionEndStatus? endStatus)
	{
	}

	public SessionUpdate(ISentrySession session, bool isInitial, DateTimeOffset timestamp, int sequenceNumber, SessionEndStatus? endStatus)
	{
	}

	public SessionUpdate(SessionUpdate sessionUpdate, bool isInitial, SessionEndStatus? endStatus)
	{
	}

	public SessionUpdate(SessionUpdate sessionUpdate, bool isInitial)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SessionUpdate FromJson(JsonElement json)
	{
		return null;
	}
}
