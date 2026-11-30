using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes
{
	internal sealed class JsonValueOfJsonNumber : JsonValue
	{
		private readonly byte[] _value;

		internal JsonValueOfJsonNumber(byte[] number, JsonNodeOptions? options)
			: base(null)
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

		public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
		{
		}
	}
}
