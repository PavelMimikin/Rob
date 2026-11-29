using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json;

public sealed class JsonDocument : IDisposable
{
	private ref struct PropertyNameSet : IDisposable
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

		private HashSet<ReadOnlyMemory<byte>> _hashSet = null;

		private int _arraySetCount = 0;

		private bool _useArraySet = false;

		private readonly (int Start, int Length)[] _arraySet = null;

		public PropertyNameSet()
		{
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

		public readonly void Dispose()
		{
		}
	}

	internal readonly struct DbRow
	{
		private readonly int _location = 0;

		private readonly int _sizeOrLengthUnion = 0;

		private readonly int _numberOfRowsAndTypeUnion = 0;

		internal int Location => 0;

		internal int SizeOrLength => 0;

		internal bool IsUnknownSize => false;

		internal bool HasComplexChildren => false;

		internal int NumberOfRows => 0;

		internal JsonTokenType TokenType => JsonTokenType.None;

		internal bool IsSimpleValue => false;

		internal DbRow(JsonTokenType jsonTokenType, int location, int sizeOrLength)
		{
		}
	}

	private struct MetadataDb : IDisposable
	{
		private byte[] _data = null;

		private bool _convertToAlloc = false;

		private bool _isLocked = false;

		internal int Length { get; private set; } = 0;

		private MetadataDb(byte[] initialDb, bool isLocked, bool convertToAlloc)
		{
		}

		internal static MetadataDb CreateRented(int payloadLength, bool convertToAlloc)
		{
			return default;
		}

		internal static MetadataDb CreateLocked(int payloadLength)
		{
			return default;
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
			return default;
		}

		internal JsonTokenType GetJsonTokenType(int index)
		{
			return JsonTokenType.None;
		}
	}

	private readonly struct StackRow
	{
		internal readonly int SizeOrLength = 0;

		internal readonly int NumberOfRows = 0;

		internal StackRow(int sizeOrLength = 0, int numberOfRows = -1)
		{
		}
	}

	private struct StackRowStack(int initialSize) : IDisposable
	{
		private byte[] _rentedBuffer = null;

		private int _topOfStack = 0;

		public void Dispose()
		{
		}

		internal void Push(StackRow row)
		{
		}

		internal StackRow Pop()
		{
			return default;
		}

		private void Enlarge()
		{
		}
	}

	private ReadOnlyMemory<byte> _utf8Json;

	private MetadataDb _parsedData;

	private byte[] _extraRentedArrayPoolBytes;

	private PooledByteBufferWriter _extraPooledByteBufferWriter;

	private static JsonDocument s_nullLiteral;

	private static JsonDocument s_trueLiteral;

	private static JsonDocument s_falseLiteral;

	internal bool IsDisposable { get; }

	public JsonElement RootElement => default;

	private JsonDocument(ReadOnlyMemory<byte> utf8Json, MetadataDb parsedData, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null, bool isDisposable = true)
	{
	}

	public void Dispose()
	{
	}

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
		return default;
	}

	private ReadOnlyMemory<byte> GetPropertyRawValue(int valueIndex)
	{
		return default;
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
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out byte value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out short value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out ushort value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out int value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out uint value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out long value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out ulong value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out double value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out float value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out decimal value)
	{
		value = 0m;
		return false;
	}

	internal bool TryGetValue(int index, out DateTime value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	internal bool TryGetValue(int index, out Guid value)
	{
		value = default;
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

	private ReadOnlySpan<byte> UnescapeString(in DbRow row, out ArraySegment<byte> rented)
	{
		rented = default;
		return default;
	}

	private static void ClearAndReturn(ArraySegment<byte> rented)
	{
	}

	private void WritePropertyName(in DbRow row, Utf8JsonWriter writer)
	{
	}

	private void WriteString(in DbRow row, Utf8JsonWriter writer)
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

	public static JsonDocument ParseValue(ref Utf8JsonReader reader)
	{
		return null;
	}

	internal static JsonDocument ParseValue(ref Utf8JsonReader reader, bool allowDuplicateProperties)
	{
		return null;
	}

	internal static bool TryParseValue(ref Utf8JsonReader reader, [NotNullWhen(true)] out JsonDocument document, bool shouldThrow, bool useArrayPools, bool allowDuplicateProperties = true)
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
		value = default;
		return false;
	}

	private bool TryGetNamedPropertyValue(int startIndex, int endIndex, ReadOnlySpan<byte> propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}
}
