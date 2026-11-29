using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry;

public sealed class SentryFeedback : ISentryJsonSerializable, ICloneable<SentryFeedback>
{
	internal const string Type = "feedback";

	public string Message { get; set; }

	public string? ContactEmail { get; set; }

	public string? Name { get; set; }

	public string? ReplayId { get; set; }

	public string? Url { get; set; }

	public SentryId? AssociatedEventId { get; set; }

	public SentryFeedback(string message, string? contactEmail = null, string? name = null, string? replayId = null, string? url = null, SentryId? associatedEventId = null)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryFeedback FromJson(JsonElement json)
	{
		return null;
	}

	internal SentryFeedback Clone()
	{
		return null;
	}

	SentryFeedback ICloneable<SentryFeedback>.Clone()
	{
		return null;
	}
}
