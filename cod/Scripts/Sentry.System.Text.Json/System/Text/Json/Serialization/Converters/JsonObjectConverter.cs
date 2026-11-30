using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class JsonObjectConverter : JsonConverter<JsonObject>
	{
		internal override void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options)
		{
		}

		internal override void ReadElementAndSetProperty(object obj, string propertyName, ref Utf8JsonReader reader, JsonSerializerOptions options, [ScopedRef] ref ReadStack state)
		{
		}

		public override void Write(Utf8JsonWriter writer, JsonObject value, JsonSerializerOptions options)
		{
		}

		public override JsonObject Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		public static JsonObject ReadObject(ref Utf8JsonReader reader, JsonNodeOptions? options)
		{
			return null;
		}
	}
}
