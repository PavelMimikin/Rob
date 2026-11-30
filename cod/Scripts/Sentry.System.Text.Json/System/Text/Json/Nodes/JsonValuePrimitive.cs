using System.Text.Json.Serialization;

namespace System.Text.Json.Nodes
{
	internal sealed class JsonValuePrimitive<TValue> : JsonValue<TValue>
	{
		private static readonly JsonSerializerOptions s_defaultOptions;

		private readonly JsonConverter<TValue> _converter;

		public JsonValuePrimitive(TValue value, JsonConverter<TValue> converter, JsonNodeOptions? options = null)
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
