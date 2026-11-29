using System.IO;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal;

internal static class MemoryMapLightUp
{
	internal static bool IsAvailable => false;

	internal static IDisposable CreateMemoryMap(Stream stream)
	{
		return null;
	}

	internal static IDisposable CreateViewAccessor(object memoryMap, long start, int size)
	{
		return null;
	}

	internal static bool TryGetSafeBufferAndPointerOffset(object accessor, out SafeBuffer safeBuffer, out long offset)
	{
		safeBuffer = null;
		offset = default;
		return false;
	}
}
