using System.Runtime.CompilerServices;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	internal static class MemoryUtilities
	{
		public unsafe static T* Malloc<[IsUnmanaged] T>(int count, Allocator allocator) where T : struct
		{
			return null;
		}

		public unsafe static void Free<[IsUnmanaged] T>(T* p, Allocator allocator) where T : struct
		{
		}
	}
}
