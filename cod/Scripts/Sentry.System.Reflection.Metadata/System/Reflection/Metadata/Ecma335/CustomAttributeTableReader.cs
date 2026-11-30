using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct CustomAttributeTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsHasCustomAttributeRefSizeSmall;

		private readonly bool _IsCustomAttributeTypeRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _ParentOffset;

		private readonly int _TypeOffset;

		private readonly int _ValueOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		[Nullable(2)]
		internal readonly int[] PtrTable;

		internal CustomAttributeTableReader(int numberOfRows, bool declaredSorted, int hasCustomAttributeRefSize, int customAttributeTypeRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsHasCustomAttributeRefSizeSmall = false;
			_IsCustomAttributeTypeRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_ParentOffset = 0;
			_TypeOffset = 0;
			_ValueOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
			PtrTable = null;
		}

		internal EntityHandle GetParent(CustomAttributeHandle handle)
		{
			return default(EntityHandle);
		}

		internal EntityHandle GetConstructor(CustomAttributeHandle handle)
		{
			return default(EntityHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetValue(CustomAttributeHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal void GetAttributeRange(EntityHandle parentHandle, out int firstImplRowId, out int lastImplRowId)
		{
			firstImplRowId = default(int);
			lastImplRowId = default(int);
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
