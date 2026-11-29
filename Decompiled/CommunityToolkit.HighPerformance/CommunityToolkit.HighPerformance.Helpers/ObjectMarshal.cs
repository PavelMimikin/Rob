using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CommunityToolkit.HighPerformance.Helpers;

public static class ObjectMarshal
{
	[StructLayout(LayoutKind.Explicit)]
	private sealed class RawObjectData
	{
		[FieldOffset(16)]
		public byte Data;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IntPtr DangerousGetObjectDataByteOffset<T>(object obj, ref T data) where T : notnull
	{
		return (IntPtr)0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousGetObjectDataReferenceAt<T>(object obj, IntPtr offset) where T : notnull
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryUnbox<T>(this object obj, out T value) where T : struct
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ref T DangerousUnbox<T>(object obj) where T : struct
	{
		throw null;
	}
}
