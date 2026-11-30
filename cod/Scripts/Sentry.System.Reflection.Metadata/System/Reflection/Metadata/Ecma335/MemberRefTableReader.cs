using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335
{
	internal struct MemberRefTableReader
	{
		internal int NumberOfRows;

		private readonly bool _IsMemberRefParentRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _ClassOffset;

		private readonly int _NameOffset;

		private readonly int _SignatureOffset;

		internal readonly int RowSize;

		internal System.Reflection.Internal.MemoryBlock Block;

		internal MemberRefTableReader(int numberOfRows, int memberRefParentRefSize, int stringHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsMemberRefParentRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_ClassOffset = 0;
			_NameOffset = 0;
			_SignatureOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.BlobHandle GetSignature(MemberReferenceHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal StringHandle GetName(MemberReferenceHandle handle)
		{
			return default(StringHandle);
		}

		internal EntityHandle GetClass(MemberReferenceHandle handle)
		{
			return default(EntityHandle);
		}
	}
}
