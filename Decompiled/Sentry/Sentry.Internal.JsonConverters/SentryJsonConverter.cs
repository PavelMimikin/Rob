using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sentry.Internal.JsonConverters;

internal class SentryJsonConverter : JsonConverter<object?>
{
	public override bool CanConvert(Type typeToConvert)
	{
		return false;
	}

	public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return null;
	}

	public override void Write(Utf8JsonWriter writer, object? value, JsonSerializerOptions options)
	{
	}
}
