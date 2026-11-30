using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct FieldPtrTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsFieldTableRowRefSizeSmall;

		private readonly int _FieldOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal FieldPtrTableReader(int numberOfRows, int fieldTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsFieldTableRowRefSizeSmall = false;
			_FieldOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal FieldDefinitionHandle GetFieldFor(int rowId)
		{
			return default(FieldDefinitionHandle);
		}

		internal int GetRowIdForFieldDefRow(int fieldDefRowId)
		{
			return 0;
		}
	}
}
