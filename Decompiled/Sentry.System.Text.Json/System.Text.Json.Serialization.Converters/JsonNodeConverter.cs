using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Converters;

internal sealed class JsonNodeConverter : JsonConverter<JsonNode>
{
	private static JsonNodeConverter s_nodeConverter;

	private static JsonArrayConverter s_arrayConverter;

	private static JsonObjectConverter s_objectConverter;

	private static JsonValueConverter s_valueConverter;

	public static JsonNodeConverter Instance => null;

	public static JsonArrayConverter ArrayConverter => null;

	public static JsonObjectConverter ObjectConverter => null;

	public static JsonValueConverter ValueConverter => null;

	public override void Write(Utf8JsonWriter writer, JsonNode value, JsonSerializerOptions options)
	{
	}

	public override JsonNode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return null;
	}

	public static JsonNode Create(JsonElement element, JsonNodeOptions? options)
	{
		return null;
	}
}
