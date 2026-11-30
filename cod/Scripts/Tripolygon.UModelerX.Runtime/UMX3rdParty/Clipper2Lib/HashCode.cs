using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UMX3rdParty.Clipper2Lib
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct HashCode
	{
		private static readonly uint s_seed;

		private const uint Prime1 = 2654435761u;

		private const uint Prime2 = 2246822519u;

		private const uint Prime3 = 3266489917u;

		private const uint Prime4 = 668265263u;

		private const uint Prime5 = 374761393u;

		private static uint GenerateGlobalSeed()
		{
			return 0u;
		}

		public static int Combine<T1, T2>(T1 value1, T2 value2)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint QueueRound(uint hash, uint queuedValue)
		{
			return 0u;
		}

		private static uint MixEmptyState()
		{
			return 0u;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint MixFinal(uint hash)
		{
			return 0u;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint RotateLeft(uint value, int offset)
		{
			return 0u;
		}
	}
}
