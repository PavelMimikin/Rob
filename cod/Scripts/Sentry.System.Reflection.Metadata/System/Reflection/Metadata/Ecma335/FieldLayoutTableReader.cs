using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct FieldLayoutTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsFieldTableRowRefSizeSmall;

		private readonly int _OffsetOffset;

		private readonly int _FieldOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal FieldLayoutTableReader(int numberOfRows, bool declaredSorted, int fieldTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsFieldTableRowRefSizeSmall = false;
			_OffsetOffset = 0;
			_FieldOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal int FindFieldLayoutRowId(FieldDefinitionHandle handle)
		{
			return 0;
		}

		internal uint GetOffset(int rowId)
		{
			return 0u;
		}

		internal FieldDefinitionHandle GetField(int rowId)
		{
			return default(FieldDefinitionHandle);
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
