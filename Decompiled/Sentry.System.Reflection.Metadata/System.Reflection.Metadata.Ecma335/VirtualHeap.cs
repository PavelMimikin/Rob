using System.Collections.Generic;
using System.Reflection.Internal;
using System.Runtime.InteropServices;

namespace System.Reflection.Metadata.Ecma335;

internal sealed class VirtualHeap : CriticalDisposableObject
{
	private struct PinnedBlob(GCHandle handle, int length)
	{
		public GCHandle Handle = default;

		public readonly int Length = 0;

		public MemoryBlock GetMemoryBlock()
		{
			return default;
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

	public bool TryGetMemoryBlock(uint rawHandle, out MemoryBlock block)
	{
		block = default;
		return false;
	}

	internal MemoryBlock AddBlob(uint rawHandle, byte[] value)
	{
		return default;
	}

	internal static VirtualHeap GetOrCreateVirtualHeap(ref VirtualHeap? lazyHeap)
	{
		return null;
	}
}
