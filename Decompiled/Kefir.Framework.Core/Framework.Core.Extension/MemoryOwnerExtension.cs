using System.Buffers;

namespace Framework.Core.Extension;

public static class MemoryOwnerExtension
{
	public static IMemoryOwner<T> Slice<T>(this IMemoryOwner<T> owner, int start) where T : notnull
	{
		return null;
	}

	public static IMemoryOwner<T> Slice<T>(this IMemoryOwner<T> owner, int start, int length) where T : notnull
	{
		return null;
	}
}
