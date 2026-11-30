using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	[IsReadOnly]
	[DefaultMember("Item")]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	public struct JsonElement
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

			[System.Runtime.CompilerServices.Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal ArrayEnumerator(JsonElement target, int currentIndex = -1)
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

			[System.Runtime.CompilerServices.Nullable(1)]
			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			internal ObjectEnumerator(JsonElement target, int currentIndex = -1)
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

		internal int MetadataDbIndex
		{
			get
			{
				return 0;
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

		public int GetPropertyCount()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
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

		public bool GetBoolean()
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		public string GetString()
		{
			return null;
		}

		[CLSCompliant(false)]
		public bool TryGetSByte(out sbyte value)
		{
			value = default(sbyte);
			return false;
		}

		public bool TryGetByte(out byte value)
		{
			value = default(byte);
			return false;
		}

		public bool TryGetInt16(out short value)
		{
			value = default(short);
			return false;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt16(out ushort value)
		{
			value = default(ushort);
			return false;
		}

		public bool TryGetInt32(out int value)
		{
			value = default(int);
			return false;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt32(out uint value)
		{
			value = default(uint);
			return false;
		}

		public bool TryGetInt64(out long value)
		{
			value = default(long);
			return false;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt64(out ulong value)
		{
			value = default(ulong);
			return false;
		}

		public bool TryGetDouble(out double value)
		{
			value = default(double);
			return false;
		}

		public bool TryGetSingle(out float value)
		{
			value = default(float);
			return false;
		}

		public bool TryGetDecimal(out decimal value)
		{
			value = default(decimal);
			return false;
		}

		public bool TryGetDateTime(out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		public bool TryGetDateTimeOffset(out DateTimeOffset value)
		{
			value = default(DateTimeOffset);
			return false;
		}

		public bool TryGetGuid(out Guid value)
		{
			value = default(Guid);
			return false;
		}

		internal string GetPropertyName()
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

		internal bool TextEqualsHelper(ReadOnlySpan<byte> utf8Text, bool isPropertyName, bool shouldUnescape)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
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

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		private void CheckValidInstance()
		{
		}

		public static JsonElement ParseValue(ref Utf8JsonReader reader)
		{
			return default(JsonElement);
		}

		internal static JsonElement ParseValue(ref Utf8JsonReader reader, bool allowDuplicateProperties)
		{
			return default(JsonElement);
		}

		public static JsonElement Parse([StringSyntax("Json")] ReadOnlySpan<byte> utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
		{
			return default(JsonElement);
		}
	}
}
