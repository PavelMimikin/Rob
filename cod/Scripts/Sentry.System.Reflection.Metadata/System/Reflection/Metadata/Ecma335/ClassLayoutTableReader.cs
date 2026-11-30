using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335
{
	internal struct ClassLayoutTableReader
	{
		internal int NumberOfRows;

		private readonly bool _IsTypeDefTableRowRefSizeSmall;

		private readonly int _PackagingSizeOffset;

		private readonly int _ClassSizeOffset;

		private readonly int _ParentOffset;

		internal readonly int RowSize;

		internal System.Reflection.Internal.MemoryBlock Block;

		internal ClassLayoutTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeDefTableRowRefSizeSmall = false;
			_PackagingSizeOffset = 0;
			_ClassSizeOffset = 0;
			_ParentOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal TypeDefinitionHandle GetParent(int rowId)
		{
			return default(TypeDefinitionHandle);
		}

		internal ushort GetPackingSize(int rowId)
		{
			return 0;
		}

		internal uint GetClassSize(int rowId)
		{
			return 0u;
		}

		internal int FindRow(TypeDefinitionHandle typeDef)
		{
			return 0;
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
