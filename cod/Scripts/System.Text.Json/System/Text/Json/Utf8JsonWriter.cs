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
	public sealed class Utf8JsonWriter : IDisposable, IAsyncDisposable
	{
		internal enum EnclosingContainerType : byte
		{
			None = 0,
			Object = 5,
			Array = 16,
			Utf8StringSequence = 32,
			Utf16StringSequence = 48,
			Base64StringSequence = 64
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDisposeAsync_003Ed__76 : IAsyncStateMachine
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
		private struct _003CFlushAsync_003Ed__77 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Utf8JsonWriter _003C_003E4__this;

			public CancellationToken cancellationToken;

			private ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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

		private IBufferWriter<byte> _output;

		private Stream _stream;

		private ArrayBufferWriter<byte> _arrayBufferWriter;

		private Memory<byte> _memory;

		private EnclosingContainerType _enclosingContainer;

		private bool _commentAfterNoneOrPropertyName;

		private JsonTokenType _tokenType;

		private BitStack _bitStack;

		private byte[] _partialStringData;

		private byte _partialStringDataLength;

		private int _currentDepth;

		private JsonWriterOptions _options;

		private byte _indentByte;

		private int _indentLength;

		private int _newLineLength;

		private static readonly char[] s_singleLineCommentDelimiter;

		public int BytesPending { get; private set; }

		public long BytesCommitted { get; private set; }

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

		private bool IsWritingPartialString
		{
			get
			{
				return false;
			}
		}

		private bool CanWriteValue
		{
			get
			{
				return false;
			}
		}

		private Utf8JsonWriter()
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public Utf8JsonWriter(IBufferWriter<byte> bufferWriter, JsonWriterOptions options = default(JsonWriterOptions))
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public Utf8JsonWriter(Stream utf8Json, JsonWriterOptions options = default(JsonWriterOptions))
		{
		}

		private void SetOptions(JsonWriterOptions options)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Reset(Stream utf8Json)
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

		[AsyncStateMachine(typeof(_003CDisposeAsync_003Ed__76))]
		public ValueTask DisposeAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ValueTask);
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[AsyncStateMachine(typeof(_003CFlushAsync_003Ed__77))]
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

		[MethodImpl(MethodImplOptions.NoInlining)]
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private void OnValidateStartFailed()
		{
		}

		private void WriteStartIndented(byte token)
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

		[MethodImpl(MethodImplOptions.NoInlining)]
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

		private void WriteIndentation(Span<byte> buffer, int indent)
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

		[MethodImpl(MethodImplOptions.NoInlining)]
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private void ThrowInvalidOperationException(ExceptionResource resource)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private void ThrowInvalidOperationException_MismatchedObjectArray(byte token)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private void ThrowInvalidOperationException_DepthTooLarge()
		{
		}

		internal void WritePropertyName(DateTime value)
		{
		}

		internal void WritePropertyName(DateTimeOffset value)
		{
		}

		internal void WritePropertyName(decimal value)
		{
		}

		public void WriteNumber(JsonEncodedText propertyName, double value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, double value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, double value)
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

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, float value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, float value)
		{
		}

		private void WriteNumberIndented(ReadOnlySpan<byte> escapedPropertyName, float value)
		{
		}

		internal void WritePropertyName(float value)
		{
		}

		internal void WritePropertyName(Guid value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ValidateWritingProperty()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private void OnValidateWritingPropertyFailed()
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

		public void WriteBoolean(JsonEncodedText propertyName, bool value)
		{
		}

		private void WriteLiteralByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<byte> value)
		{
		}

		private void WriteLiteralMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<byte> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteLiteralSection(ReadOnlySpan<byte> escapedPropertyNameSection, ReadOnlySpan<byte> value)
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

		public void WriteNumber(JsonEncodedText propertyName, int value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, long value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, long value)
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

		[System.Runtime.CompilerServices.NullableContext(1)]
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

		[System.Runtime.CompilerServices.NullableContext(2)]
		public void WriteString(JsonEncodedText propertyName, string value)
		{
		}

		public void WriteString(JsonEncodedText propertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringHelperEscapeValue(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringEscapeValueOnly(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> value, int firstEscapeIndex)
		{
		}

		private void WriteStringByOptions(ReadOnlySpan<byte> utf8PropertyName, ReadOnlySpan<char> value)
		{
		}

		private void WriteStringMinimized(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue)
		{
		}

		private void WriteStringIndented(ReadOnlySpan<byte> escapedPropertyName, ReadOnlySpan<char> escapedValue)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(JsonEncodedText propertyName, ulong value)
		{
		}

		[CLSCompliant(false)]
		public void WriteNumber(JsonEncodedText propertyName, uint value)
		{
		}

		private void WriteNumberByOptions(ReadOnlySpan<byte> utf8PropertyName, ulong value)
		{
		}

		private void WriteNumberMinimized(ReadOnlySpan<byte> escapedPropertyName, ulong value)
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

		[MethodImpl(MethodImplOptions.NoInlining)]
		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private void OnValidateWritingValueFailed()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void Base64EncodeAndWrite(ReadOnlySpan<byte> bytes, Span<byte> output)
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

		[System.Runtime.CompilerServices.NullableContext(1)]
		public void WriteRawValue([StringSyntax("Json")] string json, bool skipInputValidation = false)
		{
		}

		public void WriteRawValue(ReadOnlySpan<byte> utf8Json, bool skipInputValidation = false)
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

		[System.Runtime.CompilerServices.NullableContext(2)]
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
