using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class JsonArrayConverter : JsonConverter<JsonArray>
	{
		public override void Write(Utf8JsonWriter writer, JsonArray value, JsonSerializerOptions options)
		{
		}

		public override JsonArray Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal static JsonArray ReadAsJsonElement(ref Utf8JsonReader reader, JsonNodeOptions options)
		{
			return null;
		}

		internal static JsonArray ReadAsJsonNode(ref Utf8JsonReader reader, JsonNodeOptions options)
		{
			return null;
		}
	}
}
