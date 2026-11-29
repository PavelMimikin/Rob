using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal ref struct Utf8JsonReader
{
	private readonly struct PartialStateForRollback(long totalConsumed, long bytePositionInLine, int consumed, SequencePosition currentPosition)
	{
		public readonly long _prevTotalConsumed = 0L;

		public readonly long _prevBytePositionInLine = 0L;

		public readonly int _prevConsumed = 0;

		public readonly SequencePosition _prevCurrentPosition = default;

		public SequencePosition GetStartPosition(int offset = 0)
		{
			return default;
		}
	}

	private ReadOnlySpan<byte> _buffer = default;

	private readonly bool _isFinalBlock = false;

	private readonly bool _isInputSequence = false;

	private long _lineNumber = 0L;

	private long _bytePositionInLine = 0L;

	private int _consumed = 0;

	private bool _inObject = false;

	private bool _isNotPrimitive = false;

	private JsonTokenType _tokenType = JsonTokenType.None;

	private JsonTokenType _previousTokenType = JsonTokenType.None;

	private JsonReaderOptions _readerOptions = default;

	private BitStack _bitStack = default;

	private long _totalConsumed = 0L;

	private bool _isLastSegment = false;

	private readonly bool _isMultiSegment = false;

	private bool _trailingCommaBeforeComment = false;

	private SequencePosition _nextPosition = default;

	private SequencePosition _currentPosition = default;

	private readonly ReadOnlySequence<byte> _sequence = default;

	private bool IsLastSpan => false;

	internal ReadOnlySequence<byte> OriginalSequence => default;

	internal ReadOnlySpan<byte> OriginalSpan => default;

	internal readonly int ValueLength => 0;

	public ReadOnlySpan<byte> ValueSpan { get; private set; } = default;

	public readonly long BytesConsumed => 0L;

	public long TokenStartIndex { get; private set; } = 0L;

	public readonly int CurrentDepth => 0;

	internal bool IsInArray => false;

	public readonly JsonTokenType TokenType => JsonTokenType.None;

	public bool HasValueSequence { get; private set; } = false;

	public bool ValueIsEscaped { get; private set; } = false;

	public readonly bool IsFinalBlock => false;

	public ReadOnlySequence<byte> ValueSequence { get; private set; } = default;

	public readonly SequencePosition Position => default;

	public readonly JsonReaderState CurrentState => default;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string DebuggerDisplay => null;

	private string DebugTokenType => null;

	public Utf8JsonReader(ReadOnlySpan<byte> jsonData, bool isFinalBlock, JsonReaderState state)
	{
	}

	public Utf8JsonReader(ReadOnlySpan<byte> jsonData, JsonReaderOptions options = default(JsonReaderOptions))
	{
	}

	public bool Read()
	{
		return false;
	}

	public void Skip()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void SkipHelper()
	{
	}

	public bool TrySkip()
	{
		return false;
	}

	private bool TrySkipHelper()
	{
		return false;
	}

	public readonly bool ValueTextEquals(ReadOnlySpan<byte> utf8Text)
	{
		return false;
	}

	public readonly bool ValueTextEquals(string? text)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private readonly bool TextEqualsHelper(ReadOnlySpan<byte> otherUtf8Text)
	{
		return false;
	}

	public readonly bool ValueTextEquals(ReadOnlySpan<char> text)
	{
		return false;
	}

	private readonly bool CompareToSequence(ReadOnlySpan<byte> other)
	{
		return false;
	}

	private readonly bool UnescapeAndCompare(ReadOnlySpan<byte> other)
	{
		return false;
	}

	private readonly bool UnescapeSequenceAndCompare(ReadOnlySpan<byte> other)
	{
		return false;
	}

	private static bool IsTokenTypeString(JsonTokenType tokenType)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private readonly bool MatchNotPossible(int charTextLength)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private readonly bool MatchNotPossibleSequence(int charTextLength)
	{
		return false;
	}

	private void StartObject()
	{
	}

	private void EndObject()
	{
	}

	private void StartArray()
	{
	}

	private void EndArray()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void UpdateBitStackOnEndToken()
	{
	}

	private bool ReadSingleSegment()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreData()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreData(ExceptionResource resource)
	{
		return false;
	}

	private bool ReadFirstToken(byte first)
	{
		return false;
	}

	private void SkipWhiteSpace()
	{
	}

	private bool ConsumeValue(byte marker)
	{
		return false;
	}

	private bool ConsumeLiteral(ReadOnlySpan<byte> literal, JsonTokenType tokenType)
	{
		return false;
	}

	private bool CheckLiteral(ReadOnlySpan<byte> span, ReadOnlySpan<byte> literal)
	{
		return false;
	}

	private void ThrowInvalidLiteral(ReadOnlySpan<byte> span)
	{
	}

	private bool ConsumeNumber()
	{
		return false;
	}

	private bool ConsumePropertyName()
	{
		return false;
	}

	private bool ConsumeString()
	{
		return false;
	}

	private bool ConsumeStringAndValidate(ReadOnlySpan<byte> data, int idx)
	{
		return false;
	}

	private bool ValidateHexDigits(ReadOnlySpan<byte> data, int idx)
	{
		return false;
	}

	private bool TryGetNumber(ReadOnlySpan<byte> data, out int consumed)
	{
		consumed = default;
		return false;
	}

	private ConsumeNumberResult ConsumeNegativeSign(ref ReadOnlySpan<byte> data, scoped ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeZero(ref ReadOnlySpan<byte> data, scoped ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeIntegerDigits(ref ReadOnlySpan<byte> data, scoped ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeDecimalDigits(ref ReadOnlySpan<byte> data, scoped ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeSign(ref ReadOnlySpan<byte> data, scoped ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private bool ConsumeNextTokenOrRollback(byte marker)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextToken(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentToken()
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipAllComments(scoped ref byte marker)
	{
		return false;
	}

	private bool SkipAllComments(scoped ref byte marker, ExceptionResource resource)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkipped(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipComment()
	{
		return false;
	}

	private bool SkipSingleLineComment(ReadOnlySpan<byte> localBuffer, out int idx)
	{
		idx = default;
		return false;
	}

	private int FindLineSeparator(ReadOnlySpan<byte> localBuffer)
	{
		return 0;
	}

	private void ThrowOnDangerousLineSeparator(ReadOnlySpan<byte> localBuffer)
	{
	}

	private bool SkipMultiLineComment(ReadOnlySpan<byte> localBuffer, out int idx)
	{
		idx = default;
		return false;
	}

	private bool ConsumeComment()
	{
		return false;
	}

	private bool ConsumeSingleLineComment(ReadOnlySpan<byte> localBuffer, int previousConsumed)
	{
		return false;
	}

	private bool ConsumeMultiLineComment(ReadOnlySpan<byte> localBuffer, int previousConsumed)
	{
		return false;
	}

	private ReadOnlySpan<byte> GetUnescapedSpan()
	{
		return default;
	}

	public Utf8JsonReader(ReadOnlySequence<byte> jsonData, bool isFinalBlock, JsonReaderState state)
	{
	}

	public Utf8JsonReader(ReadOnlySequence<byte> jsonData, JsonReaderOptions options = default(JsonReaderOptions))
	{
	}

	private bool ReadMultiSegment()
	{
		return false;
	}

	private bool ValidateStateAtEndOfData()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreDataMultiSegment()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool HasMoreDataMultiSegment(ExceptionResource resource)
	{
		return false;
	}

	private bool GetNextSpan()
	{
		return false;
	}

	private bool ReadFirstTokenMultiSegment(byte first)
	{
		return false;
	}

	private void SkipWhiteSpaceMultiSegment()
	{
	}

	private bool ConsumeValueMultiSegment(byte marker)
	{
		return false;
	}

	private bool ConsumeLiteralMultiSegment(ReadOnlySpan<byte> literal, JsonTokenType tokenType)
	{
		return false;
	}

	private bool CheckLiteralMultiSegment(ReadOnlySpan<byte> span, ReadOnlySpan<byte> literal, out int consumed)
	{
		consumed = default;
		return false;
	}

	private static int FindMismatch(ReadOnlySpan<byte> span, ReadOnlySpan<byte> literal)
	{
		return 0;
	}

	private JsonException GetInvalidLiteralMultiSegment(ReadOnlySpan<byte> span)
	{
		return null;
	}

	private bool ConsumeNumberMultiSegment()
	{
		return false;
	}

	private bool ConsumePropertyNameMultiSegment()
	{
		return false;
	}

	private bool ConsumeStringMultiSegment()
	{
		return false;
	}

	private bool ConsumeStringNextSegment()
	{
		return false;
	}

	private bool ConsumeStringAndValidateMultiSegment(ReadOnlySpan<byte> data, int idx)
	{
		return false;
	}

	private void RollBackState(scoped in PartialStateForRollback state, bool isError = false)
	{
	}

	private bool TryGetNumberMultiSegment(ReadOnlySpan<byte> data, out int consumed)
	{
		consumed = default;
		return false;
	}

	private ConsumeNumberResult ConsumeNegativeSignMultiSegment(ref ReadOnlySpan<byte> data, scoped ref int i, scoped in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeZeroMultiSegment(ref ReadOnlySpan<byte> data, scoped ref int i, scoped in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeIntegerDigitsMultiSegment(ref ReadOnlySpan<byte> data, scoped ref int i)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeDecimalDigitsMultiSegment(ref ReadOnlySpan<byte> data, scoped ref int i, scoped in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private ConsumeNumberResult ConsumeSignMultiSegment(ref ReadOnlySpan<byte> data, scoped ref int i, scoped in PartialStateForRollback rollBackState)
	{
		return ConsumeNumberResult.Success;
	}

	private bool ConsumeNextTokenOrRollbackMultiSegment(byte marker)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextTokenMultiSegment(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private ConsumeTokenResult ConsumeNextTokenFromLastNonCommentTokenMultiSegment()
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipAllCommentsMultiSegment(scoped ref byte marker)
	{
		return false;
	}

	private bool SkipAllCommentsMultiSegment(scoped ref byte marker, ExceptionResource resource)
	{
		return false;
	}

	private ConsumeTokenResult ConsumeNextTokenUntilAfterAllCommentsAreSkippedMultiSegment(byte marker)
	{
		return ConsumeTokenResult.Success;
	}

	private bool SkipOrConsumeCommentMultiSegmentWithRollback()
	{
		return false;
	}

	private bool SkipCommentMultiSegment(out int tailBytesToIgnore)
	{
		tailBytesToIgnore = default;
		return false;
	}

	private bool SkipSingleLineCommentMultiSegment(ReadOnlySpan<byte> localBuffer, out int tailBytesToSkip)
	{
		tailBytesToSkip = default;
		return false;
	}

	private int FindLineSeparatorMultiSegment(ReadOnlySpan<byte> localBuffer, scoped ref int dangerousLineSeparatorBytesConsumed)
	{
		return 0;
	}

	private void ThrowOnDangerousLineSeparatorMultiSegment(ReadOnlySpan<byte> localBuffer, scoped ref int dangerousLineSeparatorBytesConsumed)
	{
	}

	private bool SkipMultiLineCommentMultiSegment(ReadOnlySpan<byte> localBuffer)
	{
		return false;
	}

	private PartialStateForRollback CaptureState()
	{
		return default;
	}

	public string? GetString()
	{
		return null;
	}

	public readonly int CopyString(Span<byte> utf8Destination)
	{
		return 0;
	}

	internal readonly int CopyValue(Span<byte> utf8Destination)
	{
		return 0;
	}

	public readonly int CopyString(Span<char> destination)
	{
		return 0;
	}

	internal readonly int CopyValue(Span<char> destination)
	{
		return 0;
	}

	private readonly bool TryCopyEscapedString(Span<byte> destination, out int bytesWritten)
	{
		bytesWritten = default;
		return false;
	}

	public string GetComment()
	{
		return null;
	}

	public bool GetBoolean()
	{
		return false;
	}

	public byte[] GetBytesFromBase64()
	{
		return null;
	}

	public byte GetByte()
	{
		return 0;
	}

	internal byte GetByteWithQuotes()
	{
		return 0;
	}

	[CLSCompliant(false)]
	public sbyte GetSByte()
	{
		return 0;
	}

	internal sbyte GetSByteWithQuotes()
	{
		return 0;
	}

	public short GetInt16()
	{
		return 0;
	}

	internal short GetInt16WithQuotes()
	{
		return 0;
	}

	public int GetInt32()
	{
		return 0;
	}

	internal int GetInt32WithQuotes()
	{
		return 0;
	}

	public long GetInt64()
	{
		return 0L;
	}

	internal long GetInt64WithQuotes()
	{
		return 0L;
	}

	[CLSCompliant(false)]
	public ushort GetUInt16()
	{
		return 0;
	}

	internal ushort GetUInt16WithQuotes()
	{
		return 0;
	}

	[CLSCompliant(false)]
	public uint GetUInt32()
	{
		return 0u;
	}

	internal uint GetUInt32WithQuotes()
	{
		return 0u;
	}

	[CLSCompliant(false)]
	public ulong GetUInt64()
	{
		return 0uL;
	}

	internal ulong GetUInt64WithQuotes()
	{
		return 0uL;
	}

	public float GetSingle()
	{
		return 0f;
	}

	internal float GetSingleWithQuotes()
	{
		return 0f;
	}

	internal float GetSingleFloatingPointConstant()
	{
		return 0f;
	}

	public double GetDouble()
	{
		return 0.0;
	}

	internal double GetDoubleWithQuotes()
	{
		return 0.0;
	}

	internal double GetDoubleFloatingPointConstant()
	{
		return 0.0;
	}

	public decimal GetDecimal()
	{
		return 0m;
	}

	internal decimal GetDecimalWithQuotes()
	{
		return 0m;
	}

	public DateTime GetDateTime()
	{
		return default;
	}

	internal DateTime GetDateTimeNoValidation()
	{
		return default;
	}

	public DateTimeOffset GetDateTimeOffset()
	{
		return default;
	}

	internal DateTimeOffset GetDateTimeOffsetNoValidation()
	{
		return default;
	}

	public Guid GetGuid()
	{
		return default;
	}

	internal Guid GetGuidNoValidation()
	{
		return default;
	}

	public bool TryGetBytesFromBase64([NotNullWhen(true)] out byte[]? value)
	{
		value = null;
		return false;
	}

	public bool TryGetByte(out byte value)
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetByteCore(out byte value, ReadOnlySpan<byte> span)
	{
		value = default;
		return false;
	}

	[CLSCompliant(false)]
	public bool TryGetSByte(out sbyte value)
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetSByteCore(out sbyte value, ReadOnlySpan<byte> span)
	{
		value = default;
		return false;
	}

	public bool TryGetInt16(out short value)
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetInt16Core(out short value, ReadOnlySpan<byte> span)
	{
		value = default;
		return false;
	}

	public bool TryGetInt32(out int value)
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetInt32Core(out int value, ReadOnlySpan<byte> span)
	{
		value = default;
		return false;
	}

	public bool TryGetInt64(out long value)
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetInt64Core(out long value, ReadOnlySpan<byte> span)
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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetUInt16Core(out ushort value, ReadOnlySpan<byte> span)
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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetUInt32Core(out uint value, ReadOnlySpan<byte> span)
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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetUInt64Core(out ulong value, ReadOnlySpan<byte> span)
	{
		value = default;
		return false;
	}

	public bool TryGetSingle(out float value)
	{
		value = default;
		return false;
	}

	public bool TryGetDouble(out double value)
	{
		value = default;
		return false;
	}

	public bool TryGetDecimal(out decimal value)
	{
		value = 0m;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool TryGetDecimalCore(out decimal value, ReadOnlySpan<byte> span)
	{
		value = 0m;
		return false;
	}

	public bool TryGetDateTime(out DateTime value)
	{
		value = default;
		return false;
	}

	internal bool TryGetDateTimeCore(out DateTime value)
	{
		value = default;
		return false;
	}

	public bool TryGetDateTimeOffset(out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	internal bool TryGetDateTimeOffsetCore(out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	public bool TryGetGuid(out Guid value)
	{
		value = default;
		return false;
	}

	internal bool TryGetGuidCore(out Guid value)
	{
		value = default;
		return false;
	}
}
