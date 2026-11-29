using System.Runtime.CompilerServices;

namespace System.Collections;

internal static class HashHelpers
{
	internal static ReadOnlySpan<int> Primes => default;

	public static bool IsPrime(int candidate)
	{
		return false;
	}

	public static int GetPrime(int min)
	{
		return 0;
	}

	public static int ExpandPrime(int oldSize)
	{
		return 0;
	}

	public static ulong GetFastModMultiplier(uint divisor)
	{
		return 0uL;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint FastMod(uint value, uint divisor, ulong multiplier)
	{
		return 0u;
	}
}
