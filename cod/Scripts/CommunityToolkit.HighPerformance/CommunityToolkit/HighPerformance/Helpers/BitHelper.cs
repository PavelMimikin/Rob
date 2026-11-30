using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Helpers
{
	public static class BitHelper
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasFlag(uint value, int n)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasLookupFlag(uint table, int x, int min = 0)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasZeroByte(uint value)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasZeroByte(ulong value)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasByteEqualTo(uint value, byte target)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasByteEqualTo(ulong value, byte target)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetFlag(ref uint value, int n, bool flag)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint SetFlag(uint value, int n, bool flag)
		{
			return 0u;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint ExtractRange(uint value, byte start, byte length)
		{
			return 0u;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetRange(ref uint value, byte start, byte length, uint flags)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint SetRange(uint value, byte start, byte length, uint flags)
		{
			return 0u;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasFlag(ulong value, int n)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasLookupFlag(ulong table, int x, int min = 0)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetFlag(ref ulong value, int n, bool flag)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong SetFlag(ulong value, int n, bool flag)
		{
			return 0uL;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong ExtractRange(ulong value, byte start, byte length)
		{
			return 0uL;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetRange(ref ulong value, byte start, byte length, ulong flags)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong SetRange(ulong value, byte start, byte length, ulong flags)
		{
			return 0uL;
		}
	}
}
