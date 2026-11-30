using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class ReadOnlySequenceExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Stream AsStream(this ReadOnlySequence<byte> sequence)
		{
			return null;
		}
	}
}
