using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct InterfaceImplTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsTypeDefTableRowRefSizeSmall;

		private readonly bool _IsTypeDefOrRefRefSizeSmall;

		private readonly int _ClassOffset;

		private readonly int _InterfaceOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal InterfaceImplTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, int typeDefOrRefRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeDefTableRowRefSizeSmall = false;
			_IsTypeDefOrRefRefSizeSmall = false;
			_ClassOffset = 0;
			_InterfaceOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		private bool CheckSorted()
		{
			return false;
		}

		internal void GetInterfaceImplRange(TypeDefinitionHandle typeDef, out int firstImplRowId, out int lastImplRowId)
		{
			firstImplRowId = default(int);
			lastImplRowId = default(int);
		}

		internal EntityHandle GetInterface(int rowId)
		{
			return default(EntityHandle);
		}
	}
}
