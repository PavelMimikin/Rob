using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

internal sealed class JsonValueOfJsonString : JsonValue
{
	private readonly ReadOnlyMemory<byte> _value;

	internal JsonValueOfJsonString(ReadOnlyMemory<byte> utf8String, JsonNodeOptions? options)
		: base(null)
	{
	}

	private protected override JsonValueKind GetValueKindCore()
	{
		return JsonValueKind.Undefined;
	}

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
	{
	}

	public override T GetValue<T>()
	{
		return default;
	}

	public override bool TryGetValue<T>([NotNullWhen(true)] out T value)
	{
		value = default;
		return false;
	}
}
