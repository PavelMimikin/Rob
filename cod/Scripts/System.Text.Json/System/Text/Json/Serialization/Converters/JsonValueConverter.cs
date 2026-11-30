using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class JsonValueConverter : JsonConverter<JsonValue>
	{
		public override void Write(Utf8JsonWriter writer, JsonValue value, JsonSerializerOptions options)
		{
		}

		public override JsonValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal static JsonValue ReadNonNullPrimitiveValue(ref Utf8JsonReader reader, JsonNodeOptions options)
		{
			return null;
		}
	}
}
