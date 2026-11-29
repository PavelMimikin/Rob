using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance;

public static class HashCodeExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Add<T>(this ref HashCode hashCode, ReadOnlySpan<T> span) where T : notnull
	{
	}
}
