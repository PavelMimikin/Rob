using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct MethodPtrTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsMethodTableRowRefSizeSmall;

		private readonly int _MethodOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal MethodPtrTableReader(int numberOfRows, int methodTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsMethodTableRowRefSizeSmall = false;
			_MethodOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.MethodDefinitionHandle GetMethodFor(int rowId)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		internal int GetRowIdForMethodDefRow(int methodDefRowId)
		{
			return 0;
		}
	}
}
