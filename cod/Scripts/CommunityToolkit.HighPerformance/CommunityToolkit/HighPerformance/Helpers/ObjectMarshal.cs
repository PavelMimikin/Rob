using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CommunityToolkit.HighPerformance.Helpers
{
	public static class ObjectMarshal
	{
		[StructLayout(LayoutKind.Explicit)]
		private sealed class RawObjectData
		{
			[FieldOffset(16)]
			public byte Data;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static IntPtr DangerousGetObjectDataByteOffset<T>(object obj, ref T data)
		{
			return (IntPtr)0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static ref T DangerousGetObjectDataReferenceAt<T>(object obj, IntPtr offset)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryUnbox<T>([Nullable(1)] this object obj, out T value) where T : struct
		{
			value = default(T);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T DangerousUnbox<T>([Nullable(1)] object obj) where T : struct
		{
			throw null;
		}
	}
}
