using System.Diagnostics;
using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct StringHeap
{
	private static string[] s_virtualValues;

	internal readonly MemoryBlock Block = default;

	private VirtualHeap _lazyVirtualHeap = null;

	internal StringHeap(MemoryBlock block, MetadataKind metadataKind)
	{
	}

	[Conditional("DEBUG")]
	private static void AssertFilled()
	{
	}

	private static MemoryBlock TrimEnd(MemoryBlock block)
	{
		return default;
	}

	internal string GetString(StringHandle handle, MetadataStringDecoder utf8Decoder)
	{
		return null;
	}

	internal MemoryBlock GetMemoryBlock(StringHandle handle)
	{
		return default;
	}

	internal static string GetVirtualString(StringHandle.VirtualIndex index)
	{
		return null;
	}

	private string GetNonVirtualString(StringHandle handle, MetadataStringDecoder utf8Decoder, byte[] prefixOpt)
	{
		return null;
	}

	private MemoryBlock GetNonVirtualStringMemoryBlock(StringHandle handle)
	{
		return default;
	}

	private byte[] GetNonVirtualStringBytes(StringHandle handle, byte[] prefix)
	{
		return null;
	}

	private string GetVirtualHandleString(StringHandle handle, MetadataStringDecoder utf8Decoder)
	{
		return null;
	}

	private MemoryBlock GetVirtualHandleMemoryBlock(StringHandle handle)
	{
		return default;
	}

	internal BlobReader GetBlobReader(StringHandle handle)
	{
		return default;
	}

	internal StringHandle GetNextHandle(StringHandle handle)
	{
		return default;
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
