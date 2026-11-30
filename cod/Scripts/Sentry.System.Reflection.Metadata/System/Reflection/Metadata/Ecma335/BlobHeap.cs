using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct BlobHeap
	{
		private static byte[][] s_virtualValues;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		private VirtualHeap _lazyVirtualHeap;

		internal BlobHeap(System.Reflection.Internal.MemoryBlock block, System.Reflection.Metadata.MetadataKind metadataKind)
		{
			Block = default(System.Reflection.Internal.MemoryBlock);
			_lazyVirtualHeap = null;
		}

		internal byte[] GetBytes(System.Reflection.Metadata.BlobHandle handle)
		{
			return null;
		}

		internal System.Reflection.Internal.MemoryBlock GetMemoryBlock(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		private System.Reflection.Internal.MemoryBlock GetVirtualHandleMemoryBlock(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.BlobReader GetBlobReader(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		internal System.Reflection.Metadata.BlobHandle GetNextHandle(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal byte[] GetVirtualBlobBytes(System.Reflection.Metadata.BlobHandle handle, bool unique)
		{
			return null;
		}

		public string GetDocumentName(System.Reflection.Metadata.DocumentNameBlobHandle handle)
		{
			return null;
		}

		internal bool DocumentNameEquals(System.Reflection.Metadata.DocumentNameBlobHandle handle, string other, bool ignoreCase)
		{
			return false;
		}
	}
}
