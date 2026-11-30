using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class MemoryMapLightUp
	{
		internal static bool IsAvailable
		{
			get
			{
				return false;
			}
		}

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
			offset = default(long);
			return false;
		}
	}
}
