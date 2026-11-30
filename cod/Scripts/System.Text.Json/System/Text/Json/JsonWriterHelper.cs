using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;

namespace System.Text.Json
{
	internal static class JsonWriterHelper
	{
		internal delegate T WriteCallback<T>(ReadOnlySpan<byte> serializedValue);

		private static readonly UTF8Encoding s_utf8Encoding;

		private static readonly StandardFormat s_dateTimeStandardFormat;

		private static readonly StandardFormat s_hexStandardFormat;

		private static ReadOnlySpan<byte> AllowList
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<byte>);
			}
		}

		public static void WriteIndentation(Span<byte> buffer, int indent, byte indentByte)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateNewLine(string value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateIndentCharacter(char value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateIndentSize(int value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateProperty(ReadOnlySpan<byte> propertyName)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateValue(ReadOnlySpan<byte> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateDouble(double value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateSingle(float value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateProperty(ReadOnlySpan<char> propertyName)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidateValue(ReadOnlySpan<char> value)
		{
		}

		internal static void ValidateNumber(ReadOnlySpan<byte> utf8FormattedNumber)
		{
		}

		internal static OperationStatus ToUtf8(ReadOnlySpan<char> source, Span<byte> destination, out int written)
		{
			written = default(int);
			return (OperationStatus)0;
		}

		internal static T WriteString<T>(ReadOnlySpan<byte> utf8Value, WriteCallback<T> writeCallback)
		{
			return default(T);
		}

		public static void WriteDateTimeTrimmed(Span<byte> buffer, DateTime value, out int bytesWritten)
		{
			bytesWritten = default(int);
		}

		public static void WriteDateTimeOffsetTrimmed(Span<byte> buffer, DateTimeOffset value, out int bytesWritten)
		{
			bytesWritten = default(int);
		}

		public static void TrimDateTimeOffset(Span<byte> buffer, out int bytesWritten)
		{
			bytesWritten = default(int);
		}

		private static bool NeedsEscaping(byte value)
		{
			return false;
		}

		private static bool NeedsEscapingNoBoundsCheck(char value)
		{
			return false;
		}

		public static int NeedsEscaping(ReadOnlySpan<byte> value, JavaScriptEncoder encoder)
		{
			return 0;
		}

		public static int NeedsEscaping(ReadOnlySpan<char> value, JavaScriptEncoder encoder)
		{
			return 0;
		}

		public static int GetMaxEscapedLength(int textLength, int firstIndexToEscape)
		{
			return 0;
		}

		private static void EscapeString(ReadOnlySpan<byte> value, Span<byte> destination, JavaScriptEncoder encoder, ref int consumed, ref int written, bool isFinalBlock)
		{
		}

		public static void EscapeString(ReadOnlySpan<byte> value, Span<byte> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written)
		{
			written = default(int);
		}

		public static void EscapeString(ReadOnlySpan<byte> value, Span<byte> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int consumed, out int written, bool isFinalBlock = true)
		{
			consumed = default(int);
			written = default(int);
		}

		private static void EscapeNextBytes(byte value, Span<byte> destination, ref int written)
		{
		}

		private static bool IsAsciiValue(byte value)
		{
			return false;
		}

		private static bool IsAsciiValue(char value)
		{
			return false;
		}

		private static void EscapeString(ReadOnlySpan<char> value, Span<char> destination, JavaScriptEncoder encoder, ref int consumed, ref int written, bool isFinalBlock)
		{
		}

		public static void EscapeString(ReadOnlySpan<char> value, Span<char> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written)
		{
			written = default(int);
		}

		public static void EscapeString(ReadOnlySpan<char> value, Span<char> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int consumed, out int written, bool isFinalBlock = true)
		{
			consumed = default(int);
			written = default(int);
		}

		private static void EscapeNextChars(char value, Span<char> destination, ref int written)
		{
		}

		private static int WriteHex(int value, Span<char> destination, int written)
		{
			return 0;
		}
	}
}
