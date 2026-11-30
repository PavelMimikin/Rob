using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct FieldRVATableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsFieldTableRowRefSizeSmall;

		private readonly int _RvaOffset;

		private readonly int _FieldOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal FieldRVATableReader(int numberOfRows, bool declaredSorted, int fieldTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsFieldTableRowRefSizeSmall = false;
			_RvaOffset = 0;
			_FieldOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal int GetRva(int rowId)
		{
			return 0;
		}

		internal int FindFieldRvaRowId(int fieldDefRowId)
		{
			return 0;
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
