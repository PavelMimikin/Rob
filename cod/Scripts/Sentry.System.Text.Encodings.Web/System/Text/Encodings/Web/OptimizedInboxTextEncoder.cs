using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Text.Encodings.Web
{
	internal sealed class OptimizedInboxTextEncoder
	{
		[StructLayout(LayoutKind.Explicit)]
		private struct AllowedAsciiCodePoints
		{
			[FieldOffset(0)]
			private unsafe fixed byte AsBytes[16];

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			internal bool IsAllowedAsciiCodePoint(uint codePoint)
			{
				return false;
			}

			internal void PopulateAllowedCodePoints([In][IsReadOnly] ref AllowedBmpCodePointsBitmap allowedBmpCodePoints)
			{
			}
		}

		private struct AsciiPreescapedData
		{
			private unsafe fixed ulong Data[128];

			internal void PopulatePreescapedData([In][IsReadOnly] ref AllowedBmpCodePointsBitmap allowedCodePointsBmp, ScalarEscaperBase innerEncoder)
			{
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[IsReadOnly]
			internal bool TryGetPreescapedData(uint codePoint, out ulong preescapedData)
			{
				preescapedData = default(ulong);
				return false;
			}
		}

		private readonly AllowedAsciiCodePoints _allowedAsciiCodePoints;

		private readonly AsciiPreescapedData _asciiPreescapedData;

		private readonly AllowedBmpCodePointsBitmap _allowedBmpCodePoints;

		private readonly ScalarEscaperBase _scalarEscaper;

		internal OptimizedInboxTextEncoder(ScalarEscaperBase scalarEscaper, [In][IsReadOnly] ref AllowedBmpCodePointsBitmap allowedCodePointsBmp, bool forbidHtmlSensitiveCharacters = true, ReadOnlySpan<char> extraCharactersToEscape = default(ReadOnlySpan<char>))
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("FindFirstCharacterToEncode has been deprecated. It should only be used by the TextEncoder adapter.")]
		public unsafe int FindFirstCharacterToEncode(char* text, int textLength)
		{
			return 0;
		}

		[Obsolete("TryEncodeUnicodeScalar has been deprecated. It should only be used by the TextEncoder adapter.")]
		public unsafe bool TryEncodeUnicodeScalar(int unicodeScalar, char* buffer, int bufferLength, out int numberOfCharactersWritten)
		{
			numberOfCharactersWritten = default(int);
			return false;
		}

		public OperationStatus Encode(ReadOnlySpan<char> source, Span<char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock)
		{
			charsConsumed = default(int);
			charsWritten = default(int);
			return (OperationStatus)0;
		}

		public OperationStatus EncodeUtf8(ReadOnlySpan<byte> source, Span<byte> destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock)
		{
			bytesConsumed = default(int);
			bytesWritten = default(int);
			return (OperationStatus)0;
		}

		public int GetIndexOfFirstByteToEncode(ReadOnlySpan<byte> data)
		{
			return 0;
		}

		public int GetIndexOfFirstCharToEncode(ReadOnlySpan<char> data)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsScalarValueAllowed(Rune value)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void _AssertThisNotNull()
		{
		}
	}
}
