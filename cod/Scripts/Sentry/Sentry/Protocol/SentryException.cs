using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class SentryException : ISentryJsonSerializable
	{
		public string Type { get; set; }

		public string Value { get; set; }

		public string Module { get; set; }

		public int ThreadId { get; set; }

		public SentryStackTrace Stacktrace { get; set; }

		public Mechanism Mechanism { get; set; }

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SentryException FromJson(JsonElement json)
		{
			return null;
		}
	}
}
