using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	internal sealed class DebugMeta : ISentryJsonSerializable
	{
		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public List<DebugImage> Images
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static DebugMeta FromJson(JsonElement json)
		{
			return null;
		}
	}
}
