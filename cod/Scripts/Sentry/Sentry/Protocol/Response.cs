using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class Response : ISentryJsonSerializable, ICloneable<Response>, IUpdatable<Response>, IUpdatable
	{
		[Nullable(1)]
		public const string Type = "response";

		internal RedactedHeaders InternalHeaders { get; private set; }

		public long? BodySize { get; set; }

		public string Cookies { get; set; }

		public object Data { get; set; }

		[Nullable(1)]
		public IDictionary<string, string> Headers
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public short? StatusCode { get; set; }

		internal void AddHeaders([Nullable(new byte[] { 1, 0, 1, 1, 1 })] IEnumerable<KeyValuePair<string, IEnumerable<string>>> headers)
		{
		}

		[NullableContext(1)]
		public Response Clone()
		{
			return null;
		}

		[NullableContext(1)]
		public void UpdateFrom(Response source)
		{
		}

		[NullableContext(1)]
		public void UpdateFrom(object source)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static Response FromJson(JsonElement json)
		{
			return null;
		}
	}
}
