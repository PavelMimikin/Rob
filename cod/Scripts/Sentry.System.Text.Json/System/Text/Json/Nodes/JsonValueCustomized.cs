using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Nodes
{
	internal sealed class JsonValueCustomized<TValue> : JsonValue<TValue>
	{
		private readonly JsonTypeInfo<TValue> _jsonTypeInfo;

		public JsonValueCustomized(TValue value, JsonTypeInfo<TValue> jsonTypeInfo, JsonNodeOptions? options = null)
			: base(default(TValue), (JsonNodeOptions?)null)
		{
		}

		public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
		{
		}

		internal override JsonNode DeepCloneCore()
		{
			return null;
		}
	}
}
