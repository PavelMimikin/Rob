using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	[IsReadOnly]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal struct JsonElement
	{
		[DebuggerDisplay("{Current,nq}")]
		public struct ArrayEnumerator : IEnumerable<JsonElement>, IEnumerable, IEnumerator<JsonElement>, IEnumerator, IDisposable
		{
			private readonly JsonElement _target;

			private int _curIdx;

			private readonly int _endIdxOrVersion;

			public JsonElement Current
			{
				get
				{
					return default(JsonElement);
				}
			}

			[Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal ArrayEnumerator(JsonElement target)
			{
				_target = default(JsonElement);
				_curIdx = 0;
				_endIdxOrVersion = 0;
			}

			public ArrayEnumerator GetEnumerator()
			{
				return default(ArrayEnumerator);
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
			private readonly JsonElement _target;

			private int _curIdx;

			private readonly int _endIdxOrVersion;

			public JsonProperty Current
			{
				get
				{
					return default(JsonProperty);
				}
			}

			[Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal ObjectEnumerator(JsonElement target)
			{
				_target = default(JsonElement);
				_curIdx = 0;
				_endIdxOrVersion = 0;
			}

			public ObjectEnumerator GetEnumerator()
			{
				return default(ObjectEnumerator);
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

		private readonly JsonDocument _parent;

		private readonly int _idx;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private JsonTokenType TokenType
		{
			get
			{
				return JsonTokenType.None;
			}
		}

		public JsonValueKind ValueKind
		{
			get
			{
				return JsonValueKind.Undefined;
			}
		}

		public JsonElement this[int index]
		{
			get
			{
				return default(JsonElement);
			}
		}

		[Nullable(1)]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string DebuggerDisplay
		{
			get
			{
				return null;
			}
		}

		internal JsonElement(JsonDocument parent, int idx)
		{
			_parent = null;
			_idx = 0;
		}

		public int GetArrayLength()
		{
			return 0;
		}

		[NullableContext(1)]
		public JsonElement GetProperty(string propertyName)
		{
			return default(JsonElement);
		}

		public JsonElement GetProperty(ReadOnlySpan<char> propertyName)
		{
			return default(JsonElement);
		}

		public JsonElement GetProperty(ReadOnlySpan<byte> utf8PropertyName)
		{
			return default(JsonElement);
		}

		[NullableContext(1)]
		public bool TryGetProperty(string propertyName, out JsonElement value)
		{
			value = default(JsonElement);
			return false;
		}

		public bool TryGetProperty(ReadOnlySpan<char> propertyName, out JsonElement value)
		{
			value = default(JsonElement);
			return false;
		}

		public bool TryGetProperty(ReadOnlySpan<byte> utf8PropertyName, out JsonElement value)
		{
			value = default(JsonElement);
			return false;
		}

		public bool GetBoolean()
		{
			return false;
		}

		[NullableContext(2)]
		public string GetString()
		{
			return null;
		}

		[NullableContext(2)]
		public bool TryGetBytesFromBase64([NotNullWhen(true)] out byte[] value)
		{
			value = null;
			return false;
		}

		[NullableContext(1)]
		public byte[] GetBytesFromBase64()
		{
			return null;
		}

		[CLSCompliant(false)]
		public bool TryGetSByte(out sbyte value)
		{
			value = default(sbyte);
			return false;
		}

		[CLSCompliant(false)]
		public sbyte GetSByte()
		{
			return 0;
		}

		public bool TryGetByte(out byte value)
		{
			value = default(byte);
			return false;
		}

		public byte GetByte()
		{
			return 0;
		}

		public bool TryGetInt16(out short value)
		{
			value = default(short);
			return false;
		}

		public short GetInt16()
		{
			return 0;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt16(out ushort value)
		{
			value = default(ushort);
			return false;
		}

		[CLSCompliant(false)]
		public ushort GetUInt16()
		{
			return 0;
		}

		public bool TryGetInt32(out int value)
		{
			value = default(int);
			return false;
		}

		public int GetInt32()
		{
			return 0;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt32(out uint value)
		{
			value = default(uint);
			return false;
		}

		[CLSCompliant(false)]
		public uint GetUInt32()
		{
			return 0u;
		}

		public bool TryGetInt64(out long value)
		{
			value = default(long);
			return false;
		}

		public long GetInt64()
		{
			return 0L;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt64(out ulong value)
		{
			value = default(ulong);
			return false;
		}

		[CLSCompliant(false)]
		public ulong GetUInt64()
		{
			return 0uL;
		}

		public bool TryGetDouble(out double value)
		{
			value = default(double);
			return false;
		}

		public double GetDouble()
		{
			return 0.0;
		}

		public bool TryGetSingle(out float value)
		{
			value = default(float);
			return false;
		}

		public float GetSingle()
		{
			return 0f;
		}

		public bool TryGetDecimal(out decimal value)
		{
			value = default(decimal);
			return false;
		}

		public decimal GetDecimal()
		{
			return default(decimal);
		}

		public bool TryGetDateTime(out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		public DateTime GetDateTime()
		{
			return default(DateTime);
		}

		public bool TryGetDateTimeOffset(out DateTimeOffset value)
		{
			value = default(DateTimeOffset);
			return false;
		}

		public DateTimeOffset GetDateTimeOffset()
		{
			return default(DateTimeOffset);
		}

		public bool TryGetGuid(out Guid value)
		{
			value = default(Guid);
			return false;
		}

		public Guid GetGuid()
		{
			return default(Guid);
		}

		internal string GetPropertyName()
		{
			return null;
		}

		[NullableContext(1)]
		public string GetRawText()
		{
			return null;
		}

		internal ReadOnlyMemory<byte> GetRawValue()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlyMemory<byte>);
		}

		internal string GetPropertyRawText()
		{
			return null;
		}

		[NullableContext(2)]
		public bool ValueEquals(string text)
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

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer)
		{
		}

		public ArrayEnumerator EnumerateArray()
		{
			return default(ArrayEnumerator);
		}

		public ObjectEnumerator EnumerateObject()
		{
			return default(ObjectEnumerator);
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		public JsonElement Clone()
		{
			return default(JsonElement);
		}

		private void CheckValidInstance()
		{
		}

		public static JsonElement ParseValue(ref Utf8JsonReader reader)
		{
			return default(JsonElement);
		}

		internal static JsonElement ParseValue(Stream utf8Json, JsonDocumentOptions options)
		{
			return default(JsonElement);
		}

		internal static JsonElement ParseValue(ReadOnlySpan<byte> utf8Json, JsonDocumentOptions options)
		{
			return default(JsonElement);
		}

		internal static JsonElement ParseValue(string json, JsonDocumentOptions options)
		{
			return default(JsonElement);
		}

		public static bool TryParseValue(ref Utf8JsonReader reader, [NotNullWhen(true)] out JsonElement? element)
		{
			element = null;
			return false;
		}
	}
}
