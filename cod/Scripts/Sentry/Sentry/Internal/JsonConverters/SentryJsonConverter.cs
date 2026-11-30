using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sentry.Internal.JsonConverters
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 2 })]
	internal class SentryJsonConverter : JsonConverter<object>
	{
		public override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		public override void Write(Utf8JsonWriter writer, [Nullable(2)] object value, JsonSerializerOptions options)
		{
		}
	}
}
