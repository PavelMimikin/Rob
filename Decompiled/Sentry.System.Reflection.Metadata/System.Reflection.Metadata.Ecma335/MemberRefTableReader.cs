using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct MemberRefTableReader
{
	internal int NumberOfRows = 0;

	private readonly bool _IsMemberRefParentRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _ClassOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _SignatureOffset = 0;

	internal readonly int RowSize = 0;

	internal MemoryBlock Block = default;

	internal MemberRefTableReader(int numberOfRows, int memberRefParentRefSize, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal BlobHandle GetSignature(MemberReferenceHandle handle)
	{
		return default;
	}

	internal StringHandle GetName(MemberReferenceHandle handle)
	{
		return default;
	}

	internal EntityHandle GetClass(MemberReferenceHandle handle)
	{
		return default;
	}
}
