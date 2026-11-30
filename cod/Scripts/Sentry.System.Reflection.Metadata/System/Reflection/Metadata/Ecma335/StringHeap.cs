using System.Diagnostics;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct StringHeap
	{
		private static string[] s_virtualValues;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		private VirtualHeap _lazyVirtualHeap;

		internal StringHeap(System.Reflection.Internal.MemoryBlock block, System.Reflection.Metadata.MetadataKind metadataKind)
		{
			Block = default(System.Reflection.Internal.MemoryBlock);
			_lazyVirtualHeap = null;
		}

		[Conditional("DEBUG")]
		private static void AssertFilled()
		{
		}

		private static System.Reflection.Internal.MemoryBlock TrimEnd(System.Reflection.Internal.MemoryBlock block)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		internal string GetString(StringHandle handle, MetadataStringDecoder utf8Decoder)
		{
			return null;
		}

		internal System.Reflection.Internal.MemoryBlock GetMemoryBlock(StringHandle handle)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		internal static string GetVirtualString(StringHandle.VirtualIndex index)
		{
			return null;
		}

		private string GetNonVirtualString(StringHandle handle, MetadataStringDecoder utf8Decoder, byte[] prefixOpt)
		{
			return null;
		}

		private System.Reflection.Internal.MemoryBlock GetNonVirtualStringMemoryBlock(StringHandle handle)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		private byte[] GetNonVirtualStringBytes(StringHandle handle, byte[] prefix)
		{
			return null;
		}

		private string GetVirtualHandleString(StringHandle handle, MetadataStringDecoder utf8Decoder)
		{
			return null;
		}

		private System.Reflection.Internal.MemoryBlock GetVirtualHandleMemoryBlock(StringHandle handle)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.BlobReader GetBlobReader(StringHandle handle)
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		internal StringHandle GetNextHandle(StringHandle handle)
		{
			return default(StringHandle);
		}

		internal bool Equals(StringHandle handle, string value, MetadataStringDecoder utf8Decoder, bool ignoreCase)
		{
			return false;
		}

		internal bool StartsWith(StringHandle handle, string value, MetadataStringDecoder utf8Decoder, bool ignoreCase)
		{
			return false;
		}

		internal bool EqualsRaw(StringHandle rawHandle, string asciiString)
		{
			return false;
		}

		internal int IndexOfRaw(int startIndex, char asciiChar)
		{
			return 0;
		}

		internal bool StartsWithRaw(StringHandle rawHandle, string asciiPrefix)
		{
			return false;
		}

		internal int BinarySearchRaw(string[] asciiKeys, StringHandle rawHandle)
		{
			return 0;
		}
	}
}
