using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json;

internal sealed class JsonDocument : IDisposable
{
	internal readonly struct DbRow
	{
		internal const int Size = 12;

		private readonly int _location = 0;

		private readonly int _sizeOrLengthUnion = 0;

		private readonly int _numberOfRowsAndTypeUnion = 0;

		internal const int UnknownSize = -1;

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
		private const int SizeOrLengthOffset = 4;

		private const int NumberOfRowsOffset = 8;

		private byte[] _data = null;

		private bool _convertToAlloc = false;

		private bool _isLocked = false;

		internal int Length { get; private set; } = 0;

		private MetadataDb(byte[] initialDb, bool isLocked, bool convertToAlloc)
		{
		}

		internal MetadataDb(byte[] completeDb)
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

		[Conditional("DEBUG")]
		private void AssertValidIndex(int index)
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

		internal MetadataDb CopySegment(int startIndex, int endIndex)
		{
			return default;
		}
	}

	private readonly struct StackRow
	{
		internal const int Size = 8;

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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CParseAsyncCore_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonDocument> _003C_003Et__builder;

		public Stream utf8Json;

		public CancellationToken cancellationToken;

		public JsonDocumentOptions options;

		private ConfiguredTaskAwaitable<ArraySegment<byte>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CParseAsyncCoreUnrented_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonDocument> _003C_003Et__builder;

		public Stream utf8Json;

		public CancellationToken cancellationToken;

		public JsonDocumentOptions options;

		private ConfiguredTaskAwaitable<ArraySegment<byte>>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReadToEndAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ArraySegment<byte>> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private int _003Cwritten_003E5__2;

		private byte[] _003Crented_003E5__3;

		private int _003Cutf8BomLength_003E5__4;

		private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ReadOnlyMemory<byte> _utf8Json;

	private MetadataDb _parsedData;

	private byte[] _extraRentedArrayPoolBytes;

	private PooledByteBufferWriter _extraPooledByteBufferWriter;

	private static JsonDocument s_nullLiteral;

	private static JsonDocument s_trueLiteral;

	private static JsonDocument s_falseLiteral;

	private const int UnseekableStreamInitialRentSize = 4096;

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

	internal JsonElement GetArrayIndexElement(int currentIndex, int arrayIndex)
	{
		return default;
	}

	internal int GetEndIndex(int index, bool includeEndElement)
	{
		return 0;
	}

	internal ReadOnlyMemory<byte> GetRootRawValue()
	{
		return default;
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

	internal bool TextEquals(int index, ReadOnlySpan<char> otherText, bool isPropertyName)
	{
		return false;
	}

	internal bool TextEquals(int index, ReadOnlySpan<byte> otherUtf8Text, bool isPropertyName, bool shouldUnescape)
	{
		return false;
	}

	internal string GetNameOfPropertyValue(int index)
	{
		return null;
	}

	internal bool TryGetValue(int index, [NotNullWhen(true)] out byte[] value)
	{
		value = null;
		return false;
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

	internal JsonElement CloneElement(int index)
	{
		return default;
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

	public static JsonDocument Parse(ReadOnlySequence<byte> utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return null;
	}

	public static JsonDocument Parse(Stream utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return null;
	}

	internal static JsonDocument ParseRented(PooledByteBufferWriter utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return null;
	}

	internal static JsonDocument ParseValue(Stream utf8Json, JsonDocumentOptions options)
	{
		return null;
	}

	internal static JsonDocument ParseValue(ReadOnlySpan<byte> utf8Json, JsonDocumentOptions options)
	{
		return null;
	}

	internal static JsonDocument ParseValue(string json, JsonDocumentOptions options)
	{
		return null;
	}

	public static Task<JsonDocument> ParseAsync(Stream utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions), CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CParseAsyncCore_003Ed__65))]
	private static Task<JsonDocument> ParseAsyncCore(Stream utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions), CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CParseAsyncCoreUnrented_003Ed__66))]
	internal static Task<JsonDocument> ParseAsyncCoreUnrented(Stream utf8Json, JsonDocumentOptions options = default(JsonDocumentOptions), CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public static JsonDocument Parse([StringSyntax("Json")] ReadOnlyMemory<char> json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return null;
	}

	internal static JsonDocument ParseValue(ReadOnlyMemory<char> json, JsonDocumentOptions options)
	{
		return null;
	}

	public static JsonDocument Parse([StringSyntax("Json")] string json, JsonDocumentOptions options = default(JsonDocumentOptions))
	{
		return null;
	}

	public static bool TryParseValue(ref Utf8JsonReader reader, [NotNullWhen(true)] out JsonDocument? document)
	{
		document = null;
		return false;
	}

	public static JsonDocument ParseValue(ref Utf8JsonReader reader)
	{
		return null;
	}

	internal static bool TryParseValue(ref Utf8JsonReader reader, [NotNullWhen(true)] out JsonDocument document, bool shouldThrow, bool useArrayPools)
	{
		document = null;
		return false;
	}

	private static JsonDocument CreateForLiteral(JsonTokenType tokenType)
	{
		return null;
	}

	private static JsonDocument Parse(ReadOnlyMemory<byte> utf8Json, JsonReaderOptions readerOptions, byte[] extraRentedArrayPoolBytes = null, PooledByteBufferWriter extraPooledByteBufferWriter = null)
	{
		return null;
	}

	private static JsonDocument ParseUnrented(ReadOnlyMemory<byte> utf8Json, JsonReaderOptions readerOptions, JsonTokenType tokenType = JsonTokenType.None)
	{
		return null;
	}

	private static ArraySegment<byte> ReadToEnd(Stream stream)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReadToEndAsync_003Ed__77))]
	private static Task<ArraySegment<byte>> ReadToEndAsync(Stream stream, CancellationToken cancellationToken)
	{
		return null;
	}

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<char> propertyName, out JsonElement value)
	{
		value = default;
		return false;
	}

	internal bool TryGetNamedPropertyValue(int index, ReadOnlySpan<byte> propertyName, out JsonElement value)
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
