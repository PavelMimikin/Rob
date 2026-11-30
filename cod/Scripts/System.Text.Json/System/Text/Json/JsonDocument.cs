using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json
{
	public sealed class JsonDocument : IDisposable
	{
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		private struct PropertyNameSet : IDisposable
		{
			private sealed class PropertyNameComparer : IEqualityComparer<ReadOnlyMemory<byte>>
			{
				internal static readonly PropertyNameComparer Instance;

				public bool Equals(ReadOnlyMemory<byte> left, ReadOnlyMemory<byte> right)
				{
					return false;
				}

				public int GetHashCode(ReadOnlyMemory<byte> name)
				{
					return 0;
				}
			}

			private HashSet<ReadOnlyMemory<byte>> _hashSet;

			private int _arraySetCount;

			private bool _useArraySet;

			[TupleElementNames(new string[] { "Start", "Length" })]
			private readonly ValueTuple<int, int>[] _arraySet;

			public PropertyNameSet()
			{
				_hashSet = null;
				_arraySetCount = 0;
				_useArraySet = false;
				_arraySet = null;
			}

			internal void SetCapacity(int capacity)
			{
			}

			internal void AddPropertyName(JsonProperty property, JsonDocument document)
			{
			}

			private void SwitchToHashSet(ReadOnlyMemory<byte> utf8Json)
			{
			}

			internal void Reset()
			{
			}

			[IsReadOnly]
			public void Dispose()
			{
			}
		}

		[IsReadOnly]
		internal struct DbRow
		{
			private readonly int _location;

			private readonly int _sizeOrLengthUnion;

			private readonly int _numberOfRowsAndTypeUnion;

			internal int Location
			{
				get
				{
					return 0;
				}
			}

			internal int SizeOrLength
			{
				get
				{
					return 0;
				}
			}

			internal bool IsUnknownSize
			{
				get
				{
					return false;
				}
			}

			internal bool HasComplexChildren
			{
				get
				{
					return false;
				}
			}

			internal int NumberOfRows
			{
				get
				{
					return 0;
				}
			}

			internal JsonTokenType TokenType
			{
				get
				{
					return JsonTokenType.None;
				}
			}

			internal bool IsSimpleValue
			{
				get
				{
					return false;
				}
			}

			internal DbRow(JsonTokenType jsonTokenType, int location, int sizeOrLength)
			{
				_location = 0;
				_sizeOrLengthUnion = 0;
				_numberOfRowsAndTypeUnion = 0;
			}
		}

		private struct MetadataDb : IDisposable
		{
			private byte[] _data;

			private bool _convertToAlloc;

			private bool _isLocked;

			internal int Length
			{
				[IsReadOnly]
				get;
				private set; }

			private MetadataDb(byte[] initialDb, bool isLocked, bool convertToAlloc)
			{
				Length = 0;
				_data = null;
				_convertToAlloc = false;
				_isLocked = false;
			}

			internal static MetadataDb CreateRented(int payloadLength, bool convertToAlloc)
			{
				return default(MetadataDb);
			}

			internal static MetadataDb CreateLocked(int payloadLength)
			{
				return default(MetadataDb);
			}

			public void Dispose()
			{
			}

			internal void CompleteAllocations()
			{
			}

			internal void Append(JsonTokenType tokenType, int startLocation, int length)
			{
			}

			private void Enlarge()
			{
			}

			internal void SetLength(int index, int length)
			{
			}

			internal void SetNumberOfRows(int index, int numberOfRows)
			{
			}

			internal void SetHasComplexChildren(int index)
			{
			}

			internal int FindIndexOfFirstUnsetSizeOrLength(JsonTokenType lookupType)
			{
				return 0;
			}

			private int FindOpenElement(JsonTokenType lookupType)
			{
				return 0;
			}

			internal DbRow Get(int index)
			{
				return default(DbRow);
			}

			internal JsonTokenType GetJsonTokenType(int index)
			{
				return JsonTokenType.None;
			}
		}

		[IsReadOnly]
		private struct StackRow
		{
			internal readonly int SizeOrLength;

			internal readonly int NumberOfRows;

			internal StackRow(int sizeOrLength = 0, int numberOfRows = -1)
			{
				SizeOrLength = 0;
				NumberOfRows = 0;
			}
		}

		private struct StackRowStack : IDisposable
		{
			private byte[] _rentedBuffer;

			private int _topOfStack;

			public StackRowStack(int initialSize)
			{
				_rentedBuffer = null;
				_topOfStack = 0;
			}

			public void Dispose()
			{
			}

			internal void Push(StackRow row)
			{
			}

			internal StackRow Pop()
			{
				return default(StackRow);
			}

			private void Enlarge()
			{
			}
		}

		private ReadOnlyMemory<byte> _utf8Json;

		private MetadataDb _parsedData;

		private byte[] _extraRentedArrayPoolBytes;

		private PooledByteBufferWriter _extraPooledByteBufferWriter;

		[CompilerGenerated]
		private readonly bool _003CIsDisposable_003Ek__BackingField;

		private static JsonDocument s_nullLiteral;

		private static JsonDocument s_trueLiteral;

		private static JsonDocument s_falseLiteral;

		internal bool IsDisposable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDisposable_003Ek__BackingField;
			}
		}

		public JsonElement RootElement
		{
			get
			{
				return default(JsonElement);
			}
		}

		private JsonDocument(ReadOnlyMemory<byte> utf8Json, MetadataDb parsedData, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool isDisposable = true)
		{
		}

		public void Dispose()
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer)
		{
		}

		internal JsonTokenType GetJsonTokenType(int index)
		{
			return JsonTokenType.None;
		}

		internal int GetArrayLength(int index)
		{
			return 0;
		}

		internal int GetPropertyCount(int index)
		{
			return 0;
		}

		internal int GetEndIndex(int index, bool includeEndElement)
		{
			return 0;
		}

		internal ReadOnlyMemory<byte> GetRawValue(int index, bool includeQuotes)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlyMemory<byte>);
		}

		private ReadOnlyMemory<byte> GetPropertyRawValue(int valueIndex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlyMemory<byte>);
		}

		internal string GetString(int index, JsonTokenType expectedType)
		{
			return null;
		}

		internal bool TextEquals(int index, ReadOnlySpan<byte> otherUtf8Text, bool isPropertyName, bool shouldUnescape)
		{
			return false;
		}

		internal string GetNameOfPropertyValue(int index)
		{
			return null;
		}

		internal bool TryGetValue(int index, out sbyte value)
		{
			value = default(sbyte);
			return false;
		}

		internal bool TryGetValue(int index, out byte value)
		{
			value = default(byte);
			return false;
		}

		internal bool TryGetValue(int index, out short value)
		{
			value = default(short);
			return false;
		}

		internal bool TryGetValue(int index, out ushort value)
		{
			value = default(ushort);
			return false;
		}

		internal bool TryGetValue(int index, out int value)
		{
			value = default(int);
			return false;
		}

		internal bool TryGetValue(int index, out uint value)
		{
			value = default(uint);
			return false;
		}

		internal bool TryGetValue(int index, out long value)
		{
			value = default(long);
			return false;
		}

		internal bool TryGetValue(int index, out ulong value)
		{
			value = default(ulong);
			return false;
		}

		internal bool TryGetValue(int index, out double value)
		{
			value = default(double);
			return false;
		}

		internal bool TryGetValue(int index, out float value)
		{
			value = default(float);
			return false;
		}

		internal bool TryGetValue(int index, out decimal value)
		{
			value = default(decimal);
			return false;
		}

		internal bool TryGetValue(int index, out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		internal bool TryGetValue(int index, out DateTimeOffset value)
		{
			value = default(DateTimeOffset);
			return false;
		}

		internal bool TryGetValue(int index, out Guid value)
		{
			value = default(Guid);
			return false;
		}

		internal string GetRawValueAsString(int index)
		{
			return null;
		}

		internal string GetPropertyRawValueAsString(int valueIndex)
		{
			return null;
		}

		internal void WriteElementTo(int index, Utf8JsonWriter writer)
		{
		}

		private void WriteComplexElement(int index, Utf8JsonWriter writer)
		{
		}

		private ReadOnlySpan<byte> UnescapeString([In][IsReadOnly] ref DbRow row, out ArraySegment<byte> rented)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			rented = default(ArraySegment<byte>);
			return default(ReadOnlySpan<byte>);
		}

		private static void ClearAndReturn(ArraySegment<byte> rented)
		{
		}

		private void WritePropertyName([In][IsReadOnly] ref DbRow row, Utf8JsonWriter writer)
		{
		}

		private void WriteString([In][IsReadOnly] ref DbRow row, Utf8JsonWriter writer)
		{
		}

		private static void Parse(ReadOnlySpan<byte> utf8JsonSpan, JsonReaderOptions readerOptions, ref MetadataDb database, ref StackRowStack stack)
		{
		}

		private static void ValidateNoDuplicateProperties(JsonDocument document)
		{
		}

		private static void ValidateDuplicatePropertiesCore(JsonDocument document)
		{
		}

		private void CheckNotDisposed()
		{
		}

		private static void CheckExpectedType(JsonTokenType expected, JsonTokenType actual)
		{
		}

		private static void CheckSupportedOptions(JsonReaderOptions readerOptions, string paramName)
		{
		}

		public static JsonDocument Parse(ReadOnlyMemory<byte> utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
		{
			return null;
		}

		internal static JsonDocument ParseValue(ReadOnlySpan<byte> utf8Json, JsonDocumentOptions options)
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public static JsonDocument ParseValue(ref Utf8JsonReader reader)
		{
			return null;
		}

		internal static JsonDocument ParseValue(ref Utf8JsonReader reader, bool allowDuplicateProperties)
		{
			return null;
		}

		internal static bool TryParseValue(ref Utf8JsonReader reader, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out JsonDocument document, bool shouldThrow, bool useArrayPools, bool allowDuplicateProperties = true)
		{
			document = null;
			return false;
		}

		private static JsonDocument CreateForLiteral(JsonTokenType tokenType)
		{
			return null;
		}

		private static JsonDocument Parse(ReadOnlyMemory<byte> utf8Json, JsonReaderOptions readerOptions, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool allowDuplicateProperties = true)
		{
			return null;
		}

		private static JsonDocument ParseUnrented(ReadOnlyMemory<byte> utf8Json, JsonReaderOptions readerOptions, JsonTokenType tokenType = JsonTokenType.None, bool allowDuplicateProperties = true)
		{
			return null;
		}

		internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<char> propertyName, out JsonElement value)
		{
			value = default(JsonElement);
			return false;
		}

		private bool TryGetNamedPropertyValue(int startIndex, int endIndex, ReadOnlySpan<byte> propertyName, out JsonElement value)
		{
			value = default(JsonElement);
			return false;
		}
	}
}
