using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class BoolExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static byte ToByte(this bool flag)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ToBitwiseMask32(this bool flag)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static long ToBitwiseMask64(this bool flag)
		{
			return 0L;
		}
	}
}
