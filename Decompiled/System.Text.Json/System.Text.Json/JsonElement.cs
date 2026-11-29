using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Text.Json;

[DefaultMember("Item")]
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public readonly struct JsonElement
{
	[DebuggerDisplay("{Current,nq}")]
	public struct ArrayEnumerator : IEnumerable<JsonElement>, IEnumerable, IEnumerator<JsonElement>, IEnumerator, IDisposable
	{
		private readonly JsonElement _target = default;

		private int _curIdx = 0;

		private readonly int _endIdxOrVersion = 0;

		public JsonElement Current => default;

		object IEnumerator.Current => null;

		internal ArrayEnumerator(JsonElement target, int currentIndex = -1)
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

		internal ObjectEnumerator(JsonElement target, int currentIndex = -1)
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

	internal int MetadataDbIndex => 0;

	internal JsonElement(JsonDocument parent, int idx)
	{
	}

	public int GetArrayLength()
	{
		return 0;
	}

	public int GetPropertyCount()
	{
		return 0;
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

	public bool GetBoolean()
	{
		return false;
	}

	public string? GetString()
	{
		return null;
	}

	[CLSCompliant(false)]
	public bool TryGetSByte(out sbyte value)
	{
		value = default;
		return false;
	}

	public bool TryGetByte(out byte value)
	{
		value = default;
		return false;
	}

	public bool TryGetInt16(out short value)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public bool TryGetUInt16(out ushort value)
	{
		value = default;
		return false;
	}

	public bool TryGetInt32(out int value)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public bool TryGetUInt32(out uint value)
	{
		value = default;
		return false;
	}

	public bool TryGetInt64(out long value)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public bool TryGetUInt64(out ulong value)
	{
		value = default;
		return false;
	}

	public bool TryGetDouble(out double value)
	{
		value = default;
		return false;
	}

	public bool TryGetSingle(out float value)
	{
		value = default;
		return false;
	}

	public bool TryGetDecimal(out decimal value)
	{
		value = 0m;
		return false;
	}

	public bool TryGetDateTime(out DateTime value)
	{
		value = default;
		return false;
	}

	public bool TryGetDateTimeOffset(out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	public bool TryGetGuid(out Guid value)
	{
		value = default;
		return false;
	}

	internal string GetPropertyName()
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

	internal bool TextEqualsHelper(ReadOnlySpan<byte> utf8Text, bool isPropertyName, bool shouldUnescape)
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

	private void CheckValidInstance()
	{
	}

	public static JsonElement ParseValue(ref Utf8JsonReader reader)
	{
		return default;
	}

	internal static JsonElement ParseValue(ref Utf8JsonReader reader, bool allowDuplicateProperties)
	{
		return default;
	}

	public static JsonElement Parse([StringSyntax("Json")] ReadOnlySpan<byte> utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return default;
	}
}
