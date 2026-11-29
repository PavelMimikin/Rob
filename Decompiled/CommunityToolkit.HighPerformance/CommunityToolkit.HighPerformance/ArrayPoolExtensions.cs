using System.Buffers;
using System.Diagnostics.CodeAnalysis;

namespace CommunityToolkit.HighPerformance;

public static class ArrayPoolExtensions
{
	public static void Resize<T>(this ArrayPool<T> pool, [NotNull] ref T[]? array, int newSize, bool clearArray = false) where T : notnull
	{
	}

	public static void EnsureCapacity<T>(this ArrayPool<T> pool, [NotNull] ref T[]? array, int capacity, bool clearArray = false) where T : notnull
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForNegativeArrayCapacity()
	{
	}
}
