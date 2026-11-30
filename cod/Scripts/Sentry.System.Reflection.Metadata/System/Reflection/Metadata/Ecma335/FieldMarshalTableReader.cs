using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct FieldMarshalTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsHasFieldMarshalRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _ParentOffset;

		private readonly int _NativeTypeOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal FieldMarshalTableReader(int numberOfRows, bool declaredSorted, int hasFieldMarshalRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsHasFieldMarshalRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_ParentOffset = 0;
			_NativeTypeOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal EntityHandle GetParent(int rowId)
		{
			return default(EntityHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetNativeType(int rowId)
		{
			return default(System.Reflection.Metadata.BlobHandle);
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
}
