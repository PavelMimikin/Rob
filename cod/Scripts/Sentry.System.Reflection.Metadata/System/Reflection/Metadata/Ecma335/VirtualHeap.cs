using System.Collections.Generic;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class VirtualHeap : System.Reflection.Internal.CriticalDisposableObject
	{
		private struct PinnedBlob
		{
			public GCHandle Handle;

			public readonly int Length;

			public PinnedBlob(GCHandle handle, int length)
			{
				Handle = default(GCHandle);
				Length = 0;
			}

			public System.Reflection.Internal.MemoryBlock GetMemoryBlock()
			{
				return default(System.Reflection.Internal.MemoryBlock);
			}
		}

		private Dictionary<uint, PinnedBlob> _blobs;

		private VirtualHeap()
		{
		}

		protected override void Release()
		{
		}

		private Dictionary<uint, PinnedBlob> GetBlobs()
		{
			return null;
		}

		public bool TryGetMemoryBlock(uint rawHandle, out System.Reflection.Internal.MemoryBlock block)
		{
			block = default(System.Reflection.Internal.MemoryBlock);
			return false;
		}

		internal System.Reflection.Internal.MemoryBlock AddBlob(uint rawHandle, byte[] value)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		internal static VirtualHeap GetOrCreateVirtualHeap([Nullable(2)] ref VirtualHeap lazyHeap)
		{
			return null;
		}
	}
}
