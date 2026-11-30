using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class SentryFeedback : ISentryJsonSerializable, ICloneable<SentryFeedback>
	{
		[Nullable(1)]
		internal const string Type = "feedback";

		[Nullable(1)]
		[field: Nullable(1)]
		public string Message
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		public string ContactEmail { get; set; }

		public string Name { get; set; }

		public string ReplayId { get; set; }

		public string Url { get; set; }

		public SentryId? AssociatedEventId { get; set; }

		public SentryFeedback([Nullable(1)] string message, string contactEmail = null, string name = null, string replayId = null, string url = null, SentryId? associatedEventId = null)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SentryFeedback FromJson(JsonElement json)
		{
			return null;
		}

		[NullableContext(1)]
		internal SentryFeedback Clone()
		{
			return null;
		}

		[NullableContext(1)]
		SentryFeedback ICloneable<SentryFeedback>.Clone()
		{
			return null;
		}
	}
}
