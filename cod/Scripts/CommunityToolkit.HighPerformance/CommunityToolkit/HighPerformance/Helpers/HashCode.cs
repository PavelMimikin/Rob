using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CommunityToolkit.HighPerformance.Helpers
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct HashCode<T>
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Combine([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static int CombineValues([Nullable(new byte[] { 0, 1 })] ReadOnlySpan<T> span)
		{
			return 0;
		}
	}
}
