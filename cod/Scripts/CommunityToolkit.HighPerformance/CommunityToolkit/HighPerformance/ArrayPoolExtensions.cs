using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class ArrayPoolExtensions
	{
		public static void Resize<T>(this ArrayPool<T> pool, [Nullable(new byte[] { 2, 1 })][NotNull] ref T[] array, int newSize, bool clearArray = false)
		{
		}

		public static void EnsureCapacity<T>(this ArrayPool<T> pool, [Nullable(new byte[] { 2, 1 })][NotNull] ref T[] array, int capacity, bool clearArray = false)
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForNegativeArrayCapacity()
		{
		}
	}
}
