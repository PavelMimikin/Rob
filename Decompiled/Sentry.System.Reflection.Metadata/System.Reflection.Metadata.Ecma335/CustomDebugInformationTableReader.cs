using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomDebugInformationTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isHasCustomDebugInformationRefSizeSmall = false;

	private readonly bool _isGuidHeapRefSizeSmall = false;

	private readonly bool _isBlobHeapRefSizeSmall = false;

	private const int ParentOffset = 0;

	private readonly int _kindOffset = 0;

	private readonly int _valueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal CustomDebugInformationTableReader(int numberOfRows, bool declaredSorted, int hasCustomDebugInformationRefSize, int guidHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal EntityHandle GetParent(CustomDebugInformationHandle handle)
	{
		return default;
	}

	internal GuidHandle GetKind(CustomDebugInformationHandle handle)
	{
		return default;
	}

	internal BlobHandle GetValue(CustomDebugInformationHandle handle)
	{
		return default;
	}

	internal void GetRange(EntityHandle parentHandle, out int firstImplRowId, out int lastImplRowId)
	{
		firstImplRowId = default;
		lastImplRowId = default;
	}
}
