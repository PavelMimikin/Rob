using System.Runtime.CompilerServices;

namespace System.Numerics;

internal static class BitOperations
{
	private static ReadOnlySpan<byte> Log2DeBruijn => default;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Log2(uint value)
	{
		return 0;
	}

	private static int Log2SoftwareFallback(uint value)
	{
		return 0;
	}
}
