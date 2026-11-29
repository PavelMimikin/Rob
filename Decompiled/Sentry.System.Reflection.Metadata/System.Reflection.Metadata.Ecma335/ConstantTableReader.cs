using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ConstantTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsHasConstantRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _TypeOffset = 0;

	private readonly int _ParentOffset = 0;

	private readonly int _ValueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ConstantTableReader(int numberOfRows, bool declaredSorted, int hasConstantRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal ConstantTypeCode GetType(ConstantHandle handle)
	{
		return ConstantTypeCode.Invalid;
	}

	internal BlobHandle GetValue(ConstantHandle handle)
	{
		return default;
	}

	internal EntityHandle GetParent(ConstantHandle handle)
	{
		return default;
	}

	internal ConstantHandle FindConstant(EntityHandle parentHandle)
	{
		return default;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
