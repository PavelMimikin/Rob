using System.Buffers;

namespace System.Text.Encodings.Web
{
	internal sealed class DefaultHtmlEncoder : HtmlEncoder
	{
		private sealed class EscaperImplementation : ScalarEscaperBase
		{
			internal static readonly EscaperImplementation Singleton;

			private EscaperImplementation()
			{
			}

			internal override int EncodeUtf8(Rune value, Span<byte> destination)
			{
				return 0;
			}

			internal override int EncodeUtf16(Rune value, Span<char> destination)
			{
				return 0;
			}
		}

		internal static readonly DefaultHtmlEncoder BasicLatinSingleton;

		private readonly OptimizedInboxTextEncoder _innerEncoder;

		public override int MaxOutputCharactersPerInputCharacter
		{
			get
			{
				return 0;
			}
		}

		internal DefaultHtmlEncoder(TextEncoderSettings settings)
		{
		}

		protected override OperationStatus EncodeCore(ReadOnlySpan<char> source, Span<char> destination, out int charsConsumed, out int charsWritten, bool isFinalBlock)
		{
			charsConsumed = default(int);
			charsWritten = default(int);
			return (OperationStatus)0;
		}

		protected override OperationStatus EncodeUtf8Core(ReadOnlySpan<byte> utf8Source, Span<byte> utf8Destination, out int bytesConsumed, out int bytesWritten, bool isFinalBlock)
		{
			bytesConsumed = default(int);
			bytesWritten = default(int);
			return (OperationStatus)0;
		}

		protected override int FindFirstCharacterToEncode(ReadOnlySpan<char> text)
		{
			return 0;
		}

		public unsafe override int FindFirstCharacterToEncode(char* text, int textLength)
		{
			return 0;
		}

		public override int FindFirstCharacterToEncodeUtf8(ReadOnlySpan<byte> utf8Text)
		{
			return 0;
		}

		public unsafe override bool TryEncodeUnicodeScalar(int unicodeScalar, char* buffer, int bufferLength, out int numberOfCharactersWritten)
		{
			numberOfCharactersWritten = default(int);
			return false;
		}

		public override bool WillEncode(int unicodeScalar)
		{
			return false;
		}
	}
}
