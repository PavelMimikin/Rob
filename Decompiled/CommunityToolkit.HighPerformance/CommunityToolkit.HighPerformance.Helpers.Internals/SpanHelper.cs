using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Helpers.Internals;

internal static class SpanHelper
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr Count<T>(ref T r0, nint length, T value) where T : notnull, IEquatable<T>
	{
		return (IntPtr)0;
	}

	private static IntPtr CountSequential<T>(ref T r0, nint length, T value) where T : notnull, IEquatable<T>
	{
		return (IntPtr)0;
	}

	private static IntPtr CountSimd<T>(ref T r0, nint length, T value) where T : struct, IEquatable<T>
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static IntPtr GetUpperBound<T>() where T : struct
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static IntPtr CastToNativeInt<T>(T value) where T : struct
	{
		return (IntPtr)0;
	}

	public static int GetDjb2HashCode<T>(ref T r0, nint length) where T : notnull
	{
		return 0;
	}

	public static int GetDjb2LikeByteHash(ref byte r0, nint length)
	{
		return 0;
	}
}
