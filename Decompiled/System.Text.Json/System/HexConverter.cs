using System.Runtime.CompilerServices;

namespace System;

internal static class HexConverter
{
	public static ReadOnlySpan<byte> CharToHexLookup => default;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static char ToCharUpper(int value)
	{
		return '\0';
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FromChar(int c)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsHexChar(int c)
	{
		return false;
	}
}
