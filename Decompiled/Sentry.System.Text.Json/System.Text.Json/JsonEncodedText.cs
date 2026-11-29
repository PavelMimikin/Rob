using System.Diagnostics.CodeAnalysis;
using System.Text.Encodings.Web;

namespace System.Text.Json;

internal readonly struct JsonEncodedText : IEquatable<JsonEncodedText>
{
	internal readonly byte[] _utf8Value = null;

	internal readonly string _value = null;

	public ReadOnlySpan<byte> EncodedUtf8Bytes => default;

	public string Value => null;

	private JsonEncodedText(byte[] utf8Value)
	{
	}

	public static JsonEncodedText Encode(string value, JavaScriptEncoder? encoder = null)
	{
		return default;
	}

	public static JsonEncodedText Encode(ReadOnlySpan<char> value, JavaScriptEncoder? encoder = null)
	{
		return default;
	}

	private static JsonEncodedText TranscodeAndEncode(ReadOnlySpan<char> value, JavaScriptEncoder encoder)
	{
		return default;
	}

	public static JsonEncodedText Encode(ReadOnlySpan<byte> utf8Value, JavaScriptEncoder? encoder = null)
	{
		return default;
	}

	private static JsonEncodedText EncodeHelper(ReadOnlySpan<byte> utf8Value, JavaScriptEncoder encoder)
	{
		return default;
	}

	public bool Equals(JsonEncodedText other)
	{
		return false;
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
