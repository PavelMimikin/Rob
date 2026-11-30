using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes
{
	internal sealed class JsonValueOfJsonString : JsonValue
	{
		private readonly ReadOnlyMemory<byte> _value;

		internal JsonValueOfJsonString(ReadOnlyMemory<byte> utf8String, JsonNodeOptions? options)
			: base(null)
		{
		}

		protected override JsonValueKind GetValueKindCore()
		{
			return JsonValueKind.Undefined;
		}

		public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
		{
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
