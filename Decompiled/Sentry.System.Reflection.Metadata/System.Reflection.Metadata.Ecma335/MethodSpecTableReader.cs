using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodSpecTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsMethodDefOrRefRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _MethodOffset = 0;

	private readonly int _InstantiationOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal MethodSpecTableReader(int numberOfRows, int methodDefOrRefRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal EntityHandle GetMethod(MethodSpecificationHandle handle)
	{
		return default;
	}

	internal BlobHandle GetInstantiation(MethodSpecificationHandle handle)
	{
		return default;
	}
}
