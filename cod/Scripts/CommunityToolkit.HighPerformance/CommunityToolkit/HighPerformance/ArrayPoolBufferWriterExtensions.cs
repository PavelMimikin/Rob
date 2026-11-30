using System.IO;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers;

namespace CommunityToolkit.HighPerformance
{
	public static class ArrayPoolBufferWriterExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static Stream AsStream(this ArrayPoolBufferWriter<byte> writer)
		{
			return null;
		}
	}
}
