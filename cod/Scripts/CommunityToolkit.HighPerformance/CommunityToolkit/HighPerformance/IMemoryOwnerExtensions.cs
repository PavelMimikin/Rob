using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class IMemoryOwnerExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[NullableContext(1)]
		public static Stream AsStream(this IMemoryOwner<byte> memoryOwner)
		{
			return null;
		}
	}
}
