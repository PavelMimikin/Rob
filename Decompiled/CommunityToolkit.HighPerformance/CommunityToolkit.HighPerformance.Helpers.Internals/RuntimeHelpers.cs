using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Helpers.Internals;

internal static class RuntimeHelpers
{
	private static class TypeInfo<T>
	{
		public static readonly IntPtr ArrayDataByteOffset;

		public static readonly IntPtr Array2DDataByteOffset;

		public static readonly IntPtr Array3DDataByteOffset;

		private static IntPtr MeasureArrayDataByteOffset()
		{
			return (IntPtr)0;
		}

		private static IntPtr MeasureArray2DDataByteOffset()
		{
			return (IntPtr)0;
		}

		private static IntPtr MeasureArray3DDataByteOffset()
		{
			return (IntPtr)0;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int ConvertLength<TFrom, TTo>(int length) where TFrom : struct where TTo : struct
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr GetArrayNativeLength<T>(T[] array) where T : notnull
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr GetArrayNativeLength(Array array)
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr GetArrayDataByteOffset<T>()
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr GetArray2DDataByteOffset<T>()
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr GetArray3DDataByteOffset<T>()
	{
		return (IntPtr)0;
	}
}
