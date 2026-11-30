using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes
{
	internal sealed class JsonValueOfJsonBool : JsonValue
	{
		private readonly bool _value;

		private JsonValueKind ValueKind
		{
			get
			{
				return JsonValueKind.Undefined;
			}
		}

		internal JsonValueOfJsonBool(bool value, JsonNodeOptions? options)
			: base(null)
		{
		}

		public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
		{
		}

		protected override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		public override T GetValue<T>()
		{
			return default(T);
		}

		public override bool TryGetValue<T>([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T value)
		{
			value = default(T);
			return false;
		}
	}
}
