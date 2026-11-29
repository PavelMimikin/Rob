using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct FileTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _HashValueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal FileTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal BlobHandle GetHashValue(AssemblyFileHandle handle)
	{
		return default;
	}

	internal uint GetFlags(AssemblyFileHandle handle)
	{
		return 0u;
	}

	internal StringHandle GetName(AssemblyFileHandle handle)
	{
		return default;
	}
}
