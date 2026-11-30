using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;

namespace System.Text.Json
{
	internal static class JsonWriterHelper
	{
		private static readonly UTF8Encoding s_utf8Encoding;

		private static readonly StandardFormat s_dateTimeStandardFormat;

		public const int LastAsciiCharacter = 127;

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

		public static void WriteIndentation(Span<byte> buffer, int indent)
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

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidatePropertyAndValue(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidatePropertyAndValue(ReadOnlySpan<byte> propertyName, ReadOnlySpan<char> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidatePropertyAndValue(ReadOnlySpan<byte> propertyName, ReadOnlySpan<byte> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidatePropertyAndValue(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidatePropertyNameLength(ReadOnlySpan<char> propertyName)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ValidatePropertyNameLength(ReadOnlySpan<byte> propertyName)
		{
		}

		internal static void ValidateNumber(ReadOnlySpan<byte> utf8FormattedNumber)
		{
		}

		public static bool IsValidUtf8String(ReadOnlySpan<byte> bytes)
		{
			return false;
		}

		internal static OperationStatus ToUtf8(ReadOnlySpan<char> source, Span<byte> destination, out int written)
		{
			written = default(int);
			return (OperationStatus)0;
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

		private static void EscapeString(ReadOnlySpan<byte> value, Span<byte> destination, JavaScriptEncoder encoder, ref int written)
		{
		}

		public static void EscapeString(ReadOnlySpan<byte> value, Span<byte> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written)
		{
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

		private static void EscapeString(ReadOnlySpan<char> value, Span<char> destination, JavaScriptEncoder encoder, ref int written)
		{
		}

		public static void EscapeString(ReadOnlySpan<char> value, Span<char> destination, int indexOfFirstByteToEscape, JavaScriptEncoder encoder, out int written)
		{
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
