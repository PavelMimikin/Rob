using System.Text.Json.Serialization.Converters;

namespace System.Text.Json.Serialization;

public class JsonStringEnumConverter<TEnum> : JsonConverterFactory where TEnum : struct, Enum
{
	private readonly JsonNamingPolicy _namingPolicy;

	private readonly EnumConverterOptions _converterOptions;

	public JsonStringEnumConverter()
	{
	}

	public JsonStringEnumConverter(JsonNamingPolicy? namingPolicy = null, bool allowIntegerValues = true)
	{
	}

	public sealed override bool CanConvert(Type typeToConvert)
	{
		return false;
	}

	public sealed override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
	{
		return null;
	}
}
