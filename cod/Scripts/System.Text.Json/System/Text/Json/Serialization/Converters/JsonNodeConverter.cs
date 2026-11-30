using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class JsonNodeConverter : JsonConverter<JsonNode>
	{
		[CompilerGenerated]
		private static readonly JsonNodeConverter _003CInstance_003Ek__BackingField;

		internal static JsonNodeConverter Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		public override void Write(Utf8JsonWriter writer, JsonNode value, JsonSerializerOptions options)
		{
		}

		public override JsonNode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal static JsonNode ReadAsJsonElement(ref Utf8JsonReader reader, JsonNodeOptions options)
		{
			return null;
		}

		internal static JsonNode ReadAsJsonNode(ref Utf8JsonReader reader, JsonNodeOptions options)
		{
			return null;
		}

		public static JsonNode Create(JsonElement element, JsonNodeOptions? options)
		{
			return null;
		}
	}
}
