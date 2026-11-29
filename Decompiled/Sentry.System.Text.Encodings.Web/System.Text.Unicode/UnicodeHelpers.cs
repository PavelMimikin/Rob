using System.Runtime.CompilerServices;

namespace System.Text.Unicode;

internal static class UnicodeHelpers
{
	internal const int UNICODE_LAST_CODEPOINT = 1114111;

	private static ReadOnlySpan<byte> DefinedCharsBitmapSpan => default;

	internal static ReadOnlySpan<byte> GetDefinedBmpCodePointsBitmapLittleEndian()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void GetUtf16SurrogatePairFromAstralScalarValue(uint scalar, out char highSurrogate, out char lowSurrogate)
	{
		highSurrogate = default;
		lowSurrogate = default;
	}

	internal static int GetUtf8RepresentationForScalarValue(uint scalar)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsSupplementaryCodePoint(int scalar)
	{
		return false;
	}
}
