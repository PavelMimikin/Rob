using System.Buffers;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Encodings.Web
{
	public abstract class TextEncoder
	{
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public unsafe abstract bool TryEncodeUnicodeScalar(int unicodeScalar, char* buffer, int bufferLength, out int numberOfCharactersWritten);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool TryEncodeUnicodeScalar(uint unicodeScalar, Span<char> buffer, out int charsWritten)
		{
			charsWritten = default(int);
			return false;
		}

		private bool TryEncodeUnicodeScalarUtf8(uint unicodeScalar, Span<char> utf16ScratchBuffer, Span<byte> utf8Destination, out int bytesWritten)
		{
			bytesWritten = default(int);
			return false;
		}

		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public unsafe abstract int FindFirstCharacterToEncode(char* text, int textLength);

		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract bool WillEncode(int unicodeScalar);

		public virtual OperationStatus EncodeUtf8(ReadOnlySpan<byte> utf8Source, Span<byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock = true)
		{
			bytesConsumed = default(int);
			bytesWritten = default(int);
			return (OperationStatus)0;
		}

		protected virtual OperationStatus EncodeUtf8Core(ReadOnlySpan<byte> utf8Source, Span<byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock)
		{
			bytesConsumed = default(int);
			bytesWritten = default(int);
			return (OperationStatus)0;
		}

		public virtual OperationStatus Encode(ReadOnlySpan<char> source, Span<char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock = true)
		{
			charsConsumed = default(int);
			charsWritten = default(int);
			return (OperationStatus)0;
		}

		protected virtual OperationStatus EncodeCore(ReadOnlySpan<char> source, Span<char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock)
		{
			charsConsumed = default(int);
			charsWritten = default(int);
			return (OperationStatus)0;
		}

		protected virtual int FindFirstCharacterToEncode(ReadOnlySpan<char> text)
		{
			return 0;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<byte> utf8Text)
		{
			return 0;
		}

		[DoesNotReturn]
		private static void ThrowArgumentException_MaxOutputCharsPerInputChar()
		{
		}
	}
}
