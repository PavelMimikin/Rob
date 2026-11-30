using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes
{
	internal sealed class JsonValueOfElement : JsonValue<JsonElement>
	{
		public JsonValueOfElement(JsonElement value, JsonNodeOptions? options)
			: base(default(JsonElement), (JsonNodeOptions?)null)
		{
		}

		protected override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		public override TypeToConvert GetValue<TypeToConvert>()
		{
			return default(TypeToConvert);
		}

		public override bool TryGetValue<TypeToConvert>([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out TypeToConvert value)
		{
			value = default(TypeToConvert);
			return false;
		}

		public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
		{
		}
	}
}
