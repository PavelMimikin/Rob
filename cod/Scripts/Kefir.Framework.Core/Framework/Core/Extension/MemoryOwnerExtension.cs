using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.Extension
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class MemoryOwnerExtension
	{
		public static IMemoryOwner<T> Slice<T>(this IMemoryOwner<T> owner, int start)
		{
			return null;
		}

		public static IMemoryOwner<T> Slice<T>(this IMemoryOwner<T> owner, int start, int length)
		{
			return null;
		}
	}
}
