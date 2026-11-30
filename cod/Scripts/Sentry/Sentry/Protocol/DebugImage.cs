using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class DebugImage : ISentryJsonSerializable
	{
		public string Type { get; set; }

		public long? ImageAddress { get; set; }

		public long? ImageSize { get; set; }

		public string DebugId { get; set; }

		public string DebugChecksum { get; set; }

		public string DebugFile { get; set; }

		public string CodeId { get; set; }

		public string CodeFile { get; set; }

		internal Guid? ModuleVersionId { get; set; }

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static DebugImage FromJson(JsonElement json)
		{
			return null;
		}
	}
}
