using System.Text.Json.Serialization;

namespace System.Text.Json.Nodes
{
	internal sealed class JsonValuePrimitive<TValue> : JsonValue<TValue>
	{
		private readonly JsonConverter<TValue> _converter;

		private readonly JsonValueKind _valueKind;

		protected override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
		{
		}
	}
}
