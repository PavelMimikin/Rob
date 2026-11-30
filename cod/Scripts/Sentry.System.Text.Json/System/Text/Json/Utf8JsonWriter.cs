using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json
{
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal sealed class Utf8JsonWriter : IDisposable, IAsyncDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDisposeAsync_003Ed__42 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncValueTaskMethodBuilder _003C_003Et__builder;

			public Utf8JsonWriter _003C_003E4__this;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
		private struct _003CFlushAsync_003Ed__43 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Utf8JsonWriter _003C_003E4__this;

			public CancellationToken cancellationToken;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private static readonly int s_newLineLength;

		private const int DefaultGrowthSize = 4096;

		private const int InitialGrowthSize = 256;

		private IBufferWriter<byte> _output;

		private Stream _stream;

		private ArrayBufferWriter<byte> _arrayBufferWriter;

		private Memory<byte> _memory;

		private bool _inObject;

		private bool _commentAfterNoneOrPropertyName;

		private JsonTokenType _tokenType;

		private BitStack _bitStack;

		private int _currentDepth;

		private JsonWriterOptions _options;

		private static readonly char[] s_singleLineCommentDelimiter;

		public int BytesPending { get; private set; }

		public long BytesCommitted { get; private set; }

		public JsonWriterOptions Options
		{
			get
			{
				return default(JsonWriterOptions);
			}
		}

		private int Indentation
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

		public int CurrentDepth
		{
			get
			{
				return 0;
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

		private static ReadOnlySpan<byte> SingleLineCommentDelimiterUtf8
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<byte>);
			}
		}

		private Utf8JsonWriter()
		{
		}

		[NullableContext(1)]
		public Utf8JsonWriter(IBufferWriter<byte> bufferWriter, JsonWriterOptions options = default(JsonWriterOptions))
		{
		}

		[NullableContext(1)]
		public Utf8JsonWriter(Stream utf8Json, JsonWriterOptions options = default(JsonWriterOptions))
		{
		}

		public void Reset()
		{
		}

		[NullableContext(1)]
		public void Reset(Stream utf8Json)
		{
		}

		[NullableContext(1)]
		public void Reset(IBufferWriter<byte> bufferWriter)
		{
		}

		internal void ResetAllStateForCacheReuse()
		{
		}

		internal void Reset(IBufferWriter<byte> bufferWriter, JsonWriterOptions options)
		{
		}

		internal static Utf8JsonWriter CreateEmptyInstanceForCaching()
		{
			return null;
		}

		private void ResetHelper()
		{
		}

		private void CheckNotDisposed()
		{
		}

		public void Flush()
		{
		}

		public void Dispose()
		{
		}

		[AsyncStateMachine(typeof(_003CDisposeAsync_003Ed__42))]
		public ValueTask DisposeAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		[NullableContext(1)]
		[AsyncStateMachine(typeof(_003CFlushAsync_003Ed__43))]
		public Task FlushAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void WriteStartArray()
		{
		}

		public void WriteStartObject()
		{
		}

		private void WriteStart(byte token)
		{
		}

		private void WriteStartMinimized(byte token)
		{
		}

		private void WriteStartSlow(byte token)
		{
		}

		private void ValidateStart()
		{
		}

		private void WriteStartIndented(byte token)
		{
		}

		public void WriteStartArray(JsonEncodedText propertyName)
		{
		}

		public void WriteStartObject(JsonEncodedText propertyName)
		{
		}

		private void WriteStartHelper(ReadOnlySpan<byte> utf8PropertyName, byte token)
		{
		}

		public void WriteStartArray(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		public void WriteStartObject(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		private void WriteStartEscape(ReadOnlySpan<byte> utf8PropertyName, byte token)
		{
		}

		private void WriteStartByOptions(ReadOnlySpan<byte> utf8PropertyName, byte token)
		{
		}

		private void WriteStartEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, byte token, int firstEscapeIndexProp)
		{
		}

		[NullableContext(1)]
		public void WriteStartArray(string propertyName)
		{
		}

		[NullableContext(1)]
		public void WriteStartObject(string propertyName)
		{
		}

		public void WriteStartArray(ReadOnlySpan<char> propertyName)
		{
		}

		public void WriteStartObject(ReadOnlySpan<char> propertyName)
		{
		}

		private void WriteStartEscape(ReadOnlySpan<char> propertyName, byte token)
		{
		}

		private void WriteStartByOptions(ReadOnlySpan<char> propertyName, byte token)
		{
		}

		private void WriteStartEscapeProperty(ReadOnlySpan<char> propertyName, byte token, int firstEscapeIndexProp)
		{
		}

		public void WriteEndArray()
		{
		}

		public void WriteEndObject()
		{
		}

		private void WriteEnd(byte token)
		{
		}

		private void WriteEndMinimized(byte token)
		{
		}

		private void WriteEndSlow(byte token)
		{
		}

		private void ValidateEnd(byte token)
		{
		}

		private void WriteEndIndented(byte token)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteNewLine(Span<byte> output)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void UpdateBitStackOnStart(byte token)
		{
		}

		private void Grow(int requiredSize)
		{
		}

		private void FirstCallToGetMemory(int requiredSize)
		{
		}

		private void SetFlagToAddListSeparatorBeforeNextItem()
		{
		}

		public void WriteBase64String(JsonEncodedText propertyName, ReadOnlySpan<byte> bytes)
		{
		}

		public void WriteBase64String([Nullable(1)] string propertyName, ReadOnlySpan<byte> bytes)
		{
		}

		public void WriteBase64String(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> bytes)
		{
		}

		public void WriteBase64String(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Escape(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Escape(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64EscapeProperty(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> bytes, int firstEscapeIndexProp)
		{
		}

		private void WriteBase64EscapeProperty(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> bytes, int firstEscapeIndexProp)
		{
		}

		private void WriteBase64ByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64ByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Minimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Minimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Indented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Indented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> bytes)
		{
		}

		public void WriteString(JsonEncodedText propertyName, DateTime value)
		{
		}

		[NullableContext(1)]
		public void WriteString(string propertyName, DateTime value)
		{
		}

		public void WriteString(ReadOnlySpan<char> propertyName, DateTime value)
		{
		}

		public void WriteString(ReadOnlySpan<byte> utf8PropertyName, DateTime value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<char> propertyName, DateTime value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<byte> utf8PropertyName, DateTime value)
		{
		}

		private void WriteStringEscapeProperty(ReadOnlySpan<char> propertyName, DateTime value, int firstEscapeIndexProp)
		{
		}

		private void WriteStringEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, DateTime value, int firstEscapeIndexProp)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<char> propertyName, DateTime value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, DateTime value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, DateTime value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, DateTime value)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, DateTime value)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, DateTime value)
		{
		}

		internal void WritePropertyName(DateTime value)
		{
		}

		public void WriteString(JsonEncodedText propertyName, DateTimeOffset value)
		{
		}

		[NullableContext(1)]
		public void WriteString(string propertyName, DateTimeOffset value)
		{
		}

		public void WriteString(ReadOnlySpan<char> propertyName, DateTimeOffset value)
		{
		}

		public void WriteString(ReadOnlySpan<byte> utf8PropertyName, DateTimeOffset value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<char> propertyName, DateTimeOffset value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<byte> utf8PropertyName, DateTimeOffset value)
		{
		}

		private void WriteStringEscapeProperty(ReadOnlySpan<char> propertyName, DateTimeOffset value, int firstEscapeIndexProp)
		{
		}

		private void WriteStringEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, DateTimeOffset value, int firstEscapeIndexProp)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<char> propertyName, DateTimeOffset value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, DateTimeOffset value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, DateTimeOffset value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, DateTimeOffset value)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, DateTimeOffset value)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, DateTimeOffset value)
		{
		}

		internal void WritePropertyName(DateTimeOffset value)
		{
		}

		public void WriteNumber(JsonEncodedText propertyName, decimal value)
		{
		}

		[NullableContext(1)]
		public void WriteNumber(string propertyName, decimal value)
		{
		}

		public void WriteNumber(ReadOnlySpan<char> propertyName, decimal value)
		{
		}

		public void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, decimal value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<char> propertyName, decimal value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<byte> utf8PropertyName, decimal value)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, decimal value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, decimal value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, decimal value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, decimal value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, decimal value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, decimal value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, decimal value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<byte> escapedPropertyName, decimal value)
		{
		}

		internal void WritePropertyName(decimal value)
		{
		}

		public void WriteNumber(JsonEncodedText propertyName, double value)
		{
		}

		[NullableContext(1)]
		public void WriteNumber(string propertyName, double value)
		{
		}

		public void WriteNumber(ReadOnlySpan<char> propertyName, double value)
		{
		}

		public void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, double value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<char> propertyName, double value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<byte> utf8PropertyName, double value)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, double value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, double value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, double value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, double value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, double value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, double value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, double value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<byte> escapedPropertyName, double value)
		{
		}

		internal void WritePropertyName(double value)
		{
		}

		public void WriteNumber(JsonEncodedText propertyName, float value)
		{
		}

		[NullableContext(1)]
		public void WriteNumber(string propertyName, float value)
		{
		}

		public void WriteNumber(ReadOnlySpan<char> propertyName, float value)
		{
		}

		public void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, float value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<char> propertyName, float value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<byte> utf8PropertyName, float value)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, float value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, float value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, float value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, float value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, float value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, float value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, float value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<byte> escapedPropertyName, float value)
		{
		}

		internal void WritePropertyName(float value)
		{
		}

		internal void WriteNumber(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> utf8FormattedNumber)
		{
		}

		internal void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> utf8FormattedNumber)
		{
		}

		internal void WriteNumber(JsonEncodedText propertyName, ReadOnlySpan<byte> utf8FormattedNumber)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
		{
		}

		public void WriteString(JsonEncodedText propertyName, Guid value)
		{
		}

		[NullableContext(1)]
		public void WriteString(string propertyName, Guid value)
		{
		}

		public void WriteString(ReadOnlySpan<char> propertyName, Guid value)
		{
		}

		public void WriteString(ReadOnlySpan<byte> utf8PropertyName, Guid value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<char> propertyName, Guid value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<byte> utf8PropertyName, Guid value)
		{
		}

		private void WriteStringEscapeProperty(ReadOnlySpan<char> propertyName, Guid value, int firstEscapeIndexProp)
		{
		}

		private void WriteStringEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, Guid value, int firstEscapeIndexProp)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<char> propertyName, Guid value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, Guid value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, Guid value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, Guid value)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, Guid value)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, Guid value)
		{
		}

		internal void WritePropertyName(Guid value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidatePropertyNameAndDepth(ReadOnlySpan<char> propertyName)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidatePropertyNameAndDepth(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidateDepth()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidateWritingProperty()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidateWritingProperty(byte token)
		{
		}

		private void WritePropertyNameMinimized(ReadOnlySpan<byte> escapedPropertyName, byte token)
		{
		}

		private void WritePropertyNameIndented(ReadOnlySpan<byte> escapedPropertyName, byte token)
		{
		}

		private void WritePropertyNameMinimized(ReadOnlySpan<char> escapedPropertyName, byte token)
		{
		}

		private void WritePropertyNameIndented(ReadOnlySpan<char> escapedPropertyName, byte token)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void TranscodeAndWrite(ReadOnlySpan<char> escapedPropertyName, Span<byte> output)
		{
		}

		public void WriteNull(JsonEncodedText propertyName)
		{
		}

		internal void WriteNullSection(ReadOnlySpan<byte> escapedPropertyNameSection)
		{
		}

		private void WriteLiteralHelper(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
		{
		}

		[NullableContext(1)]
		public void WriteNull(string propertyName)
		{
		}

		public void WriteNull(ReadOnlySpan<char> propertyName)
		{
		}

		public void WriteNull(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		public void WriteBoolean(JsonEncodedText propertyName, bool value)
		{
		}

		[NullableContext(1)]
		public void WriteBoolean(string propertyName, bool value)
		{
		}

		public void WriteBoolean(ReadOnlySpan<char> propertyName, bool value)
		{
		}

		public void WriteBoolean(ReadOnlySpan<byte> utf8PropertyName, bool value)
		{
		}

		private void WriteLiteralEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralEscape(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralEscapeProperty(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value, int firstEscapeIndexProp)
		{
		}

		private void WriteLiteralEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value, int firstEscapeIndexProp)
		{
		}

		private void WriteLiteralByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralMinimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteLiteralSection(ReadOnlySpan<byte> escapedPropertyNameSection, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralIndented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> value)
		{
		}

		internal void WritePropertyName(bool value)
		{
		}

		public void WriteNumber(JsonEncodedText propertyName, long value)
		{
		}

		[NullableContext(1)]
		public void WriteNumber(string propertyName, long value)
		{
		}

		public void WriteNumber(ReadOnlySpan<char> propertyName, long value)
		{
		}

		public void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, long value)
		{
		}

		public void WriteNumber(JsonEncodedText propertyName, int value)
		{
		}

		[NullableContext(1)]
		public void WriteNumber(string propertyName, int value)
		{
		}

		public void WriteNumber(ReadOnlySpan<char> propertyName, int value)
		{
		}

		public void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, int value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<char> propertyName, long value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<byte> utf8PropertyName, long value)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, long value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, long value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, long value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, long value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, long value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, long value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, long value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<byte> escapedPropertyName, long value)
		{
		}

		internal void WritePropertyName(int value)
		{
		}

		internal void WritePropertyName(long value)
		{
		}

		public void WritePropertyName(JsonEncodedText propertyName)
		{
		}

		internal void WritePropertyNameSection(ReadOnlySpan<byte> escapedPropertyNameSection)
		{
		}

		private void WritePropertyNameHelper(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		[NullableContext(1)]
		public void WritePropertyName(string propertyName)
		{
		}

		public void WritePropertyName(ReadOnlySpan<char> propertyName)
		{
		}

		private void WriteStringEscapeProperty([ScopedRef] ReadOnlySpan<char> propertyName, int firstEscapeIndexProp)
		{
		}

		private void WriteStringByOptionsPropertyName(ReadOnlySpan<char> propertyName)
		{
		}

		private void WriteStringMinimizedPropertyName(ReadOnlySpan<char> escapedPropertyName)
		{
		}

		private void WriteStringIndentedPropertyName(ReadOnlySpan<char> escapedPropertyName)
		{
		}

		public void WritePropertyName(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		private void WritePropertyNameUnescaped(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		private void WriteStringEscapeProperty([ScopedRef] ReadOnlySpan<byte> utf8PropertyName, int firstEscapeIndexProp)
		{
		}

		private void WriteStringByOptionsPropertyName(ReadOnlySpan<byte> utf8PropertyName)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteStringMinimizedPropertyName(ReadOnlySpan<byte> escapedPropertyName)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteStringPropertyNameSection(ReadOnlySpan<byte> escapedPropertyNameSection)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteStringIndentedPropertyName(ReadOnlySpan<byte> escapedPropertyName)
		{
		}

		public void WriteString(JsonEncodedText propertyName, JsonEncodedText value)
		{
		}

		private void WriteStringHelper(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		[NullableContext(1)]
		public void WriteString(string propertyName, JsonEncodedText value)
		{
		}

		[NullableContext(1)]
		public void WriteString(string propertyName, [Nullable(2)] string value)
		{
		}

		public void WriteString(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
		{
		}

		public void WriteString(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		[NullableContext(2)]
		public void WriteString(JsonEncodedText propertyName, string value)
		{
		}

		public void WriteString(JsonEncodedText propertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringHelperEscapeValue(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
		{
		}

		public void WriteString([Nullable(1)] string propertyName, ReadOnlySpan<char> value)
		{
		}

		public void WriteString(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
		{
		}

		public void WriteString(JsonEncodedText propertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringHelperEscapeValue(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		public void WriteString([Nullable(1)] string propertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		public void WriteString(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		public void WriteString(ReadOnlySpan<char> propertyName, JsonEncodedText value)
		{
		}

		private void WriteStringHelperEscapeProperty(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		public void WriteString(ReadOnlySpan<char> propertyName, [Nullable(2)] string value)
		{
		}

		public void WriteString(ReadOnlySpan<byte> utf8PropertyName, JsonEncodedText value)
		{
		}

		private void WriteStringHelperEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		public void WriteString(ReadOnlySpan<byte> utf8PropertyName, [Nullable(2)] string value)
		{
		}

		private void WriteStringEscapeValueOnly(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> utf8Value, int firstEscapeIndex)
		{
		}

		private void WriteStringEscapeValueOnly(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> value, int firstEscapeIndex)
		{
		}

		private void WriteStringEscapePropertyOnly(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> escapedValue, int firstEscapeIndex)
		{
		}

		private void WriteStringEscapePropertyOnly(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> escapedValue, int firstEscapeIndex)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringEscapePropertyOrValue([ScopedRef] ReadOnlySpan<char> propertyName, [ScopedRef] ReadOnlySpan<char> value, int firstEscapeIndexProp, int firstEscapeIndexVal)
		{
		}

		private void WriteStringEscapePropertyOrValue([ScopedRef] ReadOnlySpan<byte> utf8PropertyName, [ScopedRef] ReadOnlySpan<byte> utf8Value, int firstEscapeIndexProp, int firstEscapeIndexVal)
		{
		}

		private void WriteStringEscapePropertyOrValue([ScopedRef] ReadOnlySpan<char> propertyName, [ScopedRef] ReadOnlySpan<byte> utf8Value, int firstEscapeIndexProp, int firstEscapeIndexVal)
		{
		}

		private void WriteStringEscapePropertyOrValue([ScopedRef] ReadOnlySpan<byte> utf8PropertyName, [ScopedRef] ReadOnlySpan<char> value, int firstEscapeIndexProp, int firstEscapeIndexVal)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<char> escapedValue)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> escapedValue)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> escapedValue)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<char> escapedValue)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> escapedValue)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<char> escapedPropertyName, ReadOnlySpan<byte> escapedValue)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(JsonEncodedText propertyName, ulong value)
		{
		}

		[NullableContext(1)]
		[CLSCompliant(false)]
		public void WriteNumber(string propertyName, ulong value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(ReadOnlySpan<char> propertyName, ulong value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, ulong value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(JsonEncodedText propertyName, uint value)
		{
		}

		[NullableContext(1)]
		[CLSCompliant(false)]
		public void WriteNumber(string propertyName, uint value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(ReadOnlySpan<char> propertyName, uint value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(ReadOnlySpan<byte> utf8PropertyName, uint value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<char> propertyName, ulong value)
		{
		}

		private void WriteNumberEscape(ReadOnlySpan<byte> utf8PropertyName, ulong value)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<char> propertyName, ulong value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberEscapeProperty(ReadOnlySpan<byte> utf8PropertyName, ulong value, int firstEscapeIndexProp)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<char> propertyName, ulong value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, ulong value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<char> escapedPropertyName, ulong value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, ulong value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<char> escapedPropertyName, ulong value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<byte> escapedPropertyName, ulong value)
		{
		}

		internal void WritePropertyName(uint value)
		{
		}

		internal void WritePropertyName(ulong value)
		{
		}

		public void WriteBase64StringValue(ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64ByOptions(ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Minimized(ReadOnlySpan<byte> bytes)
		{
		}

		private void WriteBase64Indented(ReadOnlySpan<byte> bytes)
		{
		}

		[NullableContext(1)]
		public void WriteCommentValue(string value)
		{
		}

		public void WriteCommentValue(ReadOnlySpan<char> value)
		{
		}

		private void WriteCommentByOptions(ReadOnlySpan<char> value)
		{
		}

		private void WriteCommentMinimized(ReadOnlySpan<char> value)
		{
		}

		private void WriteCommentIndented(ReadOnlySpan<char> value)
		{
		}

		public void WriteCommentValue(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteCommentByOptions(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteCommentMinimized(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteCommentIndented(ReadOnlySpan<byte> utf8Value)
		{
		}

		public void WriteStringValue(DateTime value)
		{
		}

		private void WriteStringValueMinimized(DateTime value)
		{
		}

		private void WriteStringValueIndented(DateTime value)
		{
		}

		public void WriteStringValue(DateTimeOffset value)
		{
		}

		private void WriteStringValueMinimized(DateTimeOffset value)
		{
		}

		private void WriteStringValueIndented(DateTimeOffset value)
		{
		}

		public void WriteNumberValue(decimal value)
		{
		}

		private void WriteNumberValueMinimized(decimal value)
		{
		}

		private void WriteNumberValueIndented(decimal value)
		{
		}

		internal void WriteNumberValueAsString(decimal value)
		{
		}

		public void WriteNumberValue(double value)
		{
		}

		private void WriteNumberValueMinimized(double value)
		{
		}

		private void WriteNumberValueIndented(double value)
		{
		}

		private static bool TryFormatDouble(double value, Span<byte> destination, out int bytesWritten)
		{
			bytesWritten = default(int);
			return false;
		}

		internal void WriteNumberValueAsString(double value)
		{
		}

		internal void WriteFloatingPointConstant(double value)
		{
		}

		public void WriteNumberValue(float value)
		{
		}

		private void WriteNumberValueMinimized(float value)
		{
		}

		private void WriteNumberValueIndented(float value)
		{
		}

		private static bool TryFormatSingle(float value, Span<byte> destination, out int bytesWritten)
		{
			bytesWritten = default(int);
			return false;
		}

		internal void WriteNumberValueAsString(float value)
		{
		}

		internal void WriteFloatingPointConstant(float value)
		{
		}

		internal void WriteNumberValue(ReadOnlySpan<byte> utf8FormattedNumber)
		{
		}

		private void WriteNumberValueMinimized(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteNumberValueIndented(ReadOnlySpan<byte> utf8Value)
		{
		}

		public void WriteStringValue(Guid value)
		{
		}

		private void WriteStringValueMinimized(Guid value)
		{
		}

		private void WriteStringValueIndented(Guid value)
		{
		}

		private void ValidateWritingValue()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Base64EncodeAndWrite(ReadOnlySpan<byte> bytes, Span<byte> output, int encodingLength)
		{
		}

		public void WriteNullValue()
		{
		}

		public void WriteBooleanValue(bool value)
		{
		}

		private void WriteLiteralByOptions(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteLiteralMinimized(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteLiteralIndented(ReadOnlySpan<byte> utf8Value)
		{
		}

		[NullableContext(1)]
		public void WriteRawValue([StringSyntax("Json")] string json, bool skipInputValidation = false)
		{
		}

		public void WriteRawValue([StringSyntax("Json")] ReadOnlySpan<char> json, bool skipInputValidation = false)
		{
		}

		public void WriteRawValue(ReadOnlySpan<byte> utf8Json, bool skipInputValidation = false)
		{
		}

		public void WriteRawValue(ReadOnlySequence<byte> utf8Json, bool skipInputValidation = false)
		{
		}

		private void TranscodeAndWriteRawValue(ReadOnlySpan<char> json, bool skipInputValidation)
		{
		}

		private void WriteRawValueCore(ReadOnlySpan<byte> utf8Json, bool skipInputValidation)
		{
		}

		public void WriteNumberValue(int value)
		{
		}

		public void WriteNumberValue(long value)
		{
		}

		private void WriteNumberValueMinimized(long value)
		{
		}

		private void WriteNumberValueIndented(long value)
		{
		}

		internal void WriteNumberValueAsString(long value)
		{
		}

		public void WriteStringValue(JsonEncodedText value)
		{
		}

		[NullableContext(2)]
		public void WriteStringValue(string value)
		{
		}

		public void WriteStringValue(ReadOnlySpan<char> value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<char> value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<char> value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<char> escapedValue)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<char> escapedValue)
		{
		}

		private void WriteStringEscapeValue(ReadOnlySpan<char> value, int firstEscapeIndexVal)
		{
		}

		public void WriteStringValue(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringEscape(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<byte> utf8Value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<byte> escapedValue)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<byte> escapedValue)
		{
		}

		private void WriteStringEscapeValue(ReadOnlySpan<byte> utf8Value, int firstEscapeIndexVal)
		{
		}

		internal void WriteNumberValueAsStringUnescaped(ReadOnlySpan<byte> utf8Value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumberValue(uint value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumberValue(ulong value)
		{
		}

		private void WriteNumberValueMinimized(ulong value)
		{
		}

		private void WriteNumberValueIndented(ulong value)
		{
		}

		internal void WriteNumberValueAsString(ulong value)
		{
		}
	}
}
