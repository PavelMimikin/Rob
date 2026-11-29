using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sentry.Internal.JsonConverters;

internal class UIntPtrJsonConverter : JsonConverter<UIntPtr>
{
	public override UIntPtr Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return (UIntPtr)0u;
	}

	public override void Write(Utf8JsonWriter writer, UIntPtr value, JsonSerializerOptions options)
	{
	}
}
