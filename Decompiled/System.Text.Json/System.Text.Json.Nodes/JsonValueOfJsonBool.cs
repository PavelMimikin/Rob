using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

internal sealed class JsonValueOfJsonBool : JsonValue
{
	private readonly bool _value;

	private JsonValueKind ValueKind => JsonValueKind.Undefined;

	internal JsonValueOfJsonBool(bool value, JsonNodeOptions? options)
		: base(null)
	{
	}

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null)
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
}
