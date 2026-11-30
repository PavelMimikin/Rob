using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Json
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal struct Utf8JsonReader
	{
		[IsReadOnly]
		private struct PartialStateForRollback
		{
			public readonly long _prevTotalConsumed;

			public readonly long _prevBytePositionInLine;

			public readonly int _prevConsumed;

			public readonly SequencePosition _prevCurrentPosition;

			public PartialStateForRollback(long totalConsumed, long bytePositionInLine, int consumed, SequencePosition currentPosition)
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				_prevTotalConsumed = 0L;
				_prevBytePositionInLine = 0L;
				_prevConsumed = 0;
				_prevCurrentPosition = default(SequencePosition);
			}

			public SequencePosition GetStartPosition(int offset = 0)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(SequencePosition);
			}
		}

		private ReadOnlySpan<byte> _buffer;

		private readonly bool _isFinalBlock;

		private readonly bool _isInputSequence;

		private long _lineNumber;

		private long _bytePositionInLine;

		private int _consumed;

		private bool _inObject;

		private bool _isNotPrimitive;

		private JsonTokenType _tokenType;

		private JsonTokenType _previousTokenType;

		private JsonReaderOptions _readerOptions;

		private BitStack _bitStack;

		private long _totalConsumed;

		private bool _isLastSegment;

		private readonly bool _isMultiSegment;

		private bool _trailingCommaBeforeComment;

		private SequencePosition _nextPosition;

		private SequencePosition _currentPosition;

		private readonly ReadOnlySequence<byte> _sequence;

		private bool IsLastSpan
		{
			get
			{
				return false;
			}
		}

		internal ReadOnlySequence<byte> OriginalSequence
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySequence<byte>);
			}
		}

		internal ReadOnlySpan<byte> OriginalSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<byte>);
			}
		}

		internal int ValueLength
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public ReadOnlySpan<byte> ValueSpan
		{
			[IsReadOnly]
			get;
			private set; }

		public long BytesConsumed
		{
			[IsReadOnly]
			get
			{
				return 0L;
			}
		}

		public long TokenStartIndex
		{
			[IsReadOnly]
			get;
			private set; }

		public int CurrentDepth
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		internal bool IsInArray
		{
			get
			{
				return false;
			}
		}

		public JsonTokenType TokenType
		{
			[IsReadOnly]
			get
			{
				return JsonTokenType.None;
			}
		}

		public bool HasValueSequence
		{
			[IsReadOnly]
			get;
			private set; }

		public bool ValueIsEscaped
		{
			[IsReadOnly]
			get;
			private set; }

		public bool IsFinalBlock
		{
			[IsReadOnly]
			get
			{
				return false;
			}
		}

		public ReadOnlySequence<byte> ValueSequence
		{
			[IsReadOnly]
			get;
			private set; }

		public SequencePosition Position
		{
			[IsReadOnly]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(SequencePosition);
			}
		}

		public JsonReaderState CurrentState
		{
			[IsReadOnly]
			get
			{
				return default(JsonReaderState);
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

		[Nullable(1)]
		private string DebugTokenType
		{
			get
			{
				return null;
			}
		}

		public Utf8JsonReader(ReadOnlySpan<byte> jsonData, bool isFinalBlock, JsonReaderState state)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			_buffer = default(ReadOnlySpan<byte>);
			_isFinalBlock = false;
			_isInputSequence = false;
			_lineNumber = 0L;
			_bytePositionInLine = 0L;
			_consumed = 0;
			_inObject = false;
			_isNotPrimitive = false;
			_tokenType = JsonTokenType.None;
			_previousTokenType = JsonTokenType.None;
			_readerOptions = default(JsonReaderOptions);
			_bitStack = default(BitStack);
			_totalConsumed = 0L;
			_isLastSegment = false;
			_isMultiSegment = false;
			_trailingCommaBeforeComment = false;
			_nextPosition = default(SequencePosition);
			_currentPosition = default(SequencePosition);
			_sequence = default(ReadOnlySequence<byte>);
			ValueSpan = default(ReadOnlySpan<byte>);
			TokenStartIndex = 0L;
			HasValueSequence = false;
			ValueIsEscaped = false;
			ValueSequence = default(ReadOnlySequence<byte>);
		}

		public Utf8JsonReader(ReadOnlySpan<byte> jsonData, JsonReaderOptions options = default(JsonReaderOptions))
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			_buffer = default(ReadOnlySpan<byte>);
			_isFinalBlock = false;
			_isInputSequence = false;
			_lineNumber = 0L;
			_bytePositionInLine = 0L;
			_consumed = 0;
			_inObject = false;
			_isNotPrimitive = false;
			_tokenType = JsonTokenType.None;
			_previousTokenType = JsonTokenType.None;
			_readerOptions = default(JsonReaderOptions);
			_bitStack = default(BitStack);
			_totalConsumed = 0L;
			_isLastSegment = false;
			_isMultiSegment = false;
			_trailingCommaBeforeComment = false;
			_nextPosition = default(SequencePosition);
			_currentPosition = default(SequencePosition);
			_sequence = default(ReadOnlySequence<byte>);
			ValueSpan = default(ReadOnlySpan<byte>);
			TokenStartIndex = 0L;
			HasValueSequence = false;
			ValueIsEscaped = false;
			ValueSequence = default(ReadOnlySequence<byte>);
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

		[IsReadOnly]
		public bool ValueTextEquals(ReadOnlySpan<byte> utf8Text)
		{
			return false;
		}

		[IsReadOnly]
		[NullableContext(2)]
		public bool ValueTextEquals(string text)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		private bool TextEqualsHelper(ReadOnlySpan<byte> otherUtf8Text)
		{
			return false;
		}

		[IsReadOnly]
		public bool ValueTextEquals(ReadOnlySpan<char> text)
		{
			return false;
		}

		[IsReadOnly]
		private bool CompareToSequence(ReadOnlySpan<byte> other)
		{
			return false;
		}

		[IsReadOnly]
		private bool UnescapeAndCompare(ReadOnlySpan<byte> other)
		{
			return false;
		}

		[IsReadOnly]
		private bool UnescapeSequenceAndCompare(ReadOnlySpan<byte> other)
		{
			return false;
		}

		private static bool IsTokenTypeString(JsonTokenType tokenType)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		private bool MatchNotPossible(int charTextLength)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[IsReadOnly]
		private bool MatchNotPossibleSequence(int charTextLength)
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
			consumed = default(int);
			return false;
		}

		private ConsumeNumberResult ConsumeNegativeSign(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeZero(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeIntegerDigits(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeDecimalDigits(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeSign(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i)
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

		private bool SkipAllComments([ScopedRef] ref byte marker)
		{
			return false;
		}

		private bool SkipAllComments([ScopedRef] ref byte marker, ExceptionResource resource)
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
			idx = default(int);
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
			idx = default(int);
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
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<byte>);
		}

		public Utf8JsonReader(ReadOnlySequence<byte> jsonData, bool isFinalBlock, JsonReaderState state)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			_buffer = default(ReadOnlySpan<byte>);
			_isFinalBlock = false;
			_isInputSequence = false;
			_lineNumber = 0L;
			_bytePositionInLine = 0L;
			_consumed = 0;
			_inObject = false;
			_isNotPrimitive = false;
			_tokenType = JsonTokenType.None;
			_previousTokenType = JsonTokenType.None;
			_readerOptions = default(JsonReaderOptions);
			_bitStack = default(BitStack);
			_totalConsumed = 0L;
			_isLastSegment = false;
			_isMultiSegment = false;
			_trailingCommaBeforeComment = false;
			_nextPosition = default(SequencePosition);
			_currentPosition = default(SequencePosition);
			_sequence = default(ReadOnlySequence<byte>);
			ValueSpan = default(ReadOnlySpan<byte>);
			TokenStartIndex = 0L;
			HasValueSequence = false;
			ValueIsEscaped = false;
			ValueSequence = default(ReadOnlySequence<byte>);
		}

		public Utf8JsonReader(ReadOnlySequence<byte> jsonData, JsonReaderOptions options = default(JsonReaderOptions))
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			_buffer = default(ReadOnlySpan<byte>);
			_isFinalBlock = false;
			_isInputSequence = false;
			_lineNumber = 0L;
			_bytePositionInLine = 0L;
			_consumed = 0;
			_inObject = false;
			_isNotPrimitive = false;
			_tokenType = JsonTokenType.None;
			_previousTokenType = JsonTokenType.None;
			_readerOptions = default(JsonReaderOptions);
			_bitStack = default(BitStack);
			_totalConsumed = 0L;
			_isLastSegment = false;
			_isMultiSegment = false;
			_trailingCommaBeforeComment = false;
			_nextPosition = default(SequencePosition);
			_currentPosition = default(SequencePosition);
			_sequence = default(ReadOnlySequence<byte>);
			ValueSpan = default(ReadOnlySpan<byte>);
			TokenStartIndex = 0L;
			HasValueSequence = false;
			ValueIsEscaped = false;
			ValueSequence = default(ReadOnlySequence<byte>);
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
			consumed = default(int);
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

		private void RollBackState([In][ScopedRef][IsReadOnly] ref PartialStateForRollback state, bool isError = false)
		{
		}

		private bool TryGetNumberMultiSegment(ReadOnlySpan<byte> data, out int consumed)
		{
			consumed = default(int);
			return false;
		}

		private ConsumeNumberResult ConsumeNegativeSignMultiSegment(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i, [In][ScopedRef][IsReadOnly] ref PartialStateForRollback rollBackState)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeZeroMultiSegment(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i, [In][ScopedRef][IsReadOnly] ref PartialStateForRollback rollBackState)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeIntegerDigitsMultiSegment(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeDecimalDigitsMultiSegment(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i, [In][ScopedRef][IsReadOnly] ref PartialStateForRollback rollBackState)
		{
			return ConsumeNumberResult.Success;
		}

		private ConsumeNumberResult ConsumeSignMultiSegment(ref ReadOnlySpan<byte> data, [ScopedRef] ref int i, [In][ScopedRef][IsReadOnly] ref PartialStateForRollback rollBackState)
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

		private bool SkipAllCommentsMultiSegment([ScopedRef] ref byte marker)
		{
			return false;
		}

		private bool SkipAllCommentsMultiSegment([ScopedRef] ref byte marker, ExceptionResource resource)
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
			tailBytesToIgnore = default(int);
			return false;
		}

		private bool SkipSingleLineCommentMultiSegment(ReadOnlySpan<byte> localBuffer, out int tailBytesToSkip)
		{
			tailBytesToSkip = default(int);
			return false;
		}

		private int FindLineSeparatorMultiSegment(ReadOnlySpan<byte> localBuffer, [ScopedRef] ref int dangerousLineSeparatorBytesConsumed)
		{
			return 0;
		}

		private void ThrowOnDangerousLineSeparatorMultiSegment(ReadOnlySpan<byte> localBuffer, [ScopedRef] ref int dangerousLineSeparatorBytesConsumed)
		{
		}

		private bool SkipMultiLineCommentMultiSegment(ReadOnlySpan<byte> localBuffer)
		{
			return false;
		}

		private PartialStateForRollback CaptureState()
		{
			return default(PartialStateForRollback);
		}

		[NullableContext(2)]
		public string GetString()
		{
			return null;
		}

		[IsReadOnly]
		public int CopyString(Span<byte> utf8Destination)
		{
			return 0;
		}

		[IsReadOnly]
		internal int CopyValue(Span<byte> utf8Destination)
		{
			return 0;
		}

		[IsReadOnly]
		public int CopyString(Span<char> destination)
		{
			return 0;
		}

		[IsReadOnly]
		internal int CopyValue(Span<char> destination)
		{
			return 0;
		}

		[IsReadOnly]
		private bool TryCopyEscapedString(Span<byte> destination, out int bytesWritten)
		{
			bytesWritten = default(int);
			return false;
		}

		[NullableContext(1)]
		public string GetComment()
		{
			return null;
		}

		public bool GetBoolean()
		{
			return false;
		}

		[NullableContext(1)]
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
			return default(decimal);
		}

		internal decimal GetDecimalWithQuotes()
		{
			return default(decimal);
		}

		public DateTime GetDateTime()
		{
			return default(DateTime);
		}

		internal DateTime GetDateTimeNoValidation()
		{
			return default(DateTime);
		}

		public DateTimeOffset GetDateTimeOffset()
		{
			return default(DateTimeOffset);
		}

		internal DateTimeOffset GetDateTimeOffsetNoValidation()
		{
			return default(DateTimeOffset);
		}

		public Guid GetGuid()
		{
			return default(Guid);
		}

		internal Guid GetGuidNoValidation()
		{
			return default(Guid);
		}

		[NullableContext(2)]
		public bool TryGetBytesFromBase64([NotNullWhen(true)] out byte[] value)
		{
			value = null;
			return false;
		}

		public bool TryGetByte(out byte value)
		{
			value = default(byte);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetByteCore(out byte value, ReadOnlySpan<byte> span)
		{
			value = default(byte);
			return false;
		}

		[CLSCompliant(false)]
		public bool TryGetSByte(out sbyte value)
		{
			value = default(sbyte);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetSByteCore(out sbyte value, ReadOnlySpan<byte> span)
		{
			value = default(sbyte);
			return false;
		}

		public bool TryGetInt16(out short value)
		{
			value = default(short);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetInt16Core(out short value, ReadOnlySpan<byte> span)
		{
			value = default(short);
			return false;
		}

		public bool TryGetInt32(out int value)
		{
			value = default(int);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetInt32Core(out int value, ReadOnlySpan<byte> span)
		{
			value = default(int);
			return false;
		}

		public bool TryGetInt64(out long value)
		{
			value = default(long);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetInt64Core(out long value, ReadOnlySpan<byte> span)
		{
			value = default(long);
			return false;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt16(out ushort value)
		{
			value = default(ushort);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetUInt16Core(out ushort value, ReadOnlySpan<byte> span)
		{
			value = default(ushort);
			return false;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt32(out uint value)
		{
			value = default(uint);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetUInt32Core(out uint value, ReadOnlySpan<byte> span)
		{
			value = default(uint);
			return false;
		}

		[CLSCompliant(false)]
		public bool TryGetUInt64(out ulong value)
		{
			value = default(ulong);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetUInt64Core(out ulong value, ReadOnlySpan<byte> span)
		{
			value = default(ulong);
			return false;
		}

		public bool TryGetSingle(out float value)
		{
			value = default(float);
			return false;
		}

		public bool TryGetDouble(out double value)
		{
			value = default(double);
			return false;
		}

		public bool TryGetDecimal(out decimal value)
		{
			value = default(decimal);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryGetDecimalCore(out decimal value, ReadOnlySpan<byte> span)
		{
			value = default(decimal);
			return false;
		}

		public bool TryGetDateTime(out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		internal bool TryGetDateTimeCore(out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		public bool TryGetDateTimeOffset(out DateTimeOffset value)
		{
			value = default(DateTimeOffset);
			return false;
		}

		internal bool TryGetDateTimeOffsetCore(out DateTimeOffset value)
		{
			value = default(DateTimeOffset);
			return false;
		}

		public bool TryGetGuid(out Guid value)
		{
			value = default(Guid);
			return false;
		}

		internal bool TryGetGuidCore(out Guid value)
		{
			value = default(Guid);
			return false;
		}
	}
}
