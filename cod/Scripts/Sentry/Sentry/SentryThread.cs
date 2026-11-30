using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class SentryThread : ISentryJsonSerializable
	{
		public int? Id { get; set; }

		public string Name { get; set; }

		public bool? Crashed { get; set; }

		public bool? Current { get; set; }

		public bool? Main { get; set; }

		public SentryStackTrace Stacktrace { get; set; }

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SentryThread FromJson(JsonElement json)
		{
			return null;
		}
	}
}
