using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct FieldMarshalTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsHasFieldMarshalRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _ParentOffset = 0;

	private readonly int _NativeTypeOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal FieldMarshalTableReader(int numberOfRows, bool declaredSorted, int hasFieldMarshalRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal EntityHandle GetParent(int rowId)
	{
		return default;
	}

	internal BlobHandle GetNativeType(int rowId)
	{
		return default;
	}

	internal int FindFieldMarshalRowId(EntityHandle handle)
	{
		return 0;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
