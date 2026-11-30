using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	internal static class JsonReaderHelper
	{
		public static readonly UTF8Encoding s_utf8Encoding;

		public static bool ContainsSpecialCharacters(this ReadOnlySpan<char> text)
		{
			return false;
		}

		public static ValueTuple<int, int> CountNewLines(ReadOnlySpan<byte> data)
		{
			return default(ValueTuple<int, int>);
		}

		internal static JsonValueKind ToValueKind(this JsonTokenType tokenType)
		{
			return JsonValueKind.Undefined;
		}

		public static bool IsTokenTypePrimitive(JsonTokenType tokenType)
		{
			return false;
		}

		public static bool IsHexDigit(byte nextByte)
		{
			return false;
		}

		public static bool TryGetValue(ReadOnlySpan<byte> segment, bool isEscaped, out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		public static bool TryGetEscapedDateTime(ReadOnlySpan<byte> source, out DateTime value)
		{
			value = default(DateTime);
			return false;
		}

		public static bool TryGetValue(ReadOnlySpan<byte> segment, bool isEscaped, out DateTimeOffset value)
		{
			value = default(DateTimeOffset);
			return false;
		}

		public static bool TryGetEscapedDateTimeOffset(ReadOnlySpan<byte> source, out DateTimeOffset value)
		{
			value = default(DateTimeOffset);
			return false;
		}

		public static bool TryGetValue(ReadOnlySpan<byte> segment, bool isEscaped, out Guid value)
		{
			value = default(Guid);
			return false;
		}

		public static bool TryGetEscapedGuid(ReadOnlySpan<byte> source, out Guid value)
		{
			value = default(Guid);
			return false;
		}

		public static bool TryGetFloatingPointConstant(ReadOnlySpan<byte> span, out float value)
		{
			value = default(float);
			return false;
		}

		public static bool TryGetFloatingPointConstant(ReadOnlySpan<byte> span, out double value)
		{
			value = default(double);
			return false;
		}

		public static bool TryGetUnescapedBase64Bytes(ReadOnlySpan<byte> utf8Source, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out byte[] bytes)
		{
			bytes = null;
			return false;
		}

		public static string GetUnescapedString(ReadOnlySpan<byte> utf8Source)
		{
			return null;
		}

		public static byte[] GetUnescaped(ReadOnlySpan<byte> utf8Source)
		{
			return null;
		}

		public static bool UnescapeAndCompare(ReadOnlySpan<byte> utf8Source, ReadOnlySpan<byte> other)
		{
			return false;
		}

		public static bool TryDecodeBase64InPlace(Span<byte> utf8Unescaped, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out byte[] bytes)
		{
			bytes = null;
			return false;
		}

		public static bool TryDecodeBase64(ReadOnlySpan<byte> utf8Unescaped, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out byte[] bytes)
		{
			bytes = null;
			return false;
		}

		public static string TranscodeHelper(ReadOnlySpan<byte> utf8Unescaped)
		{
			return null;
		}

		public static int TranscodeHelper(ReadOnlySpan<byte> utf8Unescaped, Span<char> destination)
		{
			return 0;
		}

		public static void ValidateUtf8(ReadOnlySpan<byte> utf8Buffer)
		{
		}

		internal static int GetUtf8ByteCount(ReadOnlySpan<char> text)
		{
			return 0;
		}

		internal static int GetUtf8FromText(ReadOnlySpan<char> text, Span<byte> dest)
		{
			return 0;
		}

		internal static string GetTextFromUtf8(ReadOnlySpan<byte> utf8Text)
		{
			return null;
		}

		internal static void Unescape(ReadOnlySpan<byte> source, Span<byte> destination, out int written)
		{
			written = default(int);
		}

		internal static void Unescape(ReadOnlySpan<byte> source, Span<byte> destination, int idx, out int written)
		{
			written = default(int);
		}

		internal static bool TryUnescape(ReadOnlySpan<byte> source, Span<byte> destination, out int written)
		{
			written = default(int);
			return false;
		}

		private static bool TryUnescape(ReadOnlySpan<byte> source, Span<byte> destination, int idx, out int written)
		{
			written = default(int);
			return false;
		}

		public static int IndexOfQuoteOrAnyControlOrBackSlash(this ReadOnlySpan<byte> span)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int LocateFirstFoundByte(Vector<byte> match)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int LocateFirstFoundByte(ulong match)
		{
			return 0;
		}
	}
}
