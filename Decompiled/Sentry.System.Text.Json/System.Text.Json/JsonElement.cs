using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly struct JsonElement
{
	[DebuggerDisplay("{Current,nq}")]
	public struct ArrayEnumerator : IEnumerable<JsonElement>, IEnumerable, IEnumerator<JsonElement>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target = default;

		private int _curIdx = 0;

		private readonly int _endIdxOrVersion = 0;

		public JsonElement Current => default;

		object IEnumerator.Current => null;

		internal ArrayEnumerator(JsonElement target)
		{
		}

		public ArrayEnumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		IEnumerator<JsonElement> IEnumerable<JsonElement>.GetEnumerator()
		{
			return null;
		}

		public void Dispose()
		{
		}

		public void Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	[DebuggerDisplay("{Current,nq}")]
	public struct ObjectEnumerator : IEnumerable<JsonProperty>, IEnumerable, IEnumerator<JsonProperty>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target = default;

		private int _curIdx = 0;

		private readonly int _endIdxOrVersion = 0;

		public JsonProperty Current => default;

		object IEnumerator.Current => null;

		internal ObjectEnumerator(JsonElement target)
		{
		}

		public ObjectEnumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		IEnumerator<JsonProperty> IEnumerable<JsonProperty>.GetEnumerator()
		{
			return null;
		}

		public void Dispose()
		{
		}

		public void Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	private readonly JsonDocument _parent = null;

	private readonly int _idx = 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private JsonTokenType TokenType => JsonTokenType.None;

	public JsonValueKind ValueKind => JsonValueKind.Undefined;

	public JsonElement this[int index] => default;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string DebuggerDisplay => null;

	internal JsonElement(JsonDocument parent, int idx)
	{
	}

	public int GetArrayLength()
	{
		return 0;
	}

	public JsonElement GetProperty(string propertyName)
	{
		return default;
	}

	public JsonElement GetProperty(ReadOnlySpan<char> propertyName)
	{
		return default;
	}

	public JsonElement GetProperty(ReadOnlySpan<byte> utf8PropertyName)
	{
		return default;
	}

	public bool TryGetProperty(string propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}

	public bool TryGetProperty(ReadOnlySpan<char> propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}

	public bool TryGetProperty(ReadOnlySpan<byte> utf8PropertyName, out JsonElement value)
	{
		value = default;
		return false;
	}

	public bool GetBoolean()
	{
		return false;
	}

	public string? GetString()
	{
		return null;
	}

	public bool TryGetBytesFromBase64([NotNullWhen(true)] out byte[]? value)
	{
		value = null;
		return false;
	}

	public byte[] GetBytesFromBase64()
	{
		return null;
	}

	[CLSCompliant(false)]
	public bool TryGetSByte(out sbyte value)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public sbyte GetSByte()
	{
		return 0;
	}

	public bool TryGetByte(out byte value)
	{
		value = default;
		return false;
	}

	public byte GetByte()
	{
		return 0;
	}

	public bool TryGetInt16(out short value)
	{
		value = default;
		return false;
	}

	public short GetInt16()
	{
		return 0;
	}

	[CLSCompliant(false)]
	public bool TryGetUInt16(out ushort value)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public ushort GetUInt16()
	{
		return 0;
	}

	public bool TryGetInt32(out int value)
	{
		value = default;
		return false;
	}

	public int GetInt32()
	{
		return 0;
	}

	[CLSCompliant(false)]
	public bool TryGetUInt32(out uint value)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public uint GetUInt32()
	{
		return 0u;
	}

	public bool TryGetInt64(out long value)
	{
		value = default;
		return false;
	}

	public long GetInt64()
	{
		return 0L;
	}

	[CLSCompliant(false)]
	public bool TryGetUInt64(out ulong value)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public ulong GetUInt64()
	{
		return 0uL;
	}

	public bool TryGetDouble(out double value)
	{
		value = default;
		return false;
	}

	public double GetDouble()
	{
		return 0.0;
	}

	public bool TryGetSingle(out float value)
	{
		value = default;
		return false;
	}

	public float GetSingle()
	{
		return 0f;
	}

	public bool TryGetDecimal(out decimal value)
	{
		value = 0m;
		return false;
	}

	public decimal GetDecimal()
	{
		return 0m;
	}

	public bool TryGetDateTime(out DateTime value)
	{
		value = default;
		return false;
	}

	public DateTime GetDateTime()
	{
		return default;
	}

	public bool TryGetDateTimeOffset(out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	public DateTimeOffset GetDateTimeOffset()
	{
		return default;
	}

	public bool TryGetGuid(out Guid value)
	{
		value = default;
		return false;
	}

	public Guid GetGuid()
	{
		return default;
	}

	internal string GetPropertyName()
	{
		return null;
	}

	public string GetRawText()
	{
		return null;
	}

	internal ReadOnlyMemory<byte> GetRawValue()
	{
		return default;
	}

	internal string GetPropertyRawText()
	{
		return null;
	}

	public bool ValueEquals(string? text)
	{
		return false;
	}

	public bool ValueEquals(ReadOnlySpan<byte> utf8Text)
	{
		return false;
	}

	public bool ValueEquals(ReadOnlySpan<char> text)
	{
		return false;
	}

	internal bool TextEqualsHelper(ReadOnlySpan<byte> utf8Text, bool isPropertyName, bool shouldUnescape)
	{
		return false;
	}

	internal bool TextEqualsHelper(ReadOnlySpan<char> text, bool isPropertyName)
	{
		return false;
	}

	public void WriteTo(Utf8JsonWriter writer)
	{
	}

	public ArrayEnumerator EnumerateArray()
	{
		return default;
	}

	public ObjectEnumerator EnumerateObject()
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public JsonElement Clone()
	{
		return default;
	}

	private void CheckValidInstance()
	{
	}

	public static JsonElement ParseValue(ref Utf8JsonReader reader)
	{
		return default;
	}

	internal static JsonElement ParseValue(Stream utf8Json, JsonDocumentOptions options)
	{
		return default;
	}

	internal static JsonElement ParseValue(ReadOnlySpan<byte> utf8Json, JsonDocumentOptions options)
	{
		return default;
	}

	internal static JsonElement ParseValue(string json, JsonDocumentOptions options)
	{
		return default;
	}

	public static bool TryParseValue(ref Utf8JsonReader reader, [NotNullWhen(true)] out JsonElement? element)
	{
		element = null;
		return false;
	}
}
