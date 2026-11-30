using System.Runtime.CompilerServices;

namespace System.Text.Encodings.Web
{
	internal static class SpanUtility
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsValidIndex<T>(ReadOnlySpan<T> span, int index)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsValidIndex<T>(Span<T> span, int index)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteBytes(Span<byte> span, byte a, byte b, byte c, byte d)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteBytes(Span<byte> span, byte a, byte b, byte c, byte d, byte e)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteBytes(Span<byte> span, byte a, byte b, byte c, byte d, byte e, byte f)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteChars(Span<char> span, char a, char b, char c, char d)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteChars(Span<char> span, char a, char b, char c, char d, char e)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteChars(Span<char> span, char a, char b, char c, char d, char e, char f)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryWriteUInt64LittleEndian(Span<byte> span, int offset, ulong value)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool AreValidIndexAndLength(int spanRealLength, int requestedOffset, int requestedLength)
		{
			return false;
		}
	}
}
