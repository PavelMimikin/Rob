using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Sentry;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SentryClientExtensions
{
	internal static SentryOptions? SentryOptionsForTestingOnly { get; set; }

	public static SentryId CaptureException(this ISentryClient client, Exception ex)
	{
		return default;
	}

	public static SentryId CaptureMessage(this ISentryClient client, string message, SentryLevel level = SentryLevel.Info)
	{
		return default;
	}

	public static SentryId CaptureFeedback(this ISentryClient client, string message, string? contactEmail = null, string? name = null, string? replayId = null, string? url = null, SentryId? associatedEventId = null, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	public static SentryId CaptureFeedback(this ISentryClient client, SentryFeedback feedback, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	public static void Flush(this ISentryClient client)
	{
	}

	public static void Flush(this ISentryClient client, TimeSpan timeout)
	{
	}

	public static Task FlushAsync(this ISentryClient client)
	{
		return null;
	}

	internal static SentryOptions GetSentryOptions(this ISentryClient clientOrHub)
	{
		return null;
	}

	[Obsolete("WARNING: This method is meant for internal usage only")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static SentryOptions GetInternalSentryOptions(this ISentryClient clientOrHub)
	{
		return null;
	}
}
