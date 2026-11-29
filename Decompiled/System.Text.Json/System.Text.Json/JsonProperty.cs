using System.Diagnostics;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
public readonly struct JsonProperty
{
	public JsonElement Value { get; } = default;

	public string Name => null;

	internal JsonProperty(JsonElement value)
	{
	}

	internal bool EscapedNameEquals(ReadOnlySpan<byte> utf8Text)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
