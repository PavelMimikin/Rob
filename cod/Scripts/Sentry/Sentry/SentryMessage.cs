using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class SentryMessage : ISentryJsonSerializable
	{
		public string Message { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public IEnumerable<object> Params
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public string Formatted { get; set; }

		[NullableContext(1)]
		public static implicit operator SentryMessage([Nullable(2)] string message)
		{
			return null;
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SentryMessage FromJson(JsonElement json)
		{
			return null;
		}
	}
}
