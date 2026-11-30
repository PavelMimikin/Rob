using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class HashCodeExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static void Add<T>(this ref HashCode hashCode, [Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span)
		{
		}
	}
}
