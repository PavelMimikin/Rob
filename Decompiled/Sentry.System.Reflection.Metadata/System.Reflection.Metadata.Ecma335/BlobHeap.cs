using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct BlobHeap
{
	private static byte[][] s_virtualValues;

	internal readonly MemoryBlock Block = default;

	private VirtualHeap _lazyVirtualHeap = null;

	internal BlobHeap(MemoryBlock block, MetadataKind metadataKind)
	{
	}

	internal byte[] GetBytes(BlobHandle handle)
	{
		return null;
	}

	internal MemoryBlock GetMemoryBlock(BlobHandle handle)
	{
		return default;
	}

	private MemoryBlock GetVirtualHandleMemoryBlock(BlobHandle handle)
	{
		return default;
	}

	internal BlobReader GetBlobReader(BlobHandle handle)
	{
		return default;
	}

	internal BlobHandle GetNextHandle(BlobHandle handle)
	{
		return default;
	}

	internal byte[] GetVirtualBlobBytes(BlobHandle handle, bool unique)
	{
		return null;
	}

	public string GetDocumentName(DocumentNameBlobHandle handle)
	{
		return null;
	}

	internal bool DocumentNameEquals(DocumentNameBlobHandle handle, string other, bool ignoreCase)
	{
		return false;
	}
}
