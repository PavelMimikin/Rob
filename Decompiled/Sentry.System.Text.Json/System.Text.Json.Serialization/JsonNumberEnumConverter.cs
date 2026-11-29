namespace System.Text.Json.Serialization;

internal sealed class JsonNumberEnumConverter<TEnum> : JsonConverterFactory where TEnum : struct, Enum
{
	public override bool CanConvert(Type typeToConvert)
	{
		return false;
	}

	public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
	{
		return null;
	}
}
