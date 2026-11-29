using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

public abstract class JsonValue : JsonNode
{
	private protected JsonValue(JsonNodeOptions? options)
	{
	}

	public abstract bool TryGetValue<T>([NotNullWhen(true)] out T? value);

	internal static JsonValue? CreateFromElement(ref readonly JsonElement element, JsonNodeOptions? options = null)
	{
		return null;
	}
}
[DebuggerDisplay("{ToJsonString(),nq}")]
[DebuggerTypeProxy(typeof(JsonValue<>.DebugView))]
internal abstract class JsonValue<TValue> : JsonValue
{
	[ExcludeFromCodeCoverage]
	[DebuggerDisplay("{Json,nq}")]
	private sealed class DebugView
	{
	}

	internal readonly TValue Value;

	private static readonly JsonValueKind? s_valueKind;

	protected JsonValue(TValue value, JsonNodeOptions? options)
		: base(null)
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

	private static JsonValueKind? DetermineValueKindForType(Type type)
	{
		return null;
	}
}
