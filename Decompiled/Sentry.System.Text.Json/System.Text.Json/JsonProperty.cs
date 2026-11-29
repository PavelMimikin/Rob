using System.Diagnostics;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly struct JsonProperty
{
	public JsonElement Value { get; } = default;

	private string? _name { get; } = null;

	public string Name => null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string DebuggerDisplay => null;

	internal JsonProperty(JsonElement value, string name = null)
	{
	}

	public bool NameEquals(string? text)
	{
		return false;
	}

	public bool NameEquals(ReadOnlySpan<byte> utf8Text)
	{
		return false;
	}

	public bool NameEquals(ReadOnlySpan<char> text)
	{
		return false;
	}

	internal bool EscapedNameEquals(ReadOnlySpan<byte> utf8Text)
	{
		return false;
	}

	public void WriteTo(Utf8JsonWriter writer)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
