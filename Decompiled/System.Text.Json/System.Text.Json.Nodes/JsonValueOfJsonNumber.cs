using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

internal sealed class JsonValueOfJsonNumber : JsonValue
{
	private readonly byte[] _value;

	internal JsonValueOfJsonNumber(byte[] number, JsonNodeOptions? options)
		: base(null)
	{
	}

	private protected override JsonValueKind GetValueKindCore()
	{
		return JsonValueKind.Undefined;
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

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
	{
	}
}
