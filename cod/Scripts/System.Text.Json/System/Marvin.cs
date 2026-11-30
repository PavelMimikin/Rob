using System.Runtime.CompilerServices;

namespace System
{
	internal static class Marvin
	{
		[CompilerGenerated]
		private static readonly ulong _003CDefaultSeed_003Ek__BackingField;

		public static ulong DefaultSeed
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultSeed_003Ek__BackingField;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ComputeHash32(ReadOnlySpan<byte> data, ulong seed)
		{
			return 0;
		}

		public static int ComputeHash32(ref byte data, uint count, uint p0, uint p1)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void Block(ref uint rp0, ref uint rp1)
		{
		}

		private static ulong GenerateSeed()
		{
			return 0uL;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint RotateLeft(uint value, int shift)
		{
			return 0u;
		}
	}
}
