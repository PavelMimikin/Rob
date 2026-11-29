using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonMetadataServicesConverter<T> : JsonResumableConverter<T>
{
	internal JsonConverter<T> Converter { get; }

	internal override Type KeyType => null;

	internal override Type ElementType => null;

	internal override JsonConverter NullableElementConverter => null;

	public override bool HandleNull { get; }

	internal override bool ConstructorIsParameterized => false;

	internal override bool SupportsCreateObjectDelegate => false;

	internal override bool CanHaveMetadata => false;

	internal override bool CanPopulate => false;

	public JsonMetadataServicesConverter(JsonConverter<T> converter)
	{
	}

	internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, scoped ref ReadStack state, out T value)
	{
		value = default;
		return false;
	}

	internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal override void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options)
	{
	}
}
