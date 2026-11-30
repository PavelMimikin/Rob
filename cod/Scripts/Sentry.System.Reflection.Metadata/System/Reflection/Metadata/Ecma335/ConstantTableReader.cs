using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ConstantTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsHasConstantRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _TypeOffset;

		private readonly int _ParentOffset;

		private readonly int _ValueOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ConstantTableReader(int numberOfRows, bool declaredSorted, int hasConstantRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsHasConstantRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_TypeOffset = 0;
			_ParentOffset = 0;
			_ValueOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal ConstantTypeCode GetType(ConstantHandle handle)
		{
			return ConstantTypeCode.Invalid;
		}

		internal System.Reflection.Metadata.BlobHandle GetValue(ConstantHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal EntityHandle GetParent(ConstantHandle handle)
		{
			return default(EntityHandle);
		}

		internal ConstantHandle FindConstant(EntityHandle parentHandle)
		{
			return default(ConstantHandle);
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
