using System;
using Sentry.Internal;

namespace Sentry;

public class SentrySession : ISentrySession
{
	private int _errorCount;

	private int _sequenceNumber;

	private InterlockedBoolean _isMarkedAsPendingUnhandled;

	public SentryId Id { get; }

	public string? DistinctId { get; }

	public DateTimeOffset StartTimestamp { get; }

	public string Release { get; }

	public string? Environment { get; }

	public string? IpAddress { get; }

	public string? UserAgent { get; }

	public int ErrorCount => 0;

	internal bool IsMarkedAsPendingUnhandled => false;

	internal SentrySession(SentryId id, string? distinctId, DateTimeOffset startTimestamp, string release, string? environment, string? ipAddress, string? userAgent)
	{
	}

	public SentrySession(string? distinctId, string release, string? environment)
	{
	}

	public void ReportError()
	{
	}

	internal void MarkUnhandledException()
	{
	}

	internal SessionUpdate CreateUpdate(bool isInitial, DateTimeOffset timestamp, SessionEndStatus? endStatus = null)
	{
		return null;
	}
}
